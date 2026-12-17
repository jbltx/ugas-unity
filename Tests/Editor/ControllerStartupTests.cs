using System.Collections.Generic;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Kernel;
using Jbltx.Ugas.Runtime;
using NUnit.Framework;
using UnityEngine;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// Controller initialisation (SPEC §4.3, §9.7): the configuration's OwnedTags are one grant from a
    /// runtime-generated Infinite effect, then the configuration's startup effects apply in declared
    /// order. Generated effects are never serialized (§14).
    /// </summary>
    [TestFixture]
    public class ControllerStartupTests
    {
        private readonly List<Object> _spawned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _spawned) if (o != null) Object.DestroyImmediate(o);
            _spawned.Clear();
        }

        private T New<T>() where T : ScriptableObject
        {
            var so = ScriptableObject.CreateInstance<T>();
            _spawned.Add(so);
            return so;
        }

        private UgasController NewController()
        {
            var go = new GameObject("UGAS Startup Test");
            _spawned.Add(go);
            return go.AddComponent<UgasController>();
        }

        private AttributeSetDefinition Set()
        {
            var set = New<AttributeSetDefinition>();
            set.Populate("Stats", null, new List<AttributeDefinition>
            {
                new AttributeDefinition { Name = "Power", DefaultBaseValue = 10f, Min = AttributeBound.Off, Max = AttributeBound.Off },
            });
            return set;
        }

        private GameplayEffectDefinition Effect(string name, ModifierOp op, float magnitude, List<string> granted = null)
        {
            var e = New<GameplayEffectDefinition>();
            e.Populate(name, DurationPolicy.Infinite, default, default, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition> { new ModifierDefinition { Attribute = "Power", Operation = op, Magnitude = MagnitudeDefinition.Scalable(magnitude) } },
                granted, null, null);
            return e;
        }

        private GameplayControllerConfig Config(List<string> ownedTags, List<StartupEffectConfig> startup)
        {
            var config = New<GameplayControllerConfig>();
            config.Populate(ownedTags, null, ControllerReplication.Mixed, "Test");
            config.SetAttributeSets(new List<AttributeSetDefinition> { Set() });
            config.SetActiveEffects(startup);
            return config;
        }

        [Test]
        public void OwnedTags_AreOneGrantFromAGeneratedInfiniteEffect()
        {
            var gc = NewController();
            gc.Bootstrap(Config(new List<string> { "Class.Warrior" }, null));

            Assert.That(gc.OwnedTags.GetTagCount("Class.Warrior"), Is.EqualTo(1));
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(1));
            var generated = gc.Effects.ActiveEffects[0].Definition;
            Assert.That(generated.IsGenerated, Is.True);
            Assert.That(generated.DurationPolicy, Is.EqualTo(DurationPolicy.Infinite));
        }

        [Test]
        public void StartupEffects_ApplyInDeclaredOrder_AfterOwnedTags()
        {
            var gc = NewController();
            var add = Effect("GE_Add", ModifierOp.Add, 5f);
            var mul = Effect("GE_Mul", ModifierOp.Multiply, 1f);
            var names = new List<string>();
            gc.Effects.OnEffectEvent += e => { if (e.Kind == EffectEventKind.Applied) names.Add(e.EffectName); };
            gc.RegisterEffect(mul); // resolved by name
            gc.Bootstrap(Config(new List<string> { "Class.Warrior" }, new List<StartupEffectConfig>
            {
                new StartupEffectConfig { Effect = add, Level = 1 },
                new StartupEffectConfig { EffectClass = "GE_Mul", Level = 1 },
            }));

            Assert.That(names, Is.EqualTo(new[] { "GE_Generated_OwnedTags", "GE_Add", "GE_Mul" }));
            Assert.That(gc.GetCurrentValue("Power"), Is.EqualTo(30f).Within(1e-5)); // (10 + 5) x (1 + 1)
        }

        [Test]
        public void Snapshot_NeverCarriesTheGeneratedEffectOrItsTags()
        {
            var gc = NewController();
            var buff = Effect("GE_Buff", ModifierOp.Add, 1f, new List<string> { "State.Buffed" });
            gc.Bootstrap(Config(new List<string> { "Class.Warrior" }, new List<StartupEffectConfig>
                { new StartupEffectConfig { Effect = buff, Level = 1 } }));
            gc.GrantTag("Quest.Done"); // a loose tag is still captured

            var snapshot = gc.CaptureSnapshot();
            Assert.That(snapshot.ActiveEffects.Count, Is.EqualTo(1));
            Assert.That(snapshot.ActiveEffects[0].Effect, Is.SameAs(buff));
            Assert.That(snapshot.OwnedTags, Is.EquivalentTo(new[] { "Quest.Done" }));

            // Restoring onto a freshly initialised controller does not double-count the owned tag.
            var restored = NewController();
            restored.Bootstrap(Config(new List<string> { "Class.Warrior" }, null));
            restored.RestoreSnapshot(snapshot);
            Assert.That(restored.OwnedTags.GetTagCount("Class.Warrior"), Is.EqualTo(1));
            Assert.That(restored.OwnedTags.GetTagCount("State.Buffed"), Is.EqualTo(1));
            Assert.That(restored.OwnedTags.GetTagCount("Quest.Done"), Is.EqualTo(1));
        }
    }
}
