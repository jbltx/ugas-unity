using System.Collections.Generic;
using System.Text.RegularExpressions;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Kernel;
using Jbltx.Ugas.Persistence;
using Jbltx.Ugas.Runtime;
using Jbltx.Ugas.Spatial;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// SPEC §9.2 "Expiration effects (normative)": the effects a <c>HasDuration</c> effect lists in <c>ExpirationEffects</c>
    /// are applied to its target when one of its instances expires, never when it is removed; and the offline advance
    /// (§14.5) lists them without applying them.
    /// </summary>
    [TestFixture]
    public class ExpirationEffectsTests
    {
        private readonly List<Object> _spawned = new List<Object>();
        private readonly List<string> _events = new List<string>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _spawned) if (o != null) Object.DestroyImmediate(o);
            _spawned.Clear();
            _events.Clear();
        }

        private UgasController Gc(string name = "gc", float health = 100f, float power = 0f)
        {
            var set = ScriptableObject.CreateInstance<AttributeSetDefinition>();
            _spawned.Add(set);
            set.Populate("S", null, new List<AttributeDefinition>
            {
                new AttributeDefinition { Name = "Health", DefaultBaseValue = health, Category = AttributeCategory.Statistic },
                new AttributeDefinition { Name = "Power", DefaultBaseValue = power, Category = AttributeCategory.Statistic },
                new AttributeDefinition { Name = "Count", DefaultBaseValue = 0f, Category = AttributeCategory.Statistic },
            });
            var go = new GameObject(name);
            _spawned.Add(go);
            var gc = go.AddComponent<UgasController>();
            gc.RegisterAttributeSet(new RuntimeAttributeSet(set));
            gc.Effects.OnEffectEvent += e => _events.Add($"{e.EffectName}:{e.Kind}@{e.DueTime:0.###}");
            return gc;
        }

        private GameplayEffectDefinition Effect(string name, DurationPolicy policy, float duration = 0f,
            ExecutionPolicy exec = ExecutionPolicy.RunInParallel, List<ModifierDefinition> mods = null,
            List<string> granted = null, List<string> required = null, float period = 0f, params string[] expiration)
            => Effect(name, policy, (double)duration, exec, mods, granted, required, period, expiration);

        private GameplayEffectDefinition Effect(string name, DurationPolicy policy, double duration,
            ExecutionPolicy exec, List<ModifierDefinition> mods, List<string> granted, List<string> required, float period,
            params string[] expiration)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate(name, policy, MagnitudeDefinition.Scalable((float)duration),
                new PeriodDefinition { Period = period }, exec, 0, mods ?? new List<ModifierDefinition>(), granted, required, null);
            if (expiration.Length > 0) e.SetExpirationEffects(new List<string>(expiration));
            return e;
        }

        private static List<ModifierDefinition> Add(string attribute, float value) => new List<ModifierDefinition>
        {
            new ModifierDefinition { Attribute = attribute, Operation = ModifierOp.Add, Magnitude = MagnitudeDefinition.Scalable(value) },
        };

        private static void Register(UgasController gc, params GameplayEffectDefinition[] effects)
        {
            foreach (var e in effects) gc.RegisterEffect(e);
        }

        private static void Run(UgasController gc, float seconds)
        {
            gc.Tick(seconds);
            gc.Effects.CloseInstant();
        }

        private List<string> EventsOf(string effect) => _events.FindAll(e => e.StartsWith(effect + ":"));

        // Rule 1: an expiry applies the list; the immunity it starts refuses the next stun (F01).
        [Test]
        public void Expiry_AppliesTheList_ToTheTarget()
        {
            var gc = Gc();
            var stun = Effect("Stun", DurationPolicy.HasDuration, 2f, expiration: "StunImmunity");
            stun.SetApplicationBlockedTags(new List<string> { "State.Immune.Stun" });
            var immunity = Effect("StunImmunity", DurationPolicy.HasDuration, 3f, granted: new List<string> { "State.Immune.Stun" });
            Register(gc, stun, immunity);

            gc.ApplyEffect(stun);
            Run(gc, 2f);
            Assert.That(gc.OwnedTags.HasTag("State.Immune.Stun"), Is.True);
            Assert.That(gc.ApplyEffect(stun), Is.Null, "refused by the immunity");
            Run(gc, 3f);
            Assert.That(gc.OwnedTags.HasTag("State.Immune.Stun"), Is.False);
            Assert.That(EventsOf("StunImmunity"), Is.EqualTo(new[] { "StunImmunity:Applied@2", "StunImmunity:Expired@5" }));
        }

        // Rule 1: no removal applies the list: an explicit one, one at the instant of the expiry, removal on application,
        // the cap's ReplaceOldest, and a waiting instance removed from its queue.
        [Test]
        public void Removal_AppliesNothing()
        {
            var gc = Gc();
            var boom = Effect("Boom", DurationPolicy.Instant, mods: Add("Health", -10f));
            var bomb = Effect("Bomb", DurationPolicy.HasDuration, 3f, granted: new List<string> { "Bomb.Armed" }, expiration: "Boom");
            var defuse = Effect("Defuse", DurationPolicy.Instant);
            defuse.SetRemoveEffectsWithTags(new List<string> { "Bomb.Armed" });
            Register(gc, boom, bomb, defuse);

            var a = gc.ApplyEffect(bomb);
            gc.RemoveEffect(a.Handle);
            gc.ApplyEffect(bomb);
            gc.ApplyEffect(defuse);
            Run(gc, 1f);
            var b = gc.ApplyEffect(bomb);   // expires at 4
            Run(gc, 3f);
            Assert.That(gc.Effects.ActiveEffects, Is.Empty, "expired");
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(90f), "only the instance that expired exploded");
            _ = b;

            var capped = Effect("Capped", DurationPolicy.HasDuration, 1f, expiration: "Boom");
            capped.SetMaxInstances(1);
            capped.SetOverflowPolicy(OverflowPolicy.ReplaceOldest);
            gc.ApplyEffect(capped);
            gc.ApplyEffect(capped);         // replaces the first: a removal
            Run(gc, 1f);                    // the second expires
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(80f));

            var seq = Effect("Seq", DurationPolicy.HasDuration, 1f, ExecutionPolicy.RunInSequence, expiration: "Boom");
            gc.ApplyEffect(seq);
            var waiting = gc.ApplyEffect(seq);
            gc.RemoveEffect(waiting.Handle); // removed while it waits: it never ran
            Run(gc, 2f);
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(70f), "one expiry, one explosion");
        }

        [Test]
        public void Removal_AtTheInstantOfTheExpiry_AppliesNothing()
        {
            var gc = Gc();
            var boom = Effect("Boom", DurationPolicy.Instant, mods: Add("Health", -10f));
            var bomb = Effect("Bomb", DurationPolicy.HasDuration, 1f, expiration: "Boom");
            Register(gc, boom, bomb);
            var a = gc.ApplyEffect(bomb);
            gc.Tick(1f);                    // the expiry due at 1 waits for the instant to close
            gc.RemoveEffect(a.Handle);
            gc.Effects.CloseInstant();
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(100f));
            Assert.That(EventsOf("Bomb"), Is.EqualTo(new[] { "Bomb:Applied@0", "Bomb:Removed@1" }));
        }

        [Test]
        public void DestroyedTarget_AppliesNothing()
        {
            var gc = Gc();
            var boom = Effect("Boom", DurationPolicy.Instant, mods: Add("Health", -10f));
            var bomb = Effect("Bomb", DurationPolicy.HasDuration, 1f, expiration: "Boom");
            Register(gc, boom, bomb);
            gc.ApplyEffect(bomb);
            Object.DestroyImmediate(gc.gameObject);
            Assert.DoesNotThrow(() => gc.Effects.Tick(2f));
            Assert.That(EventsOf("Boom"), Is.Empty);
        }

        // Rule 1: a RunInMerge instance expires once, at its latest end.
        [Test]
        public void Merge_ExpiresOnce()
        {
            var gc = Gc();
            var boom = Effect("Boom", DurationPolicy.Instant, mods: Add("Health", -10f));
            var merged = Effect("Merged", DurationPolicy.HasDuration, 2f, ExecutionPolicy.RunInMerge, expiration: "Boom");
            Register(gc, boom, merged);
            gc.ApplyEffect(merged);
            Run(gc, 1f);
            gc.ApplyEffect(merged);
            Run(gc, 5f);
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(90f));
            Assert.That(EventsOf("Boom"), Is.EqualTo(new[] { "Boom:Applied@3" }));
        }

        // Rule 2: the execution due at the expiry fires, the instance expires, then the list is applied (F04).
        [Test]
        public void ExecutionThenExpiryThenApplication()
        {
            var gc = Gc();
            var burst = Effect("Burst", DurationPolicy.Instant, mods: new List<ModifierDefinition>
            {
                new ModifierDefinition { Attribute = "Health", Operation = ModifierOp.Multiply, Magnitude = MagnitudeDefinition.Scalable(-0.5f) },
            });
            var poison = Effect("Poison", DurationPolicy.HasDuration, 2f, mods: Add("Health", -5f), period: 1f, expiration: "Burst");
            Register(gc, burst, poison);
            gc.ApplyEffect(poison);
            Run(gc, 3f);
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(45f).Within(1e-4f));
            Assert.That(_events, Is.EqualTo(new[]
            {
                "Poison:Applied@0", "Poison:Executed@1", "Poison:Executed@2", "Poison:Expired@2", "Burst:Applied@2",
            }));
        }

        // Rule 2: under RunInSequence the successor starts before the list is applied (F06).
        [Test]
        public void TheSuccessorStartsFirst()
        {
            var gc = Gc();
            var mark = Effect("Mark", DurationPolicy.Instant, mods: Add("Count", 1f), required: new List<string> { "State.Stunned" });
            var stun = Effect("Stun", DurationPolicy.HasDuration, 2f, ExecutionPolicy.RunInSequence,
                granted: new List<string> { "State.Stunned" }, expiration: "Mark");
            Register(gc, mark, stun);
            gc.ApplyEffect(stun);
            Run(gc, 1f);
            gc.ApplyEffect(stun);
            Run(gc, 4f);
            Assert.That(gc.GetBaseValue("Count"), Is.EqualTo(1f));
            Assert.That(EventsOf("Mark"), Is.EqualTo(new[] { "Mark:Applied@2", "Mark:Rejected@4" }));
        }

        // Rule 2 and the closing paragraph: the expired instance is gone first, so a shared tag goes 1 → 0 → 1.
        [Test]
        public void ASharedTag_IsRemovedThenAdded()
        {
            var gc = Gc();
            var after = Effect("After", DurationPolicy.HasDuration, 5f, granted: new List<string> { "State.Slow" });
            var before = Effect("Before", DurationPolicy.HasDuration, 1f, granted: new List<string> { "State.Slow" }, expiration: "After");
            Register(gc, after, before);
            gc.ApplyEffect(before);
            var changes = new List<string>();
            gc.OwnedTags.OnTagChanged += (tag, added) => changes.Add(added ? "added" : "removed");
            Run(gc, 1f);
            Assert.That(changes, Is.EqualTo(new[] { "removed", "added" }));
            Assert.That(gc.OwnedTags.GetTagCount("State.Slow"), Is.EqualTo(1));
        }

        // Rule 3: each is an ordinary application in listed order; one that fails stops no other; one listed twice is
        // applied twice (F05).
        [Test]
        public void ListedOrder_AFailureStopsNoOther_AndTwiceIsTwice()
        {
            var gc = Gc();
            var b = Effect("B", DurationPolicy.Instant, mods: Add("Count", 1f), required: new List<string> { "State.Never" });
            var c = Effect("C", DurationPolicy.HasDuration, 5f, granted: new List<string> { "State.C" });
            var d = Effect("D", DurationPolicy.Instant, mods: Add("Count", 10f), required: new List<string> { "State.C" });
            var a = Effect("A", DurationPolicy.HasDuration, 1f, expiration: new[] { "B", "C", "D", "D" });
            Register(gc, a, b, c, d);
            gc.ApplyEffect(a);
            Run(gc, 1f);
            Assert.That(gc.GetBaseValue("Count"), Is.EqualTo(20f));
            Assert.That(_events.GetRange(2, 4), Is.EqualTo(new[] { "B:Rejected@1", "C:Applied@1", "D:Applied@1", "D:Applied@1" }));
        }

        // Rule 4: the instance's Level and SetByCaller magnitudes (F03).
        [Test]
        public void LevelAndSetByCaller_AreTheInstances()
        {
            var gc = Gc();
            gc.RegisterCurve("Dmg", x => 10f * x);
            var explosion = Effect("Explosion", DurationPolicy.Instant, mods: new List<ModifierDefinition>
            {
                new ModifierDefinition { Attribute = "Health", Operation = ModifierOp.Add, Magnitude = MagnitudeDefinition.ScalableCurved(-1f, "Dmg", null) },
                new ModifierDefinition { Attribute = "Count", Operation = ModifierOp.Add,
                    Magnitude = new MagnitudeDefinition { Type = MagnitudeType.SetByCaller, DataTag = "Data.Extra" } },
            });
            var bomb = Effect("Bomb", DurationPolicy.HasDuration, 3f, expiration: "Explosion");
            Register(gc, explosion, bomb);
            gc.ApplyEffect(bomb, 3, null, new Dictionary<string, float> { ["Data.Extra"] = 7f });
            Run(gc, 3f);
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(70f).Within(1e-4f));
            Assert.That(gc.GetBaseValue("Count"), Is.EqualTo(7f).Within(1e-4f));
        }

        // Rule 4: with the instigator it carries, and with none once that one no longer exists (E124).
        [Test]
        public void Instigator_IsCarried_OrNone()
        {
            var mage = Gc("mage", power: 30f);
            var dummy = Gc("dummy", power: 5f);
            var explosion = Effect("Explosion", DurationPolicy.Instant, mods: new List<ModifierDefinition>
            {
                new ModifierDefinition { Attribute = "Health", Operation = ModifierOp.Add, Magnitude = new MagnitudeDefinition
                    { Type = MagnitudeType.AttributeBased, BackingAttribute = "Power", Source = MagnitudeSource.Source, Coefficient = -1f } },
            });
            var bomb = Effect("Bomb", DurationPolicy.HasDuration, 3f, expiration: "Explosion");
            Register(dummy, explosion, bomb);
            dummy.ApplyEffect(bomb, 1, mage);
            Run(dummy, 1f);
            dummy.ApplyEffect(bomb, 1, mage);
            Run(dummy, 2f);
            Assert.That(dummy.GetBaseValue("Health"), Is.EqualTo(70f).Within(1e-4f), "with mage's Power");
            Object.DestroyImmediate(mage.gameObject);
            Run(dummy, 1f);
            Assert.That(dummy.GetBaseValue("Health"), Is.EqualTo(65f).Within(1e-4f), "with no instigator: the Source read reads the target");
        }

        // Rule 7: an instance an expiry applied that expires at that same instant applies none of its list.
        [Test]
        public void Chain_MakesOneLinkInAnInstant()
        {
            var gc = Gc();
            var c = Effect("C", DurationPolicy.Instant, mods: Add("Count", 1f));
            var b = Effect("B", DurationPolicy.HasDuration, 1e-17, ExecutionPolicy.RunInParallel, null, null, null, 0f, "C");
            var a = Effect("A", DurationPolicy.HasDuration, 1f, expiration: "B");
            Register(gc, a, b, c);
            gc.ApplyEffect(a);
            Run(gc, 1f);
            Run(gc, 1f);
            Assert.That(EventsOf("B"), Is.EqualTo(new[] { "B:Applied@1", "B:Expired@1" }));
            Assert.That(gc.GetBaseValue("Count"), Is.EqualTo(0f), "B expired at the instant of the expiry that applied it");
        }

        // Rule 7: two effects that list each other, with durations above the resolution, alternate.
        [Test]
        public void TwoEffectsThatListEachOther_Alternate()
        {
            var gc = Gc();
            var day = Effect("Day", DurationPolicy.HasDuration, 1f, expiration: "Night");
            var night = Effect("Night", DurationPolicy.HasDuration, 1f, expiration: "Day");
            Register(gc, day, night);
            gc.ApplyEffect(day);
            for (int i = 0; i < 4; i++) Run(gc, 1f);
            Assert.That(EventsOf("Day"), Is.EqualTo(new[] { "Day:Applied@0", "Day:Expired@1", "Day:Applied@2", "Day:Expired@3", "Day:Applied@4" }));
            Assert.That(EventsOf("Night"), Is.EqualTo(new[] { "Night:Applied@1", "Night:Expired@2", "Night:Applied@3", "Night:Expired@4" }));
        }

        // Rule 7: a RunInSequence instance an expiry queued keeps that expiry's time. Started and expired at that same
        // instant it applies none of its list; started at a later instant it applies it. S lasts what SetByCaller says:
        // the running S `running`, the one A's expiry queues at 1 (with A's SetByCaller) below the resolution.
        [TestCase(1f, 1f)]
        [TestCase(2f, 2f)]
        public void QueuedByAnExpiry_KeepsThatExpirysTime(float running, float expectedCount)
        {
            var gc = Gc();
            var x = Effect("X", DurationPolicy.Instant, mods: Add("Count", 1f));
            var s = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(s);
            s.Populate("S", DurationPolicy.HasDuration, new MagnitudeDefinition { Type = MagnitudeType.SetByCaller, DataTag = "Data.Dur" },
                default, ExecutionPolicy.RunInSequence, 0, new List<ModifierDefinition>(), null, null, null);
            s.SetExpirationEffects(new List<string> { "X" });
            var a = Effect("A", DurationPolicy.HasDuration, 1f, expiration: "S");
            Register(gc, a, s, x);
            gc.ApplyEffect(a, 1, null, new Dictionary<string, float> { ["Data.Dur"] = 1e-17f });
            gc.ApplyEffect(s, 1, null, new Dictionary<string, float> { ["Data.Dur"] = running });
            Run(gc, 3f);
            Assert.That(EventsOf("S"), Has.Some.EqualTo("S:Queued@1"));
            Assert.That(gc.GetBaseValue("Count"), Is.EqualTo(expectedCount),
                "the running S applies X; the queued one only when it starts after the instant that queued it");
        }

        // §17.4: a region-applied instance applies its list; the instances they start are not the region's.
        [Test]
        public void RegionApplied_AppliesItsList_AndAnExitDoesNotRemoveWhatItStarted()
        {
            var go = new GameObject("member");
            _spawned.Add(go);
            var gc = go.AddComponent<UgasController>();
            var world = new UgasSpatialWorld();
            world.Register(gc);
            var after = Effect("After", DurationPolicy.Infinite, granted: new List<string> { "State.After" });
            var mud = Effect("Mud", DurationPolicy.HasDuration, 1f, expiration: "After");
            Register(gc, after, mud);
            var region = ScriptableObject.CreateInstance<RegionDefinition>();
            _spawned.Add(region);
            region.Populate("Bog", RegionShape.Sphere, 5f, new List<string>());
            region.SetAppliedEffects(new List<GameplayEffectDefinition> { mud });
            world.AddRegion(region, Vector3.zero);
            world.Tick();
            gc.Tick(1f);
            gc.Effects.CloseInstant();
            Assert.That(gc.OwnedTags.HasTag("State.After"), Is.True);
            go.transform.position = new Vector3(50, 0, 0);
            world.Tick();
            Assert.That(gc.OwnedTags.HasTag("State.After"), Is.True, "not an instance the region applied");
        }

        // Rule 8: an unknown name is reported and applies nothing; the other entries are applied.
        [Test]
        public void UnknownName_IsReported_AndAppliesNothing()
        {
            var gc = Gc();
            var boom = Effect("Boom", DurationPolicy.Instant, mods: Add("Health", -10f));
            var bomb = Effect("Bomb", DurationPolicy.HasDuration, 1f, expiration: new[] { "Missing", "Boom" });
            Register(gc, boom, bomb);
            gc.ApplyEffect(bomb);
            LogAssert.Expect(LogType.Warning, new Regex("'Bomb' lists 'Missing'"));
            Run(gc, 1f);
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(90f));
        }

        // §14.5: the advance lists each expiry of the gap with its known names, in order, and applies none (S77).
        [Test]
        public void Advance_ListsTheExpirations_AndAppliesNone()
        {
            var gc = Gc();
            var immunity = Effect("StunImmunity", DurationPolicy.HasDuration, 3f, granted: new List<string> { "State.Immune.Stun" });
            var stun = Effect("Stun", DurationPolicy.HasDuration, 2f, expiration: new[] { "StunImmunity", "Missing", "StunImmunity" });
            var plain = Effect("Plain", DurationPolicy.HasDuration, 0.5f, expiration: "Missing");
            Register(gc, stun, immunity, plain);
            gc.ApplyEffect(stun);
            gc.ApplyEffect(plain);
            Run(gc, 1f);   // Plain lists only an unknown name: it applies nothing and is not listed
            LogAssert.Expect(LogType.Warning, new Regex("'Plain' lists 'Missing'"));
            gc.ApplyEffect(plain);   // expires 0.5 into the gap
            var saved = gc.CaptureSnapshot();

            var advanced = OfflineAdvance.Advance(saved, 3, null, out var missed, n => n == "StunImmunity" || n == "Stun" || n == "Plain");
            Assert.That(advanced.ActiveEffects, Is.Empty, "StunImmunity was not applied");
            Assert.That(missed.Executions, Is.Empty);
            Assert.That(missed.Expirations, Has.Count.EqualTo(1));
            var e = missed.Expirations[0];
            Assert.That(e.Owner, Is.EqualTo(saved.OwnerActorId));
            Assert.That(e.Record.Effect, Is.EqualTo(stun));
            Assert.That(e.At, Is.EqualTo(1).Within(1e-9));
            Assert.That(e.Effects, Is.EqualTo(new[] { "StunImmunity", "StunImmunity" }));

            OfflineAdvance.Advance(saved, 3, null, out var all);
            Assert.That(all.Expirations, Has.Count.EqualTo(2), "with no data, every name is listed");
            Assert.That(all.Expirations[0].Record.Effect, Is.EqualTo(plain), "in the order the expiries were processed");
            Assert.That(all.Expirations[0].At, Is.EqualTo(0.5).Within(1e-9));

            OfflineAdvance.Advance(saved, 0, null, out var none);
            Assert.That(none.Executions, Is.Empty);
            Assert.That(none.Expirations, Is.Empty);
        }
    }
}
