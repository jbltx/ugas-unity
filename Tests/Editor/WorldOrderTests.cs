using System;
using System.Collections.Generic;
using System.Globalization;
using Jbltx.Ugas.Abilities;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Kernel;
using Jbltx.Ugas.Runtime;
using NUnit.Framework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// SPEC §9.3 rule 4 and §10.7 rule 8 across controllers: controllers in one <see cref="UgasWorld"/> share a
    /// clock, and at one instant every wait (in the order it began waiting), then every periodic execution, then
    /// every expiry is processed, each group in world-wide order, whatever controller owns it and whichever
    /// controller was created first.
    /// </summary>
    [TestFixture]
    public class WorldOrderTests
    {
        private readonly List<Object> _spawned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _spawned) if (o != null) Object.DestroyImmediate(o);
            _spawned.Clear();
        }

        private UgasController Controller(string name, float charisma = 10f, float health = 100f)
        {
            var set = ScriptableObject.CreateInstance<AttributeSetDefinition>();
            _spawned.Add(set);
            set.Populate("S", null, new List<AttributeDefinition>
            {
                new AttributeDefinition { Name = "Charisma", DefaultBaseValue = charisma, Category = AttributeCategory.Statistic },
                new AttributeDefinition { Name = "Health", DefaultBaseValue = health, Category = AttributeCategory.Statistic },
            });
            var go = new GameObject(name);
            _spawned.Add(go);
            var gc = go.AddComponent<UgasController>();
            gc.RegisterAttributeSet(new RuntimeAttributeSet(set));
            return gc;
        }

        private GameplayEffectDefinition Effect(string name, float duration, double period, string attribute, MagnitudeDefinition magnitude)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate(name, DurationPolicy.HasDuration, MagnitudeDefinition.Scalable(duration),
                new PeriodDefinition { Period = period }, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition> { new ModifierDefinition { Attribute = attribute, Operation = ModifierOp.Add, Magnitude = magnitude } },
                null, null, null);
            return e;
        }

        private GameplayEffectDefinition Instant(string name)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate(name, DurationPolicy.Instant, default, default, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition> { new ModifierDefinition { Attribute = "Health", Operation = ModifierOp.Add, Magnitude = MagnitudeDefinition.Scalable(1f) } },
                null, null, null);
            return e;
        }

        private static AbilityTaskDefinition Task(string type, string key, string value) =>
            new AbilityTaskDefinition { Type = type, Params = new List<TaskParam> { new TaskParam { Key = key, Value = value } } };

        private void Grant(UgasController gc, string name, params AbilityTaskDefinition[] tasks)
        {
            var so = ScriptableObject.CreateInstance<GameplayAbilityDefinition>();
            _spawned.Add(so);
            so.Populate(name, default, new List<AbilityTaskDefinition>(tasks), null, null);
            gc.GrantAbility(so);
        }

        private static readonly MagnitudeDefinition SourceCharisma = new MagnitudeDefinition
        {
            Type = MagnitudeType.AttributeBased, BackingAttribute = "Charisma", Source = MagnitudeSource.Source, Coefficient = 1f,
        };

        // E07: Fanfare (+10 Charisma for 2) on the bard; Song (bard's Charisma to the ally's Health, every 1 for 3).
        private (UgasController bard, UgasController ally, UgasWorld world) Song(bool allyFirst, bool share = true)
        {
            UgasController bard, ally;
            if (allyFirst) { ally = Controller("ally"); bard = Controller("bard"); }
            else { bard = Controller("bard"); ally = Controller("ally"); }
            var world = new UgasWorld();
            if (share) { world.Add(bard); world.Add(ally); }
            var fanfare = Effect("Fanfare", 2f, 0, "Charisma", MagnitudeDefinition.Scalable(10f));
            var song = Effect("Song", 3f, 1.0, "Health", SourceCharisma);
            bard.ApplyEffect(fanfare);
            ally.ApplyEffect(song, 1, bard, null);
            return (bard, ally, world);
        }

        private static void Run(UgasWorld world, double total, string mode)
        {
            switch (mode)
            {
                case "One":
                    world.Tick((float)total);
                    break;
                case "Tenths":
                    for (int i = 0; i < (int)Math.Round(total * 10); i++) world.Tick(0.1f);
                    break;
                case "Landing":
                    for (int i = 0; i < (int)Math.Round(total); i++) world.Tick(1f);
                    break;
            }
            world.CloseInstant();
        }

        private static readonly string[] Modes = { "One", "Tenths", "Landing" };

        [Test]
        public void ExecutionOnOneController_PrecedesExpiryOnAnother_WhicheverWasCreatedFirst(
            [ValueSource(nameof(Modes))] string mode, [Values(false, true)] bool allyFirst)
        {
            var (bard, ally, world) = Song(allyFirst);
            Run(world, 2.5, mode);
            Assert.That(ally.GetBaseValue("Health"), Is.EqualTo(140f), "the execution at 2 reads Fanfare, expiring at 2");
            Assert.That(bard.GetCurrentValue("Charisma"), Is.EqualTo(10f));
            Run(world, 1.0, mode);
            Assert.That(ally.GetBaseValue("Health"), Is.EqualTo(150f));
        }

        [Test]
        public void MovingToAFreshWorld_KeepsTheFinalExecutionWithTheExpiry()
        {
            // On an old clock the expiry and the last execution are one instant only within its rounding;
            // a rebase onto a fresh world must keep them together rather than re-judge them more strictly.
            var gc = Controller("old");
            gc.World.Tick(1_000_000f);
            gc.Effects.CloseInstant();
            int executions = 0;
            gc.Effects.OnEffectExecuted += (_, __) => executions++;
            gc.ApplyEffect(Effect("Fast", 0.1f, 1.0 / 60.0, "Health", MagnitudeDefinition.Scalable(1f)));
            var world = new UgasWorld();
            world.Add(gc);
            world.Tick(0.2f);
            world.CloseInstant();
            Assert.That(executions, Is.EqualTo(6));
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(0));
        }

        [Test]
        public void MovingToAWorld_KeepsAnExpiryAndANearbyExecutionDistinct([Values(0f, 1_000_000f)] float worldClock)
        {
            // A buff expiring at 1 (tolerance 1e-9 of its duration) and a next execution at 1 + 5e-10 (tolerance
            // 1e-9 of a 0.25 period) are two instants on the old clock: the expiry, then an execution without the
            // buff. Moving to a world, even one whose larger clock widens the tolerance, must keep them so.
            var gc = Controller("old");
            gc.ApplyEffect(Effect("Buff", 1f, 0, "Charisma", MagnitudeDefinition.Scalable(10f)));
            gc.World.Tick(0.75f);
            gc.World.Tick(5e-10f);
            gc.Effects.CloseInstant();
            gc.ApplyEffect(Effect("Song", 2f, 0.25, "Health", SourceCharisma), 1, gc, null);
            var world = new UgasWorld();
            if (worldClock > 0f) { world.Tick(worldClock); world.CloseInstant(); }
            world.Add(gc);
            world.Tick(0.3f);
            world.CloseInstant();
            Assert.That(gc.GetCurrentValue("Charisma"), Is.EqualTo(10f));
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(110f), "the first execution, after the expiry, reads Charisma 10");
        }

        // Applies a buff (+10 Charisma for buffDuration) and a song (reads Charisma into Health every period for
        // songDuration) at clock `age`, optionally moves the controller to a fresh world, then runs to the end.
        // Returns the executions and expiries in order, each with the Health it left, and the final Health.
        private List<string> CoincidenceRun(float age, float buffDuration, float songDuration, double period, bool rebase)
        {
            var gc = Controller("c");
            if (age > 0f) { gc.World.Tick(age); gc.World.CloseInstant(); }
            gc.ApplyEffect(Effect("Buff", buffDuration, 0, "Charisma", MagnitudeDefinition.Scalable(10f)));
            gc.ApplyEffect(Effect("Song", songDuration, period, "Health", SourceCharisma), 1, gc, null);
            var world = gc.World;
            if (rebase) { world = new UgasWorld(); world.Add(gc); }
            var log = new List<string>();
            gc.Effects.OnEffectEvent += e =>
            {
                if (e.Kind == EffectEventKind.Executed || e.Kind == EffectEventKind.Expired)
                    log.Add(e.Kind + ":" + e.EffectName);
            };
            float step = (float)(period / 4);
            int steps = (int)Math.Ceiling((songDuration + period) / step);
            for (int i = 0; i < steps; i++) world.Tick(step);
            world.CloseInstant();
            log.Add("Health=" + gc.GetBaseValue("Health").ToString(CultureInfo.InvariantCulture));
            return log;
        }

        [Test]
        public void MovingToAFreshWorld_KeepsALaterExecutionInAnotherEffectsExpiryInstant()
        {
            // At clock 1e6 a 0.016 buff expires in the same instant as the second execution (0.016) of a song
            // every 0.008: that execution reads the buff. Rebasing only the next execution let the second one
            // drift past the buff's expiry on the new clock.
            var reference = CoincidenceRun(1_000_000f, 0.016f, 0.024f, 0.008, false);
            var moved = CoincidenceRun(1_000_000f, 0.016f, 0.024f, 0.008, true);
            Assert.That(moved, Is.EqualTo(reference));
        }

        [Test]
        public void MovingToAFreshWorld_KeepsEveryLaterExecutionsRelationToAnotherEffectsExpiry(
            [Values(0f, 1_000f, 1_000_000f)] float age, [Values(0.008, 0.1, 0.25)] double period, [Values(1, 2, 3, 4, 5)] int k)
        {
            float buff = (float)(k * period);
            float song = (float)((k + 2) * period);
            var reference = CoincidenceRun(age, buff, song, period, false);
            var moved = CoincidenceRun(age, buff, song, period, true);
            Assert.That(moved, Is.EqualTo(reference), string.Join(", ", reference));
        }

        [Test]
        public void MovingToAFreshWorld_KeepsAnExpiryWithAnotherEffectsSameInstantExecution()
        {
            // At 1e6 a 0.016 buff and a 0.016 period are one instant within the old clock's rounding; on a fresh
            // clock they must stay one, so the execution still reads the buff (executions precede expiries).
            var gc = Controller("old");
            gc.World.Tick(1_000_000f);
            gc.Effects.CloseInstant();
            gc.ApplyEffect(Effect("Buff", 0.016f, 0, "Charisma", MagnitudeDefinition.Scalable(10f)));
            gc.ApplyEffect(Effect("Song", 0.02f, 0.016, "Health", SourceCharisma), 1, gc, null);
            var world = new UgasWorld();
            world.Add(gc);
            world.Tick(0.03f);
            world.CloseInstant();
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(120f), "the execution at 0.016 reads the buff expiring then");
            Assert.That(gc.GetCurrentValue("Charisma"), Is.EqualTo(10f));
        }

        [Test]
        public void RemovingTheLoneMember_MovesItOut_SoALaterJoinerDoesNotAdvanceIt()
        {
            var a = Controller("a");
            var b = Controller("b");
            var old = a.World;
            old.Remove(a.Effects);
            Assert.That(a.World, Is.Not.SameAs(old));
            Assert.That(old.Members, Is.Empty);
            CollectionAssert.AreEqual(new[] { a.Effects }, a.World.Members);
            old.Add(b);
            b.Tick(1f);
            Assert.That(a.Effects.Now, Is.EqualTo(0.0));
            Assert.That(b.Effects.Now, Is.EqualTo(1.0).Within(1e-12));
        }

        [Test]
        public void EveryLiveSystem_BelongsToExactlyOneWorld()
        {
            var a = Controller("a");
            var b = Controller("b");
            var c = Controller("c");
            var world = new UgasWorld();
            world.Add(a);
            world.Add(b);
            world.Add(c);
            world.Remove(b.Effects);
            world.Remove(a.Effects);
            world.Remove(c.Effects);
            foreach (var g in new[] { a, b, c })
            {
                CollectionAssert.Contains(g.World.Members, g.Effects);
                foreach (var other in new[] { a, b, c })
                    if (other != g) CollectionAssert.DoesNotContain(other.World.Members, g.Effects);
                CollectionAssert.DoesNotContain(world.Members, g.Effects);
            }
            Assert.That(world.Members, Is.Empty);
        }

        [Test]
        public void SeparateWorlds_KeepTheirOwnOrder()
        {
            // Without a shared world the bard, ticked first, expires Fanfare before the ally executes: the gap
            // the shared world closes. Kept to pin that a lone controller is unchanged.
            var (bard, ally, _) = Song(allyFirst: false, share: false);
            bard.Tick(2f);
            ally.Tick(2f);
            bard.Effects.CloseInstant();
            ally.Effects.CloseInstant();
            Assert.That(ally.GetBaseValue("Health"), Is.EqualTo(130f));
        }

        [Test]
        public void ControllerTick_AdvancesTheWholeWorld()
        {
            var (bard, ally, world) = Song(allyFirst: false);
            ally.Tick(2.5f);
            Assert.That(world.Now, Is.EqualTo(2.5).Within(1e-12));
            Assert.That(bard.Effects.Now, Is.EqualTo(2.5).Within(1e-12));
            Assert.That(ally.GetBaseValue("Health"), Is.EqualTo(140f));
        }

        [Test]
        public void Executions_RunInWorldActivationOrder_AcrossControllers()
        {
            var a = Controller("a");
            var b = Controller("b");
            var world = new UgasWorld();
            world.Add(a);
            world.Add(b);
            var log = new List<string>();
            // OnEffectExecuted runs as each execution happens; OnEffectEvent is held until the instant commits.
            a.Effects.OnEffectExecuted += (def, _) => log.Add("a:" + def.EffectName);
            b.Effects.OnEffectExecuted += (def, _) => log.Add("b:" + def.EffectName);
            var tick = Effect("Tick", 5f, 1.0, "Health", MagnitudeDefinition.Scalable(1f));
            var tock = Effect("Tock", 5f, 1.0, "Health", MagnitudeDefinition.Scalable(1f));
            b.ApplyEffect(tick);
            a.ApplyEffect(tock);
            b.ApplyEffect(tock);
            world.Tick(1f);
            world.CloseInstant();
            CollectionAssert.AreEqual(new[] { "b:Tick", "a:Tock", "b:Tock" }, log);
        }

        [Test]
        public void ControllerDestroyedDuringAnOperation_LeavesTheWorld_AndRunsNoMoreEffects()
        {
            var a = Controller("a");
            var b = Controller("b");
            var world = new UgasWorld();
            world.Add(a);
            world.Add(b);
            var log = new List<string>();
            var aEffects = a.Effects;
            var onDestroy = typeof(UgasController).GetMethod("OnDestroy", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            aEffects.OnEffectExecuted += (def, _) =>
            {
                log.Add("a:" + def.EffectName);
                // Destroyed mid-operation. EditMode does not call OnDestroy; invoke it as the engine would.
                onDestroy.Invoke(a, null);
            };
            b.Effects.OnEffectExecuted += (def, _) => log.Add("b:" + def.EffectName);
            var pulse = Effect("Pulse", 10f, 1.0, "Health", MagnitudeDefinition.Scalable(1f));
            a.ApplyEffect(pulse);
            b.ApplyEffect(pulse);
            world.Tick(1f);
            world.CloseInstant();
            world.Tick(1f);
            world.CloseInstant();
            world.Tick(1f);
            world.CloseInstant();
            CollectionAssert.AreEqual(new[] { "a:Pulse", "b:Pulse", "b:Pulse", "b:Pulse" }, log);
            CollectionAssert.DoesNotContain(world.Members, aEffects);
        }

        [Test]
        public void Waits_CompleteInTheOrderTheyBeganWaiting_AcrossControllers([ValueSource(nameof(Modes))] string mode)
        {
            var first = Controller("first");
            var second = Controller("second");
            var world = new UgasWorld();
            world.Add(first);
            world.Add(second);
            var log = new List<string>();
            foreach (var gc in new[] { first, second })
            {
                var who = gc.name;
                var hit = Instant("Hit");
                gc.RegisterEffect(hit);
                // OnEffectExecuted runs as each execution happens; OnEffectEvent is held until the instant commits.
                gc.Effects.OnEffectExecuted += (def, _) =>
                {
                    if (def.EffectName == "Hit") log.Add(who);
                    if (def.EffectName == "Tick" && gc.Effects.Now > 1.5) log.Add("execution");
                };
                Grant(gc, "GA_Wait", Task("WaitDelay", "Duration", "2"), Task("ApplyEffectToOwner", "EffectClass", "Hit"));
            }
            // A periodic execution due at the same instant comes after both waits.
            first.ApplyEffect(Effect("Tick", 5f, 1.0, "Health", MagnitudeDefinition.Scalable(1f)));
            // The later-created controller begins waiting first.
            Assert.That(second.TryActivateAbility("GA_Wait"), Is.True);
            Assert.That(first.TryActivateAbility("GA_Wait"), Is.True);
            Run(world, 2.0, mode);
            CollectionAssert.AreEqual(new[] { "second", "first", "execution" }, log);
        }

        [Test]
        public void Add_KeepsTimeLeft_AndOrdersAfterTheWorld()
        {
            var a = Controller("a");
            var b = Controller("b");
            var world = new UgasWorld();
            world.Add(a);
            world.Tick(1f); // the world's clock reads 1
            var log = new List<string>();
            a.Effects.OnEffectEvent += e => { if (e.Kind == EffectEventKind.Expired) log.Add("a @" + e.DueTime.ToString(CultureInfo.InvariantCulture)); };
            b.Effects.OnEffectEvent += e => { if (e.Kind == EffectEventKind.Expired) log.Add("b @" + e.DueTime.ToString(CultureInfo.InvariantCulture)); };
            var buff = Effect("Buff", 2f, 0, "Charisma", MagnitudeDefinition.Scalable(1f));
            b.ApplyEffect(buff); // b's own clock reads 0: expires at 2 on it
            a.ApplyEffect(buff); // expires at 3 on the world's clock
            world.Add(b);        // 2 left on b: expires at 3 on the world's clock, after a's
            world.Tick(2f);
            world.CloseInstant();
            CollectionAssert.AreEqual(new[] { "a @3", "b @3" }, log);
        }

        [Test]
        public void Snapshot_CapturedInASharedWorld_ClosesTheWorldInstant_AndRestores()
        {
            var (bard, ally, world) = Song(allyFirst: false);
            world.Tick(2f);
            // Capturing the bard closes the instant of the whole world: the ally's execution at 2 still reads Fanfare.
            bard.CaptureSnapshot();
            var snap = ally.CaptureSnapshot();
            Assert.That(ally.GetBaseValue("Health"), Is.EqualTo(140f));
            Assert.That(snap.ActiveEffects.Count, Is.EqualTo(1));

            // Restore into a fresh ally in the same world: Song resumes with 1 left and reads the bard at 3.
            var restored = Controller("restored");
            world.Add(restored);
            restored.RegisterEffect(ally.Effects.ActiveEffects[0].Definition);
            ally.RemoveEffect(ally.Effects.ActiveEffects[0].Handle);
            restored.RestoreSnapshot(snap);
            Assert.That(restored.GetBaseValue("Health"), Is.EqualTo(140f));
            world.Tick(1f);
            world.CloseInstant();
            Assert.That(restored.GetBaseValue("Health"), Is.EqualTo(150f), "the last execution, at Song's expiry, reads Charisma 10");
            Assert.That(restored.Effects.ActiveEffects.Count, Is.EqualTo(0));
        }

        [Test]
        public void PostCommitSubscribers_OnEveryMember_SeeNoOperationInProgress([Values(false, true)] bool bFirst)
        {
            var a = Controller("a");
            var b = Controller("b");
            var world = new UgasWorld();
            if (bFirst) { world.Add(b); world.Add(a); } else { world.Add(a); world.Add(b); }
            var buff = Effect("Buff", 1f, 0, "Charisma", MagnitudeDefinition.Scalable(1f));
            a.ApplyEffect(buff);
            b.ApplyEffect(buff);
            var seen = new List<string>();
            a.Effects.OnEffectEvent += e =>
            {
                if (e.Kind != EffectEventKind.Expired) return;
                seen.Add("a " + world.OperationInProgress);
                a.CaptureSnapshot();
            };
            b.Effects.OnEffectEvent += e =>
            {
                if (e.Kind != EffectEventKind.Expired) return;
                seen.Add("b " + world.OperationInProgress);
                b.CaptureSnapshot();
            };
            world.Tick(1f);
            world.CloseInstant();
            CollectionAssert.AreEquivalent(new[] { "a False", "b False" }, seen);
        }

        [Test]
        public void IdleTick_DoesNotAllocate()
        {
            var solo = Controller("Solo");
            var a = Controller("A");
            var b = Controller("B");
            var world = new UgasWorld();
            world.Add(a);
            world.Add(b);
            for (int i = 0; i < 100; i++) { solo.World.Tick(0.016f); world.Tick(0.016f); world.CloseInstant(); }

            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++) solo.World.Tick(0.016f);
            long singleton = GC.GetAllocatedBytesForCurrentThread() - before;

            before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 1000; i++) { world.Tick(0.016f); world.CloseInstant(); }
            long shared = GC.GetAllocatedBytesForCurrentThread() - before;

            Assert.That(singleton, Is.EqualTo(0), "singleton world");
            Assert.That(shared, Is.EqualTo(0), "two-member world");
        }
    }
}
