using System.Collections.Generic;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Kernel;
using Jbltx.Ugas.Runtime;
using NUnit.Framework;
using UnityEngine;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// §9.2/§9.3: a periodic effect's modifiers act only through its executions, which write the Base
    /// Value. They are not held as Current-Value modifiers, so they never count twice and nothing returns
    /// at expiry. A non-periodic durational modifier is the opposite: live, and reverted at expiry.
    /// </summary>
    [TestFixture]
    public class PeriodicModifierTests
    {
        private readonly List<Object> _spawned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _spawned) if (o != null) Object.DestroyImmediate(o);
            _spawned.Clear();
        }

        private UgasController Owner(float health)
        {
            var set = ScriptableObject.CreateInstance<AttributeSetDefinition>();
            _spawned.Add(set);
            set.Populate("Test", null, new List<AttributeDefinition>
            {
                new AttributeDefinition { Name = "Health", DefaultBaseValue = health, Category = AttributeCategory.Resource },
            });
            var go = new GameObject("Owner");
            _spawned.Add(go);
            var gc = go.AddComponent<UgasController>();
            gc.RegisterAttributeSet(new RuntimeAttributeSet(set));
            return gc;
        }

        private GameplayEffectDefinition Effect(string name, double period, float duration, params ModifierDefinition[] mods)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate(name, DurationPolicy.HasDuration, MagnitudeDefinition.Scalable(duration),
                new PeriodDefinition { Period = period }, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition>(mods), null, null, null);
            return e;
        }

        private static ModifierDefinition Mod(ModifierOp op, float magnitude) =>
            new ModifierDefinition { Attribute = "Health", Operation = op, Magnitude = MagnitudeDefinition.Scalable(magnitude) };

        [Test]
        public void PeriodicAdd_IsNotALiveModifier_AndDoesNotRevert()
        {
            var gc = Owner(100f);
            gc.ApplyEffect(Effect("Burn", 1.0, 5f, Mod(ModifierOp.Add, -10f)));

            gc.Tick(0.5f); gc.Effects.CloseInstant();
            Assert.That(gc.GetCurrentValue("Health"), Is.EqualTo(100f).Within(1e-4f), "nothing held before the first execution");

            gc.Tick(0.5f); gc.Effects.CloseInstant();
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(90f).Within(1e-4f));
            Assert.That(gc.GetCurrentValue("Health"), Is.EqualTo(90f).Within(1e-4f), "the execution counts once, not twice");

            gc.Tick(5f); gc.Effects.CloseInstant();
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(50f).Within(1e-4f));
            Assert.That(gc.GetCurrentValue("Health"), Is.EqualTo(50f).Within(1e-4f), "nothing returns at expiry");
        }

        [Test]
        public void PeriodicMultiply_IsNeitherWrittenNorLive()
        {
            var gc = Owner(100f);
            gc.ApplyEffect(Effect("Fever", 1.0, 2f, Mod(ModifierOp.Add, -5f), Mod(ModifierOp.Multiply, 0.5f)));

            gc.Tick(1f); gc.Effects.CloseInstant();
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(95f).Within(1e-4f));
            gc.Tick(2f); gc.Effects.CloseInstant();
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(90f).Within(1e-4f));
            Assert.That(gc.GetCurrentValue("Health"), Is.EqualTo(90f).Within(1e-4f));
        }

        [Test]
        public void NonPeriodicAdd_IsLive_AndReverts()
        {
            var gc = Owner(100f);
            gc.ApplyEffect(Effect("Weaken", 0.0, 5f, Mod(ModifierOp.Add, -10f)));
            Assert.That(gc.GetCurrentValue("Health"), Is.EqualTo(90f).Within(1e-4f));
            Assert.That(gc.GetBaseValue("Health"), Is.EqualTo(100f).Within(1e-4f));

            gc.Tick(5f); gc.Effects.CloseInstant();
            Assert.That(gc.GetCurrentValue("Health"), Is.EqualTo(100f).Within(1e-4f));
        }
    }
}
