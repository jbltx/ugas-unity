using System.Collections.Generic;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Kernel;
using Jbltx.Ugas.Runtime;
using NUnit.Framework;
using UnityEngine;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// SPEC §4.3 Destruction Cleanup: <see cref="UgasController.RequestDestroy"/> removes the queue first so no waiting
    /// instance starts, keeps a live Source read at the value it has once the attempts are cancelled, and leaves a GC
    /// that holds nothing and accepts nothing.
    /// </summary>
    [TestFixture]
    public class DestructionRequestTests
    {
        private readonly List<Object> _spawned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _spawned) if (o != null) Object.DestroyImmediate(o);
            _spawned.Clear();
        }

        private UgasController Controller(string attribute, float value)
        {
            var set = ScriptableObject.CreateInstance<AttributeSetDefinition>();
            _spawned.Add(set);
            set.Populate("S", null, new List<AttributeDefinition>
            {
                new AttributeDefinition { Name = attribute, DefaultBaseValue = value, Category = AttributeCategory.Statistic },
            });
            var go = new GameObject("gc");
            _spawned.Add(go);
            var gc = go.AddComponent<UgasController>();
            gc.RegisterAttributeSet(new RuntimeAttributeSet(set));
            return gc;
        }

        private GameplayEffectDefinition Effect(string name, DurationPolicy policy, string attribute, MagnitudeDefinition magnitude,
            ExecutionPolicy execution = ExecutionPolicy.RunInParallel, float duration = 0f, string tag = null)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate(name, policy, policy == DurationPolicy.HasDuration ? MagnitudeDefinition.Scalable(duration) : default,
                default, execution, 0,
                attribute == null ? null : new List<ModifierDefinition>
                {
                    new ModifierDefinition { Attribute = attribute, Operation = ModifierOp.Add, Magnitude = magnitude },
                }, tag == null ? null : new List<string> { tag }, null, null);
            return e;
        }

        [Test]
        public void RequestDestroy_RemovesTheQueueFirst_AndNoWaitingInstanceStarts()
        {
            var gc = Controller("Health", 100f);
            var bleed = Effect("Bleed", DurationPolicy.HasDuration, "Health", MagnitudeDefinition.Scalable(-5f),
                ExecutionPolicy.RunInSequence, 2f, "State.Bleeding");
            gc.ApplyEffect(bleed);
            gc.ApplyEffect(bleed);
            gc.ApplyEffect(bleed);
            var log = new List<EffectEventKind>();
            gc.Effects.OnEffectEvent += e => log.Add(e.Kind);

            gc.RequestDestroy();

            Assert.That(gc.IsDestroyed, Is.True);
            Assert.That(log, Is.EqualTo(new[] { EffectEventKind.Removed, EffectEventKind.Removed, EffectEventKind.Removed }),
                "three ordinary removals, and no queued instance applied");
            Assert.That(gc.Effects.ActiveEffects.Count + gc.Effects.QueuedEffects.Count, Is.Zero);
            Assert.That(gc.OwnedTags.HasTag("State.Bleeding"), Is.False);
            Assert.That(gc.GetCurrentValue("Health"), Is.EqualTo(100f));
        }

        [Test]
        public void RequestDestroy_KeepsALiveSourceRead_AndRemovingTheSourceEffectsMovesNothing()
        {
            var mage = Controller("Power", 30f);
            var ally = Controller("Health", 50f);
            mage.ApplyEffect(Effect("Boost", DurationPolicy.Infinite, "Power", MagnitudeDefinition.Scalable(10f)));
            ally.ApplyEffect(Effect("Aura", DurationPolicy.Infinite, "Health", new MagnitudeDefinition
            {
                Type = MagnitudeType.AttributeBased, BackingAttribute = "Power", Source = MagnitudeSource.Source, Coefficient = 1f,
            }), 1, mage, null);
            Assert.That(ally.GetCurrentValue("Health"), Is.EqualTo(90f));

            mage.RequestDestroy();

            Assert.That(mage.GetCurrentValue("Power"), Is.EqualTo(30f), "the destroyed GC reads its Base Values");
            Assert.That(ally.GetCurrentValue("Health"), Is.EqualTo(90f), "Aura keeps 40, the value at the cut");
        }

        [Test]
        public void CallsOnADestroyedController_ChangeNothing()
        {
            var goblin = Controller("Health", 100f);
            var hero = Controller("Health", 100f);
            var hit = Effect("Hit", DurationPolicy.Instant, "Health", MagnitudeDefinition.Scalable(-10f));
            var ability = ScriptableObject.CreateInstance<GameplayAbilityDefinition>();
            _spawned.Add(ability);
            ability.Populate("GA_Taunt", default, new List<AbilityTaskDefinition>(), null, null);
            goblin.RequestDestroy();

            var heroEvents = new List<EffectEventKind>();
            hero.Effects.OnEffectEvent += e => heroEvents.Add(e.Kind);
            Assert.That(goblin.ApplyEffect(hit), Is.Null);
            Assert.That(goblin.GetCurrentValue("Health"), Is.EqualTo(100f));
            hero.ApplyEffect(hit, 1, goblin, null);
            Assert.That(hero.GetCurrentValue("Health"), Is.EqualTo(100f), "no application in the name of a destroyed GC");
            Assert.That(heroEvents, Is.EqualTo(new[] { EffectEventKind.Rejected }));
            Assert.That(goblin.GrantAbility(ability).IsValid, Is.False);
            Assert.That(goblin.TryActivateAbilityByName("GA_Taunt"), Is.False);
            Assert.Throws<SnapshotRefusedException>(() => goblin.RestoreSnapshot(hero.CaptureSnapshot()));
            Assert.DoesNotThrow(() => goblin.RequestDestroy(), "a second request does nothing");
        }
    }
}
