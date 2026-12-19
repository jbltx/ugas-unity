using System.Collections.Generic;
using Jbltx.Ugas.Abilities;
using Jbltx.Ugas.Cues;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Kernel;
using Jbltx.Ugas.Runtime;
using Jbltx.Ugas.Spatial;
using Jbltx.Ugas.Tags;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// Effect grants (§9.8): a running instance holds one grant per GrantedAbilities entry at the entry's level;
    /// the grants go when it ends; a merge or a waiting instance makes none; RemoveAbility refuses a held grant;
    /// a refused entry makes no grant; a save lists the handles a record holds and a restore keeps them (§14).
    /// </summary>
    [TestFixture]
    public class EffectGrantTests
    {
        private readonly List<Object> _spawned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _spawned) if (o != null) Object.DestroyImmediate(o);
            _spawned.Clear();
        }

        private UgasController Gc()
        {
            var go = new GameObject("EffectGrants");
            _spawned.Add(go);
            return go.AddComponent<UgasController>();
        }

        private GameplayAbilityDefinition Ability(string name, List<AbilityTaskDefinition> tasks = null)
        {
            var so = ScriptableObject.CreateInstance<GameplayAbilityDefinition>();
            _spawned.Add(so);
            so.Populate(name, default, tasks ?? new List<AbilityTaskDefinition>(), null, null);
            return so;
        }

        private GameplayEffectDefinition Effect(string name, DurationPolicy policy, float duration, ExecutionPolicy exec,
            params EffectAbilityGrant[] grants)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate(name, policy, MagnitudeDefinition.Scalable(duration), default, exec, 0,
                new List<ModifierDefinition>(), new List<string> { "Status." + name }, null, null);
            e.SetGrantedAbilities(new List<EffectAbilityGrant>(grants));
            return e;
        }

        private static EffectAbilityGrant Entry(GameplayAbilityDefinition ability, int level = 0, string input = null) =>
            new EffectAbilityGrant { Ability = ability, Level = level, InputID = input };

        [Test]
        public void RunningInstance_HoldsOneGrantPerEntry_AtTheEntrysLevel()
        {
            var gc = Gc();
            var bandage = Ability("Bandage");
            var splint = Ability("Splint");
            var kit = Effect("Kit", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(bandage), Entry(splint, 3, "Heal"));

            var instance = gc.ApplyEffect(kit, 5);

            var grants = gc.GetGrantedAbilities();
            Assert.That(grants.Count, Is.EqualTo(2));
            Assert.That(grants[0].Definition, Is.SameAs(bandage));
            Assert.That(grants[0].Level, Is.EqualTo(1), "the entry gives no level: 1, not the effect's 5");
            Assert.That(grants[1].Definition, Is.SameAs(splint));
            Assert.That(grants[1].Level, Is.EqualTo(3));
            Assert.That(grants[1].InputID, Is.EqualTo("Heal"));
            Assert.That(grants[0].HeldByEffect, Is.EqualTo(instance.Handle));
            Assert.That(instance.GrantHandles, Is.EqualTo(new[] { grants[0].Handle, grants[1].Handle }));
        }

        [Test]
        public void Expiry_RemovesTheGrants()
        {
            var gc = Gc();
            var parry = Ability("Parry");
            var stance = Effect("Stance", DurationPolicy.HasDuration, 2f, ExecutionPolicy.RunInParallel, Entry(parry));

            gc.ApplyEffect(stance);
            Assert.That(gc.GetGrantedAbilities().Count, Is.EqualTo(1));
            gc.Effects.Tick(2f);
            gc.Effects.CloseInstant();
            Assert.That(gc.GetGrantedAbilities(), Is.Empty);
        }

        [Test]
        public void ParallelInstances_EachHoldTheirOwn_MergeMakesNone()
        {
            var gc = Gc();
            var strike = Ability("Strike");
            var parallel = Effect("Blade", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(strike));
            var merge = Effect("Aura", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInMerge, Entry(strike));

            gc.ApplyEffect(parallel);
            gc.ApplyEffect(parallel);
            Assert.That(gc.GetGrantedAbilities().Count, Is.EqualTo(2));

            gc.ApplyEffect(merge);
            gc.ApplyEffect(merge);
            Assert.That(gc.GetGrantedAbilities().Count, Is.EqualTo(3), "a merge makes no grant");
        }

        [Test]
        public void WaitingInstance_GrantsWhenItStarts_WithANewHandle()
        {
            var gc = Gc();
            var parry = Ability("Parry");
            var stance = Effect("Stance", DurationPolicy.HasDuration, 2f, ExecutionPolicy.RunInSequence, Entry(parry));

            gc.ApplyEffect(stance);
            gc.ApplyEffect(stance); // waits
            var first = gc.GetGrantedAbilities();
            Assert.That(first.Count, Is.EqualTo(1), "a waiting instance holds no grant");

            var kick = gc.GrantAbility(Ability("Kick"));
            gc.Effects.Tick(2f);
            gc.Effects.CloseInstant();

            var after = gc.GetGrantedAbilities();
            Assert.That(after.Count, Is.EqualTo(2));
            Assert.That(after[0].Handle, Is.EqualTo(kick), "the next instance's grant is made after Kick");
            Assert.That(after[1].Definition, Is.SameAs(parry));
            Assert.That(after[1].Handle.Value, Is.GreaterThan(first[0].Handle.Value));
        }

        [Test]
        public void RemoveAbility_RefusesAHeldGrant_AndRemovingTheEffectCancelsItsAttempt()
        {
            var gc = Gc();
            var strike = Ability("Strike", new List<AbilityTaskDefinition>
            {
                new AbilityTaskDefinition { Type = "WaitDelay", Params = new List<TaskParam> { new TaskParam { Key = "Duration", Value = "10" } } },
            });
            var sword = Effect("Sword", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(strike));

            var instance = gc.ApplyEffect(sword);
            int handle = instance.Handle;
            var grant = gc.GetGrantedAbilities()[0];
            Assert.That(gc.TryActivateAbility(grant.Handle), Is.True);

            Assert.That(gc.RemoveAbility(grant.Handle), Is.False);
            Assert.That(grant.State, Is.EqualTo(AbilityState.Active));

            Assert.That(gc.RemoveEffect(handle), Is.True);
            Assert.That(gc.GetGrantedAbilities(), Is.Empty);
            Assert.That(grant.State, Is.Not.EqualTo(AbilityState.Active));
        }

        [Test]
        public void RefusedEntry_MakesNoGrant_TheOthersAreGranted()
        {
            var gc = Gc();
            var ward = Effect("Ward", DurationPolicy.HasDuration, 5f, ExecutionPolicy.RunInParallel);
            var broken = Ability("Broken");
            broken.BindEffects(ward, null); // a Cost that is not Instant (§8.3)
            var known = Ability("Known");
            var relic = Effect("Relic", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(broken), Entry(known));
            string refused = null;
            gc.OnGrantRefused += (ability, reason) => refused = ability;

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("does not grant 'Broken'"));
            var instance = gc.ApplyEffect(relic);

            Assert.That(instance, Is.Not.Null);
            Assert.That(refused, Is.EqualTo("Broken"));
            var grants = gc.GetGrantedAbilities();
            Assert.That(grants.Count, Is.EqualTo(1));
            Assert.That(grants[0].Definition, Is.SameAs(known));
            Assert.That(instance.GrantHandles.Count, Is.EqualTo(1));
        }

        [Test]
        public void Snapshot_ListsHeldHandlesOnTheRecord_AndRestoreKeepsThem()
        {
            var gc = Gc();
            var attack = gc.GrantAbility(Ability("Attack"));
            var bandage = Ability("Bandage");
            var splint = Ability("Splint");
            var kit = Effect("Kit", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(bandage), Entry(splint));
            gc.ApplyEffect(kit);
            var before = gc.GetGrantedAbilities();

            var snap = gc.CaptureSnapshot();
            Assert.That(snap.GrantedAbilities.Count, Is.EqualTo(1), "a held grant is not in GrantedAbilities");
            Assert.That(snap.GrantedAbilities[0].Handle, Is.EqualTo(attack));
            Assert.That(snap.ActiveEffects[0].GrantHandles, Is.EqualTo(new[] { before[1].Handle, before[2].Handle }));

            var dst = Gc();
            dst.RestoreSnapshot(snap);
            var after = dst.GetGrantedAbilities();
            Assert.That(after.Count, Is.EqualTo(3));
            for (int i = 0; i < 3; i++)
            {
                Assert.That(after[i].Handle, Is.EqualTo(before[i].Handle));
                Assert.That(after[i].Definition, Is.SameAs(before[i].Definition));
            }
            Assert.That(after[0].HeldByEffect, Is.EqualTo(0));
            Assert.That(after[1].HeldByEffect, Is.EqualTo(dst.Effects.ActiveEffects[0].Handle));
        }

        [Test]
        public void Restore_RefusesHandlesThatDisagreeWithTheEffect()
        {
            var gc = Gc();
            var kit = Effect("Kit", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(Ability("Bandage")), Entry(Ability("Splint")));
            gc.ApplyEffect(kit);
            var snap = gc.CaptureSnapshot();
            var r = snap.ActiveEffects[0];
            r.GrantHandles.RemoveAt(1);
            snap.ActiveEffects[0] = r;

            var e = Assert.Throws<SnapshotRefusedException>(() => gc.RestoreSnapshot(snap));
            Assert.That(e.Reason, Is.EqualTo("content-mismatch"));
            Assert.That(gc.GetGrantedAbilities().Count, Is.EqualTo(2), "a refused load changes nothing");
        }

        [Test]
        public void Restore_FromBeforeARegionGrant_NeverReissuesTheKeptGrantsHandle()
        {
            var gc = Gc();
            var snap = gc.CaptureSnapshot(); // no grant yet: LastGrantHandle 0
            var world = new UgasSpatialWorld();
            world.Register(gc);
            var parry = Ability("Parry");
            var stance = Effect("Stance", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(parry));
            var region = ScriptableObject.CreateInstance<RegionDefinition>();
            _spawned.Add(region);
            region.Populate("Dojo", RegionShape.Sphere, 5f, new List<string> { "Zone.Dojo" });
            region.SetAppliedEffects(new List<GameplayEffectDefinition> { stance });
            world.AddRegion(region, Vector3.zero);
            world.Tick();
            var held = gc.GetGrantedAbilities();
            Assert.That(held.Count, Is.EqualTo(1));

            gc.RestoreSnapshot(snap); // the region's instance and its grant stay (§17.4)
            Assert.That(gc.GetAbility(held[0].Handle), Is.SameAs(held[0]));

            AbilitySpecHandle kick = default;
            Assert.DoesNotThrow(() => kick = gc.GrantAbility(Ability("Kick")));
            Assert.That(kick, Is.Not.EqualTo(held[0].Handle));
            Assert.That(gc.GetGrantedAbilities().Count, Is.EqualTo(2));
        }

        [Test]
        public void UngrantAllAbilities_KeepsTheGrantsAnEffectHolds()
        {
            var gc = Gc();
            var attack = gc.GrantAbility(Ability("Attack"));
            var kit = Effect("Kit", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(Ability("Bandage")));
            var instance = gc.ApplyEffect(kit);
            var held = instance.GrantHandles[0];

            gc.UngrantAllAbilities();

            Assert.That(gc.GetAbility(attack), Is.Null);
            Assert.That(gc.GetAbility(held), Is.Not.Null, "§9.8 rule 5: a held grant goes only with its instance");
            Assert.That(gc.CaptureSnapshot().ActiveEffects[0].GrantHandles, Is.EqualTo(new[] { held }));
        }

        [Test]
        public void RefusalCallback_ThatRemovesTheEffect_LeavesNoOrphanGrant()
        {
            var gc = Gc();
            var ward = Effect("Ward", DurationPolicy.HasDuration, 5f, ExecutionPolicy.RunInParallel);
            var broken = Ability("Broken");
            broken.BindEffects(ward, null);
            var relic = Effect("Relic", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(broken), Entry(Ability("Known")));
            gc.OnGrantRefused += (ability, reason) =>
            {
                foreach (var a in gc.Effects.ActiveEffects)
                    if (a.Definition == relic) { gc.RemoveEffect(a.Handle); break; }
            };

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("does not grant 'Broken'"));
            gc.ApplyEffect(relic);

            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(0));
            Assert.That(gc.GetGrantedAbilities(), Is.Empty);
        }

        [Test]
        public void ThrowingCancelCallback_StillTearsTheInstanceDown()
        {
            var gc = Gc();
            var strike = Ability("Strike", new List<AbilityTaskDefinition>
            {
                new AbilityTaskDefinition { Type = "WaitDelay", Params = new List<TaskParam> { new TaskParam { Key = "Duration", Value = "10" } } },
            });
            var sword = Effect("Sword", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(strike));
            var instance = gc.ApplyEffect(sword);
            int handle = instance.Handle;
            gc.BeginActivation("A", gc.GetGrantedAbilities()[0].Handle); // pending: the release cancels it
            bool threw = false;
            gc.OnActivationAttempt += (attempt, e) =>
            {
                if (e == ActivationEvent.Ended || e == ActivationEvent.Cancelled) { threw = true; throw new System.InvalidOperationException("boom"); }
            };

            try { gc.RemoveEffect(handle); } catch (System.InvalidOperationException) { }

            Assert.That(threw, Is.True);
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(0));
            Assert.That(gc.OwnedTags.HasTag("Status.Sword"), Is.False, "its tags are released");
            Assert.That(gc.GetGrantedAbilities(), Is.Empty);
        }

        private RegionDefinition Region(UgasSpatialWorld world, GameplayEffectDefinition applied)
        {
            var region = ScriptableObject.CreateInstance<RegionDefinition>();
            _spawned.Add(region);
            region.Populate("Dojo", RegionShape.Sphere, 5f, new List<string> { "Zone.Dojo" });
            region.SetAppliedEffects(new List<GameplayEffectDefinition> { applied });
            world.AddRegion(region, Vector3.zero);
            return region;
        }

        [Test]
        public void Restore_IntoARegion_SavedGrantTakesItsHandle_RegionGrantMoves()
        {
            var src = Gc();
            var title = Ability("Title");
            var saved = src.GrantAbility(title);
            var snap = src.CaptureSnapshot();

            var dst = Gc();
            var world = new UgasSpatialWorld();
            world.Register(dst);
            var parry = Ability("Parry");
            Region(world, Effect("Stance", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(parry)));
            world.Tick();
            var regionGrant = dst.GetGrantedAbilities()[0];
            Assert.That(regionGrant.Handle, Is.EqualTo(saved), "the region grant sits on the saved handle");

            dst.RestoreSnapshot(snap);

            Assert.That(dst.GetAbility(saved)?.Definition, Is.SameAs(title), "the saved grant is not lost");
            Assert.That(regionGrant.Handle, Is.Not.EqualTo(saved));
            Assert.That(dst.GetAbility(regionGrant.Handle), Is.SameAs(regionGrant));
            var holder = dst.Effects.ActiveEffects[0];
            Assert.That(holder.GrantHandles, Is.EqualTo(new[] { regionGrant.Handle }));
            var kick = dst.GrantAbility(Ability("Kick"));
            Assert.That(kick, Is.Not.EqualTo(saved).And.Not.EqualTo(regionGrant.Handle));
        }

        [Test]
        public void Snapshot_WithARegionHeadAndAWaitingInstance_RoundTrips()
        {
            var gc = Gc();
            var world = new UgasSpatialWorld();
            world.Register(gc);
            var parry = Ability("Parry");
            var stance = Effect("Stance", DurationPolicy.HasDuration, 5f, ExecutionPolicy.RunInSequence, Entry(parry));
            Region(world, stance);
            world.Tick();
            gc.ApplyEffect(stance); // waits behind the region's instance
            Assert.That(gc.GetGrantedAbilities().Count, Is.EqualTo(1));

            var snap = gc.CaptureSnapshot();
            Assert.That(snap.ActiveEffects.Count, Is.EqualTo(1));
            var r = snap.ActiveEffects[0];
            Assert.That(r.ExecutionPolicyState.Value.QueueIndex, Is.EqualTo(0));
            Assert.That(r.GrantHandles?.Count, Is.EqualTo(1));
            Assert.That(snap.LastGrantHandle, Is.EqualTo(r.GrantHandles[0].Value));

            var dst = Gc();
            Assert.DoesNotThrow(() => dst.RestoreSnapshot(snap));
            var after = dst.GetGrantedAbilities();
            Assert.That(after.Count, Is.EqualTo(1));
            Assert.That(after[0].Handle, Is.EqualTo(r.GrantHandles[0]));
            Assert.That(after[0].Definition, Is.SameAs(parry));
        }

        [Test]
        public void ThrowingRefusalCallback_StillMakesTheLaterGrants()
        {
            var gc = Gc();
            var ward = Effect("Ward", DurationPolicy.HasDuration, 5f, ExecutionPolicy.RunInParallel);
            var broken = Ability("Broken");
            broken.BindEffects(ward, null);
            var known = Ability("Known");
            var relic = Effect("Relic", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(broken), Entry(known));
            gc.OnGrantRefused += (ability, reason) => throw new System.InvalidOperationException("boom");

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("does not grant 'Broken'"));
            try { gc.ApplyEffect(relic); } catch (System.InvalidOperationException) { }

            var grants = gc.GetGrantedAbilities();
            Assert.That(grants.Count, Is.EqualTo(1));
            Assert.That(grants[0].Definition, Is.SameAs(known));
            var snap = gc.CaptureSnapshot();
            var dst = Gc();
            dst.OnGrantRefused += (ability, reason) => { };
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("does not grant 'Broken'"));
            Assert.DoesNotThrow(() => dst.RestoreSnapshot(snap));
        }

        [Test]
        public void Restore_RefusesAnInvalidHandleInGrantHandles()
        {
            var gc = Gc();
            var kit = Effect("Kit", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(Ability("Bandage")));
            gc.ApplyEffect(kit);
            var snap = gc.CaptureSnapshot();
            var r = snap.ActiveEffects[0];
            r.GrantHandles = new List<AbilitySpecHandle> { default };
            snap.ActiveEffects[0] = r;

            var e = Assert.Throws<SnapshotRefusedException>(() => gc.RestoreSnapshot(snap));
            Assert.That(e.Reason, Is.EqualTo("malformed"));
            Assert.That(gc.GetGrantedAbilities().Count, Is.EqualTo(1), "a refused load changes nothing");
        }
    

        private GameplayEffectDefinition RefusingRelic(out GameplayAbilityDefinition known)
        {
            var ward = Effect("Ward", DurationPolicy.HasDuration, 5f, ExecutionPolicy.RunInParallel);
            var broken = Ability("Broken");
            broken.BindEffects(ward, null);
            known = Ability("Known");
            var relic = Effect("Relic", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(broken), Entry(known));
            relic.Populate("Relic", DurationPolicy.Infinite, MagnitudeDefinition.Scalable(0f), default, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition>(), new List<string> { "Status.Relic" }, null, new List<string> { "Cue.Relic" });
            return relic;
        }

        [Test]
        public void RefusalCallback_ThatRemovesTheEffect_LeavesNoStrayLoopingCue()
        {
            var gc = Gc();
            var relic = RefusingRelic(out _);
            var cues = new List<CueNotifyType>();
            gc.OnGameplayCue += e => cues.Add(e.Type);
            gc.OnGrantRefused += (ability, reason) =>
            {
                foreach (var a in gc.Effects.ActiveEffects)
                    if (a.Definition == relic) { gc.RemoveEffect(a.Handle); break; }
            };

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("does not grant 'Broken'"));
            gc.ApplyEffect(relic);

            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(0));
            Assert.That(cues, Is.EqualTo(new[] { CueNotifyType.Add, CueNotifyType.Remove }), "the looping cue is stopped last");
        }

        [Test]
        public void ThrowingRefusalCallback_RunsAfterTheApplicationSettles()
        {
            var gc = Gc();
            var relic = RefusingRelic(out _);
            var cues = new List<CueNotifyType>();
            gc.OnGameplayCue += e => cues.Add(e.Type);
            bool sawCue = false;
            gc.OnGrantRefused += (ability, reason) => { sawCue = cues.Count == 1; throw new System.InvalidOperationException("boom"); };

            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("does not grant 'Broken'"));
            Assert.Throws<System.InvalidOperationException>(() => gc.ApplyEffect(relic));

            Assert.That(sawCue, Is.True, "the report comes after the application's cues");
            Assert.That(cues, Is.EqualTo(new[] { CueNotifyType.Add }));
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(1));
        }

        [Test]
        public void ThrowingRefusalCallbackDuringRestore_StillStartsTheRestoredLoopingCues()
        {
            var gc = Gc();
            var relic = RefusingRelic(out _);
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("does not grant 'Broken'"));
            gc.ApplyEffect(relic);
            var snap = gc.CaptureSnapshot();

            var dst = Gc();
            var cues = new List<CueNotifyType>();
            dst.OnGameplayCue += e => cues.Add(e.Type);
            dst.OnGrantRefused += (ability, reason) => throw new System.InvalidOperationException("boom");
            LogAssert.Expect(LogType.Warning, new System.Text.RegularExpressions.Regex("does not grant 'Broken'"));
            Assert.Throws<System.InvalidOperationException>(() => dst.RestoreSnapshot(snap));

            Assert.That(dst.Effects.ActiveEffects.Count, Is.EqualTo(1));
            Assert.That(cues, Is.EqualTo(new[] { CueNotifyType.Add }), "the restored effect's looping cue starts");
        }

        [Test]
        public void Restore_IntoARegionMergeInstance_RetainedGrantTakesTheSavedHandle()
        {
            var parry = Ability("Parry");
            var stance = Effect("Stance", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInMerge, Entry(parry));
            var src = Gc();
            src.ApplyEffect(stance);
            var saved = src.GetGrantedAbilities()[0].Handle;
            var snap = src.CaptureSnapshot();

            var dst = Gc();
            var world = new UgasSpatialWorld();
            world.Register(dst);
            Region(world, stance);
            world.Tick();

            dst.RestoreSnapshot(snap);

            var grant = dst.GetAbility(saved);
            Assert.That(grant?.Definition, Is.SameAs(parry), "the saved handle names the merged instance's grant");
            Assert.That(dst.GetGrantedAbilities().Count, Is.EqualTo(1));
            Assert.That(dst.Effects.ActiveEffects[0].GrantHandles, Is.EqualTo(new[] { saved }));
        }

        [Test]
        public void Restore_MovingARegionGrant_MovesItsAttemptToo()
        {
            var src = Gc();
            var saved = src.GrantAbility(Ability("Title"));
            var snap = src.CaptureSnapshot();

            var dst = Gc();
            var world = new UgasSpatialWorld();
            world.Register(dst);
            var parry = Ability("Parry", new List<AbilityTaskDefinition>
            {
                new AbilityTaskDefinition { Type = "WaitDelay", Params = new List<TaskParam> { new TaskParam { Key = "Duration", Value = "10" } } },
            });
            Region(world, Effect("Stance", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(parry)));
            world.Tick();
            var regionGrant = dst.GetGrantedAbilities()[0];
            Assert.That(regionGrant.Handle, Is.EqualTo(saved));
            var attempt = dst.BeginActivation("A", regionGrant.Handle);
            Assume.That(attempt.Phase, Is.Not.EqualTo(ActivationPhase.Ended));

            dst.RestoreSnapshot(snap);

            Assert.That(regionGrant.Handle, Is.Not.EqualTo(saved));
            Assert.That(attempt.Handle, Is.EqualTo(regionGrant.Handle), "the attempt follows its grant");
        }

        [Test]
        public void Driver_HeldByEntry_SelectsTheNthGrantOfTheAbility()
        {
            var gc = Gc();
            var bandage = Ability("Bandage");
            var kit = gc.ApplyEffect(Effect("Kit", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel,
                Entry(bandage, 1), Entry(Ability("Splint")), Entry(bandage, 2)));
            var s = new Conformance.Scenario();
            s.Timeline.Add(new Conformance.TimelineEntry { Index = 0, Id = "k", Apply = "Kit" });
            var applied = new Dictionary<int, int?> { [0] = kit.Handle };
            var granted = new Dictionary<int, AbilitySpecHandle>();
            AbilitySpecHandle Named(Dictionary<string, object> handle) => Conformance.ScenarioDriver.GrantOf(s,
                new Conformance.TimelineEntry { Handle = handle }, "Bandage", gc, granted, applied);

            Assert.That(Named(new Dictionary<string, object> { ["held_by"] = "k" }), Is.EqualTo(kit.GrantHandles[0]));
            Assert.That(Named(new Dictionary<string, object> { ["held_by"] = "k", ["entry"] = 1.0 }), Is.EqualTo(kit.GrantHandles[2]));
            Assert.That(Named(new Dictionary<string, object> { ["held_by"] = "k", ["entry"] = 2.0 }).IsValid, Is.False);
        }

        [Test]
        public void Restore_MovingARegionGrant_RetransmissionKeepsTheRequestedHandle()
        {
            var src = Gc();
            var saved = src.GrantAbility(Ability("Title"));
            var snap = src.CaptureSnapshot();

            var dst = Gc();
            var world = new UgasSpatialWorld();
            world.Register(dst);
            var parry = Ability("Parry", new List<AbilityTaskDefinition>
            {
                new AbilityTaskDefinition { Type = "WaitDelay", Params = new List<TaskParam> { new TaskParam { Key = "Duration", Value = "10" } } },
            });
            Region(world, Effect("Stance", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(parry)));
            world.Tick();
            var regionGrant = dst.GetGrantedAbilities()[0];
            var attempt = dst.BeginActivation("A", regionGrant.Handle);
            Assume.That(attempt.Phase, Is.Not.EqualTo(ActivationPhase.Ended));

            dst.RestoreSnapshot(snap);
            Assume.That(regionGrant.Handle, Is.Not.EqualTo(saved));

            Assert.That(dst.BeginActivation("A", saved), Is.SameAs(attempt), "an identical retransmission is the same attempt");
            var e = Assert.Throws<UgasActivationException>(() => dst.BeginActivation("A", regionGrant.Handle));
            Assert.That(e.Error, Is.EqualTo(ActivationError.IdentityReused));
        }

        [Test]
        public void Restore_GrantMadeFromAnEffectGrantCancelCallback_Survives()
        {
            var src = Gc();
            var snap = src.CaptureSnapshot();

            var dst = Gc();
            var strike = Ability("Strike", new List<AbilityTaskDefinition>
            {
                new AbilityTaskDefinition { Type = "WaitDelay", Params = new List<TaskParam> { new TaskParam { Key = "Duration", Value = "10" } } },
            });
            dst.ApplyEffect(Effect("Sword", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(strike)));
            dst.BeginActivation("A", dst.GetGrantedAbilities()[0].Handle);
            var kick = Ability("Kick");
            bool granted = false;
            dst.OnActivationAttempt += (attempt, e) =>
            {
                if (granted || (e != ActivationEvent.Cancelled && e != ActivationEvent.Ended)) return;
                granted = true;
                dst.GrantAbility(kick);
            };

            dst.RestoreSnapshot(snap);

            Assert.That(granted, Is.True);
            Assert.That(dst.GetAbility("Kick"), Is.Not.Null, "the restore does not delete a grant its callbacks made");
        }

        // Review PR 105 (round 9), finding 1: a restore started from a cancel callback of an instance's teardown is
        // refused before it changes anything, so no instance reuses the ending one's handle before its cues stop.
        [Test]
        public void Restore_FromACancelCallbackDuringRemoval_IsRefused()
        {
            var gc = Gc();
            var snap = gc.CaptureSnapshot(); // empty, LastEffectHandle 0
            var strike = Ability("Strike", new List<AbilityTaskDefinition>
            {
                new AbilityTaskDefinition { Type = "WaitDelay", Params = new List<TaskParam> { new TaskParam { Key = "Duration", Value = "10" } } },
            });
            var sword = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(sword);
            sword.Populate("Sword", DurationPolicy.Infinite, default, default, ExecutionPolicy.RunInParallel, 0, null,
                new List<string>(), null, new List<string> { "GameplayCue.Sword" });
            sword.SetGrantedAbilities(new List<EffectAbilityGrant> { Entry(strike) });
            var live = new HashSet<string>();
            gc.Effects.OnCue += (tag, type, handle) =>
            {
                if (type == CueNotifyType.Add) live.Add(tag + "@" + handle);
                else if (type == CueNotifyType.Remove) live.Remove(tag + "@" + handle);
            };
            Assert.That(gc.ApplyEffect(sword).Handle, Is.EqualTo(1));
            gc.BeginActivation("A", gc.GetGrantedAbilities()[0].Handle);
            bool tried = false;
            UgasException refused = null;
            gc.OnActivationAttempt += (attempt, e) =>
            {
                if (tried || (e != ActivationEvent.Cancelled && e != ActivationEvent.Ended)) return;
                tried = true;
                try { gc.RestoreSnapshot(snap); gc.ApplyEffect(sword); }
                catch (UgasException x) { refused = x; }
            };

            gc.RemoveEffect(1);

            Assert.That(tried, Is.True);
            Assert.That(refused, Is.Not.Null, "a restore during an instance's teardown is refused");
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(0));
            Assert.That(live, Is.Empty);
        }

        [Test]
        public void CancelCallbackDuringRemoval_StillReadsTheInstancesModifiers()
        {
            var set = ScriptableObject.CreateInstance<AttributeSetDefinition>();
            _spawned.Add(set);
            set.Populate("Stats", null, new List<AttributeDefinition> { new AttributeDefinition { Name = "Strength", DefaultBaseValue = 10f } });
            var gc = Gc();
            gc.RegisterAttributeSet(new RuntimeAttributeSet(set));
            var strike = Ability("Strike", new List<AbilityTaskDefinition>
            {
                new AbilityTaskDefinition { Type = "WaitDelay", Params = new List<TaskParam> { new TaskParam { Key = "Duration", Value = "10" } } },
            });
            var sword = Effect("Sword", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(strike));
            sword.Populate("Sword", DurationPolicy.Infinite, default, default, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition> { new ModifierDefinition { Attribute = "Strength", Operation = ModifierOp.Add, Magnitude = MagnitudeDefinition.Scalable(5f) } },
                new List<string> { "Status.Sword" }, null, null);
            var instance = gc.ApplyEffect(sword);
            gc.BeginActivation("A", gc.GetGrantedAbilities()[0].Handle);
            float seen = float.NaN;
            bool tagged = false;
            gc.OnActivationAttempt += (attempt, e) =>
            {
                if (e != ActivationEvent.Cancelled && e != ActivationEvent.Ended) return;
                gc.RecalculateAttributes();
                seen = gc.GetCurrentValue("Strength");
                tagged = gc.OwnedTags.HasTag("Status.Sword");
            };

            gc.RemoveEffect(instance.Handle);

            Assert.That(tagged, Is.True, "its tags go after its grants");
            Assert.That(seen, Is.EqualTo(15f).Within(1e-4f), "its modifiers go after its grants, with its tags");
            Assert.That(gc.GetCurrentValue("Strength"), Is.EqualTo(10f).Within(1e-4f));
        }

        [Test]
        public void Restore_QueuedBehindARegionSequenceInstance_RegionGrantKeepsItsHandle()
        {
            var parry = Ability("Parry");
            var stance = Effect("Stance", DurationPolicy.HasDuration, 5f, ExecutionPolicy.RunInSequence, Entry(parry));
            var src = Gc();
            src.ApplyEffect(stance);
            var saved = src.GetGrantedAbilities()[0].Handle;
            var snap = src.CaptureSnapshot();

            var dst = Gc();
            dst.GrantAbility(Ability("Kick")); // moves the region grant off the saved handle
            var world = new UgasSpatialWorld();
            world.Register(dst);
            Region(world, stance);
            world.Tick();
            var regionGrant = dst.GetGrantedAbilities()[1];
            Assume.That(regionGrant.Handle, Is.Not.EqualTo(saved));
            var before = regionGrant.Handle;

            dst.RestoreSnapshot(snap);

            Assert.That(dst.Effects.QueuedEffects.Count, Is.EqualTo(1), "the record waits behind the region's instance");
            Assert.That(regionGrant.Handle, Is.EqualTo(before), "a waiting record makes no grant: the region's grant keeps its handle");
            Assert.That(dst.GetAbility(saved), Is.Null);
        }

        [Test]
        public void ThrowingTagChangeHandler_RunsAfterTheGrants_AndTheStateRoundTrips()
        {
            var gc = Gc();
            var parry = Ability("Parry");
            var stance = Effect("Stance", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, Entry(parry));
            int grantsSeen = -1;
            gc.RecalculateAttributes(); // initializes the controller
            gc.OwnedTags.OnTagChanged += (tag, present) =>
            {
                grantsSeen = gc.GetGrantedAbilities().Count;
                throw new System.InvalidOperationException("boom");
            };

            Assert.Throws<System.InvalidOperationException>(() => gc.ApplyEffect(stance));

            Assert.That(grantsSeen, Is.EqualTo(1), "the handler reads the state after the whole application");
            Assert.That(gc.GetGrantedAbilities().Count, Is.EqualTo(1));
            var snap = gc.CaptureSnapshot();
            Assert.DoesNotThrow(() => Gc().RestoreSnapshot(snap));
        }

        [Test]
        public void TagRemovalHandler_DuringTick_AppliesAtTheExpiryInstant_WhateverTheTickSize()
        {
            var gc = Gc();
            var first = Effect("First", DurationPolicy.HasDuration, 2f, ExecutionPolicy.RunInParallel);
            var follow = Effect("Follow", DurationPolicy.HasDuration, 1f, ExecutionPolicy.RunInParallel);
            gc.RecalculateAttributes(); // initializes the controller
            bool done = false;
            gc.OwnedTags.OnTagChanged += (tag, present) =>
            {
                if (present || done || gc.OwnedTags.HasTag("Status.First")) return;
                done = true;
                gc.ApplyEffect(follow);
            };
            gc.ApplyEffect(first);

            gc.Effects.Tick(5f);

            Assert.That(done, Is.True);
            Assert.That(gc.OwnedTags.HasTag("Status.Follow"), Is.False, "applied at 2, the follow-up expired at 3");
        }

        [Test]
        public void CancelCallbackDuringRemoval_KeepsEqualPriorityOverrideOrder()
        {
            var set = ScriptableObject.CreateInstance<AttributeSetDefinition>();
            _spawned.Add(set);
            set.Populate("Stats", null, new List<AttributeDefinition> { new AttributeDefinition { Name = "Strength", DefaultBaseValue = 10f } });
            var gc = Gc();
            gc.RegisterAttributeSet(new RuntimeAttributeSet(set));
            var strike = Ability("Strike", new List<AbilityTaskDefinition>
            {
                new AbilityTaskDefinition { Type = "WaitDelay", Params = new List<TaskParam> { new TaskParam { Key = "Duration", Value = "10" } } },
            });
            GameplayEffectDefinition Override(string name, float value, params EffectAbilityGrant[] grants)
            {
                var e = Effect(name, DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel, grants);
                e.Populate(name, DurationPolicy.Infinite, default, default, ExecutionPolicy.RunInParallel, 0,
                    new List<ModifierDefinition> { new ModifierDefinition { Attribute = "Strength", Operation = ModifierOp.Override, Magnitude = MagnitudeDefinition.Scalable(value) } },
                    new List<string> { "Status." + name }, null, null);
                return e;
            }
            var older = gc.ApplyEffect(Override("Older", 20f, Entry(strike)));
            gc.ApplyEffect(Override("Newer", 30f));
            gc.RecalculateAttributes();
            Assume.That(gc.GetCurrentValue("Strength"), Is.EqualTo(30f).Within(1e-4f));
            gc.BeginActivation("A", gc.GetGrantedAbilities()[0].Handle);
            float seen = float.NaN;
            gc.OnActivationAttempt += (attempt, e) =>
            {
                if (e != ActivationEvent.Cancelled && e != ActivationEvent.Ended) return;
                gc.RecalculateAttributes();
                seen = gc.GetCurrentValue("Strength");
            };

            gc.RemoveEffect(older.Handle);

            Assert.That(seen, Is.EqualTo(30f).Within(1e-4f), "the ending instance keeps its place in application order");
            Assert.That(gc.GetCurrentValue("Strength"), Is.EqualTo(30f).Within(1e-4f));
        }

        [Test]
        public void TagHandlerOnALaterMember_ApplyingToAnEarlierOne_SettlesAtTheSameInstant()
        {
            var a = Gc();
            var b = Gc();
            var world = new UgasWorld();
            world.Add(a);
            world.Add(b);
            var first = Effect("First", DurationPolicy.HasDuration, 2f, ExecutionPolicy.RunInParallel);
            var mark = Effect("Mark", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var follow = Effect("Follow", DurationPolicy.HasDuration, 1f, ExecutionPolicy.RunInParallel);
            a.RecalculateAttributes();
            b.RecalculateAttributes();
            b.OwnedTags.OnTagChanged += (tag, present) =>
            {
                if (!present && !b.OwnedTags.HasTag("Status.First") && !a.OwnedTags.HasTag("Status.Mark")) a.ApplyEffect(mark);
            };
            double seenAt = double.NaN;
            a.OwnedTags.OnTagChanged += (tag, present) =>
            {
                if (!present || !double.IsNaN(seenAt) || !a.OwnedTags.HasTag("Status.Mark")) return;
                seenAt = world.Now;
                a.ApplyEffect(follow);
            };
            b.ApplyEffect(first);

            world.Tick(5f);
            world.CloseInstant();

            Assert.That(seenAt, Is.EqualTo(2d), "the earlier member's handler runs at the instant it was raised");
            Assert.That(a.OwnedTags.HasTag("Status.Follow"), Is.False, "applied at 2, the follow-up expired at 3");
        }

        [Test]
        public void Driver_HeldBy_MatchesTheControllerAsWellAsTheHandle()
        {
            const string json = @"{""id"":""held-by-two-controllers"",""duration"":3,
""world"":{""controllers"":[{""id"":""a"",""attributes"":[{""Name"":""Mana"",""BaseValue"":1}]},{""id"":""b"",""attributes"":[{""Name"":""Mana"",""BaseValue"":1}]}],
""effects"":[{""Name"":""Rage"",""DurationPolicy"":""Infinite"",""GrantedAbilities"":[{""AbilityClass"":""Roar""}]}]},
""timeline"":[{""at"":0,""apply"":""Rage"",""target"":""a"",""id"":""ra""},{""at"":1,""apply"":""Rage"",""target"":""b"",""id"":""rb""}],
""expect"":[{""check"":""grants"",""at"":2,""controller"":""b"",""grants"":[{""ability"":""Roar"",""level"":1,""held_by"":""rb""}]}]}";
            string path = System.IO.Path.Combine(Application.temporaryCachePath, "held-by-two-controllers.json");
            System.IO.File.WriteAllText(path, json);
            var s = Conformance.Scenario.LoadFile(path);
            List<object> observed;
            using (var world = Conformance.WorldBuilder.Build(s))
                observed = Conformance.ScenarioDriver.Run(s, world, Conformance.StepMode.Landing);

            var grants = (List<object>)((Dictionary<string, object>)observed[0])["grants"];
            Assert.That(grants.Count, Is.EqualTo(1));
            Assert.That(((Dictionary<string, object>)grants[0])["held_by"], Is.EqualTo("rb"));
        }

        [Test]
        public void TagRemovalHandler_ExpiryPendingAtTickStart_AppliesAtTheExpiryInstant()
        {
            var gc = Gc();
            var first = Effect("First", DurationPolicy.HasDuration, 2f, ExecutionPolicy.RunInParallel);
            var follow = Effect("Follow", DurationPolicy.HasDuration, 1f, ExecutionPolicy.RunInParallel);
            gc.RecalculateAttributes();
            bool done = false;
            gc.OwnedTags.OnTagChanged += (tag, present) =>
            {
                if (present || done || gc.OwnedTags.HasTag("Status.First")) return;
                done = true;
                gc.ApplyEffect(follow);
            };
            gc.ApplyEffect(first);

            gc.Effects.Tick(2f); // the expiry at 2 stays pending
            gc.Effects.Tick(3f);

            Assert.That(done, Is.True);
            Assert.That(gc.OwnedTags.HasTag("Status.Follow"), Is.False, "same as Tick(5): applied at 2, expired at 3");
        }

        [Test]
        public void TagRemovalHandler_CallingCloseInstant_RunsOncePerRemoval()
        {
            var gc = Gc();
            var a = Effect("A", DurationPolicy.HasDuration, 2f, ExecutionPolicy.RunInParallel);
            var b = Effect("B", DurationPolicy.HasDuration, 2f, ExecutionPolicy.RunInParallel);
            gc.RecalculateAttributes();
            var removed = new List<GameplayTag>();
            gc.OwnedTags.OnTagChanged += (tag, present) =>
            {
                if (present) return;
                removed.Add(tag);
                gc.Effects.CloseInstant();
            };
            gc.ApplyEffect(a);
            gc.ApplyEffect(b);

            gc.Effects.Tick(5f);

            Assert.That(removed.Count, Is.EqualTo(2), "each removal handled once");
            Assert.That(removed[0], Is.Not.EqualTo(removed[1]));
        }

        [Test]
        public void ThrowingRemoveCue_OnExpiry_StillDeliversTheTagRemoval()
        {
            var gc = Gc();
            var e = Effect("Burn", DurationPolicy.HasDuration, 2f, ExecutionPolicy.RunInParallel);
            e.Populate("Burn", DurationPolicy.HasDuration, MagnitudeDefinition.Scalable(2f), default, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition>(), new List<string> { "Status.Burn" }, null, new List<string> { "Cue.Burn" });
            gc.RecalculateAttributes();
            bool removed = false;
            gc.OwnedTags.OnTagChanged += (tag, present) => { if (!present) removed = true; };
            gc.Effects.OnCue += (tag, type, handle) => { if (type == CueNotifyType.Remove) throw new System.InvalidOperationException("cue"); };
            gc.ApplyEffect(e);

            var ex = Assert.Throws<System.InvalidOperationException>(() => gc.Effects.Tick(5f));

            Assert.That(ex.Message, Is.EqualTo("cue"), "the original failure propagates");
            Assert.That(removed, Is.True);
        }
    }
}
