using System.Collections.Generic;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Kernel;
using Jbltx.Ugas.Runtime;
using NUnit.Framework;
using UnityEngine;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// SPEC §9.4.2: an AttributeBased magnitude on a durational, non-periodic modifier is live by default and
    /// follows its backing attribute, also on another controller; <c>Snapshot: true</c> keeps the value it was
    /// applied with; a destroyed source leaves the last value in place.
    /// </summary>
    [TestFixture]
    public class LiveMagnitudeTests
    {
        private readonly List<Object> _spawned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _spawned) if (o != null) Object.DestroyImmediate(o);
            _spawned.Clear();
        }

        private UgasController Controller(float charisma, float attack)
        {
            var set = ScriptableObject.CreateInstance<AttributeSetDefinition>();
            _spawned.Add(set);
            set.Populate("S", null, new List<AttributeDefinition>
            {
                new AttributeDefinition { Name = "Charisma", DefaultBaseValue = charisma, Category = AttributeCategory.Statistic },
                new AttributeDefinition { Name = "Attack", DefaultBaseValue = attack, Category = AttributeCategory.Statistic },
            });
            var go = new GameObject("gc");
            _spawned.Add(go);
            var gc = go.AddComponent<UgasController>();
            gc.RegisterAttributeSet(new RuntimeAttributeSet(set));
            return gc;
        }

        private GameplayEffectDefinition Effect(string attribute, MagnitudeDefinition magnitude,
            DurationPolicy policy = DurationPolicy.Infinite)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate("GE_" + attribute, policy, default, default, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition>
                {
                    new ModifierDefinition { Attribute = attribute, Operation = ModifierOp.Add, Magnitude = magnitude },
                }, null, null, null);
            return e;
        }

        private static MagnitudeDefinition FromCharisma(MagnitudeSource source, bool snapshot = false) =>
            new MagnitudeDefinition
            {
                Type = MagnitudeType.AttributeBased, BackingAttribute = "Charisma", Source = source,
                Coefficient = 2f, Snapshot = snapshot,
            };

        private GameplayEffectDefinition AddCharisma(float v) =>
            Effect("Charisma", MagnitudeDefinition.Scalable(v), DurationPolicy.Instant);

        [Test]
        public void CrossController_LiveMagnitude_FollowsSourceAttribute()
        {
            var bard = Controller(10f, 0f);
            var ally = Controller(0f, 50f);
            ally.ApplyEffect(Effect("Attack", FromCharisma(MagnitudeSource.Source)), 1, bard, null);
            Assert.That(ally.GetCurrentValue("Attack"), Is.EqualTo(70f).Within(1e-4f));

            bard.ApplyEffect(AddCharisma(5f));
            Assert.That(ally.GetCurrentValue("Attack"), Is.EqualTo(80f).Within(1e-4f), "base change on the source");

            var buff = bard.ApplyEffect(Effect("Charisma", MagnitudeDefinition.Scalable(15f)));
            Assert.That(ally.GetCurrentValue("Attack"), Is.EqualTo(110f).Within(1e-4f), "current-only change on the source");
            bard.RemoveEffect(buff.Handle);
            Assert.That(ally.GetCurrentValue("Attack"), Is.EqualTo(80f).Within(1e-4f));
        }

        [Test]
        public void SameController_LiveMagnitude_FollowsBackingAttribute()
        {
            var gc = Controller(10f, 50f);
            gc.ApplyEffect(Effect("Attack", FromCharisma(MagnitudeSource.Target)));
            Assert.That(gc.GetCurrentValue("Attack"), Is.EqualTo(70f).Within(1e-4f));
            gc.ApplyEffect(AddCharisma(5f));
            Assert.That(gc.GetCurrentValue("Attack"), Is.EqualTo(80f).Within(1e-4f));
        }

        [Test]
        public void Snapshot_KeepsTheValueItWasAppliedWith()
        {
            var bard = Controller(10f, 0f);
            var ally = Controller(0f, 50f);
            ally.ApplyEffect(Effect("Attack", FromCharisma(MagnitudeSource.Source, snapshot: true)), 1, bard, null);
            bard.ApplyEffect(AddCharisma(5f));
            ally.RecalculateAttributes();
            Assert.That(ally.GetCurrentValue("Attack"), Is.EqualTo(70f).Within(1e-4f));

            var self = Controller(10f, 50f);
            self.ApplyEffect(Effect("Attack", FromCharisma(MagnitudeSource.Target, snapshot: true)));
            self.ApplyEffect(AddCharisma(5f));
            Assert.That(self.GetCurrentValue("Attack"), Is.EqualTo(70f).Within(1e-4f));
        }

        [Test]
        public void Removal_Unsubscribes_FromTheSource()
        {
            var bard = Controller(10f, 0f);
            var ally = Controller(0f, 50f);
            var anthem = ally.ApplyEffect(Effect("Attack", FromCharisma(MagnitudeSource.Source)), 1, bard, null);
            int handle = anthem.Handle;
            ally.RemoveEffect(handle);
            Assert.That(ally.GetCurrentValue("Attack"), Is.EqualTo(50f).Within(1e-4f));

            // A different live effect from another source stays the only subscription; the bard's changes
            // must not touch the ally any more.
            int calls = 0;
            var probe = new CountingMMC(() => calls++);
            ally.RegisterMagnitudeCalculation("Probe", probe);
            ally.ApplyEffect(Effect("Attack", new MagnitudeDefinition { Type = MagnitudeType.CustomCalculation, CalculatorClass = "Probe" }));
            calls = 0;
            bard.ApplyEffect(AddCharisma(5f));
            Assert.That(calls, Is.EqualTo(0), "the ally no longer recalculates on the bard's changes");
        }

        [Test]
        public void SourceDestroyed_KeepsTheLastValue()
        {
            var bard = Controller(10f, 0f);
            var ally = Controller(0f, 50f);
            ally.ApplyEffect(Effect("Attack", FromCharisma(MagnitudeSource.Source)), 1, bard, null);
            bard.ApplyEffect(AddCharisma(5f));
            Object.DestroyImmediate(bard.gameObject);

            ally.ApplyEffect(AddCharisma(100f)); // forces a recompute on the ally (its own Charisma)
            Assert.That(ally.GetCurrentValue("Attack"), Is.EqualTo(80f).Within(1e-4f));
        }

        private sealed class CountingMMC : IMagnitudeCalculation
        {
            private readonly System.Action _onCall;
            public CountingMMC(System.Action onCall) { _onCall = onCall; }
            public float Calculate(MagnitudeCalculationContext c) { _onCall(); return 0f; }
        }
    }
}
