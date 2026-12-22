using System.Collections.Generic;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Kernel;
using Jbltx.Ugas.Persistence;
using Jbltx.Ugas.Runtime;
using NUnit.Framework;
using UnityEngine;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// §14.4.1: the load checks that need the GC restored into (its identity, its sets and attributes, a Base Value
    /// for each, the magnitudes it can evaluate) and the PeriodicState rules of §14.3.3. A refused load changes nothing.
    /// </summary>
    [TestFixture]
    public class SnapshotLoadRefusalTests
    {
        private readonly List<Object> _spawned = new List<Object>();
        private UgasController _gc;
        private GameplayEffectDefinition _shield;

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _spawned) if (o != null) Object.DestroyImmediate(o);
            _spawned.Clear();
        }

        [SetUp]
        public void SetUp()
        {
            var set = ScriptableObject.CreateInstance<AttributeSetDefinition>();
            _spawned.Add(set);
            set.Populate("attributes", null, new List<AttributeDefinition>
                { new AttributeDefinition { Name = "Armor", DefaultBaseValue = 10f, Category = AttributeCategory.Statistic } });
            var go = new GameObject("controller");
            _spawned.Add(go);
            _gc = go.AddComponent<UgasController>();
            _gc.RegisterAttributeSet(new RuntimeAttributeSet(set));
            _shield = Effect("Shield", default, MagnitudeDefinition.Scalable(50f));
            _gc.ApplyEffect(_shield, 1);
        }

        private GameplayEffectDefinition Effect(string name, PeriodDefinition period, MagnitudeDefinition magnitude)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate(name, DurationPolicy.HasDuration, MagnitudeDefinition.Scalable(4f), period, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition> { new ModifierDefinition { Attribute = "Armor", Operation = ModifierOp.Add, Magnitude = magnitude } },
                null, null, null);
            return e;
        }

        private GCSnapshot Valid(GameplayEffectDefinition effect = null, bool? periodicState = null)
        {
            var s = new GCSnapshot { OwnerActorId = "controller", AttributeSets = new List<string> { "attributes" } };
            s.Attributes.Add(new AttributeState { Set = "attributes", Name = "Armor", BaseValue = 10f });
            s.ActiveEffects.Add(new ActiveEffectRecord
            {
                Handle = 1, Effect = effect ?? _shield, Level = 1, HasDuration = true, RemainingDuration = 3, InstanceCount = 1,
                HasPeriodicState = periodicState,
            });
            return s;
        }

        private void AssertRefused(GCSnapshot snapshot, string reason)
        {
            var e = Assert.Throws<SnapshotRefusedException>(() => _gc.RestoreSnapshot(snapshot));
            Assert.That(e.Reason, Is.EqualTo(reason));
            Assert.That(_gc.GetCurrentValue("Armor"), Is.EqualTo(60f), "a refused load changes nothing");
            Assert.That(_gc.GetBaseValue("Armor"), Is.EqualTo(10f));
        }

        [Test]
        public void ValidSnapshot_Loads() => Assert.DoesNotThrow(() => _gc.RestoreSnapshot(Valid()));

        [Test]
        public void CurrentValueTheRestoreDoesNotGive_IsValueMismatch_AndRaisesNothing()
        {
            var s = Valid();
            s.Attributes[0] = new AttributeState { Set = "attributes", Name = "Armor", BaseValue = 12f, CurrentValue = 99f };
            int events = 0, cues = 0;
            _gc.Effects.OnEffectEvent += _ => events++;
            _gc.OnGameplayCue += _ => cues++;
            AssertRefused(s, "value-mismatch");
            Assert.That(events, Is.Zero, "a refused load raises no effect event");
            Assert.That(cues, Is.Zero, "a refused load raises no cue");
        }

        [Test]
        public void CurrentValueTheRestoreGives_Loads()
        {
            var s = Valid();
            s.Attributes[0] = new AttributeState { Set = "attributes", Name = "Armor", BaseValue = 12f, CurrentValue = 62f };
            Assert.DoesNotThrow(() => _gc.RestoreSnapshot(s));
            Assert.That(_gc.GetCurrentValue("Armor"), Is.EqualTo(62f));
        }

        [Test]
        public void AnotherControllersSnapshot_IsUnknownReference()
        {
            var s = Valid();
            s.OwnerActorId = "hero";
            AssertRefused(s, "unknown-reference");
        }

        [Test]
        public void AnotherControllersSnapshot_IsStillAdvanced()
        {
            var s = Valid();
            s.OwnerActorId = "hero";
            Assert.DoesNotThrow(() => OfflineAdvance.Advance(s, 1, null, out _, _ => true));
        }

        [Test]
        public void UnknownAttribute_IsUnknownReference()
        {
            var s = Valid();
            s.Attributes.Add(new AttributeState { Set = "attributes", Name = "Mana", BaseValue = 5f });
            AssertRefused(s, "unknown-reference");
        }

        [Test]
        public void UnknownEmptyAttributeSet_IsUnknownReference()
        {
            var s = Valid();
            s.AttributeSets.Add("Default");
            AssertRefused(s, "unknown-reference");
        }

        [Test]
        public void MissingBaseValue_IsContentMismatch()
        {
            var s = Valid();
            s.Attributes.Clear();
            AssertRefused(s, "content-mismatch");
        }

        [Test]
        public void PeriodicStateWithoutPeriod_IsContentMismatch() => AssertRefused(Valid(periodicState: true), "content-mismatch");

        [Test]
        public void PeriodicRecordWithoutPeriodicState_IsContentMismatch()
        {
            var poison = Effect("Poison", new PeriodDefinition { Period = 1f }, MagnitudeDefinition.Scalable(-5f));
            AssertRefused(Valid(poison, periodicState: false), "content-mismatch");
        }

        [Test]
        public void MagnitudeThatCannotBeEvaluated_IsContentMismatch()
        {
            var surge = Effect("Surge", default, MagnitudeDefinition.ScalableCurved(1f, "Missing", null));
            AssertRefused(Valid(surge), "content-mismatch");
        }
    }
}
