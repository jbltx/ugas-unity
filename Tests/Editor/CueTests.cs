using System.Collections.Generic;
using System.Linq;
using Jbltx.Ugas.Cues;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Runtime;
using NUnit.Framework;
using UnityEngine;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// Conformance for gameplay cues (SPEC §12): an effect's <c>GameplayCue.*</c> tags surface as
    /// Execute (instant/periodic) / Add (durational apply) / Remove (durational expiry) notifications
    /// on the controller, and the <see cref="UgasCueManager"/> dispatches them to per-tag handlers. The
    /// runtime raises tags only — it never touches presentation assets (§12.5).
    /// </summary>
    [TestFixture]
    public class CueTests
    {
        private readonly List<Object> _spawned = new List<Object>();

        [TearDown]
        public void TearDown()
        {
            foreach (var o in _spawned) if (o != null) Object.DestroyImmediate(o);
            _spawned.Clear();
        }

        private UgasController Actor()
        {
            var go = new GameObject("Actor");
            _spawned.Add(go);
            return go.AddComponent<UgasController>();
        }

        private GameplayEffectDefinition CueEffect(string cueTag, DurationPolicy policy, float duration = 0f)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            var dur = policy == DurationPolicy.HasDuration ? MagnitudeDefinition.Scalable(duration) : default;
            e.Populate("GE_Cue", policy, dur, default, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition>(), null, null, new List<string> { cueTag });
            return e;
        }

        [Test]
        public void InstantEffect_FiresBurstCue()
        {
            var gc = Actor();
            var events = new List<GameplayCueEvent>();
            gc.OnGameplayCue += e => events.Add(e);

            gc.ApplyEffect(CueEffect("GameplayCue.Impact.Fire", DurationPolicy.Instant));

            Assert.That(events, Has.Count.EqualTo(1));
            Assert.That(events[0].CueTag, Is.EqualTo("GameplayCue.Impact.Fire"));
            Assert.That(events[0].Type, Is.EqualTo(CueNotifyType.Execute));
            Assert.That(events[0].Target, Is.SameAs(gc));
        }

        [Test]
        public void DurationalEffect_FiresAddOnApply_RemoveOnExpiry()
        {
            var gc = Actor();
            var events = new List<GameplayCueEvent>();
            gc.OnGameplayCue += e => events.Add(e);

            gc.ApplyEffect(CueEffect("GameplayCue.Status.Burning", DurationPolicy.HasDuration, 1f));
            Assert.That(events.Select(e => e.Type), Does.Contain(CueNotifyType.Add), "looping cue starts on apply");

            gc.Tick(1.1f); // past the 1s duration → the effect ends
            var last = events[events.Count - 1];
            Assert.That(last.Type, Is.EqualTo(CueNotifyType.Remove), "looping cue stops on expiry");
            Assert.That(last.CueTag, Is.EqualTo("GameplayCue.Status.Burning"));
        }

        [Test]
        public void CueManager_DispatchesOnlyRegisteredTags()
        {
            var gc = Actor();
            var manager = new UgasCueManager();
            int fireHits = 0;
            manager.Register("GameplayCue.Impact.Fire", _ => fireHits++);
            manager.Attach(gc);

            gc.ApplyEffect(CueEffect("GameplayCue.Impact.Fire", DurationPolicy.Instant));
            Assert.That(fireHits, Is.EqualTo(1), "registered tag dispatched");

            gc.ApplyEffect(CueEffect("GameplayCue.Impact.Ice", DurationPolicy.Instant));
            Assert.That(fireHits, Is.EqualTo(1), "unregistered tag ignored");
        }
    
        // An Add subscriber that removes the restored effect during its first cue stops the rest of its
        // Add notifications: the effect's Remove cues already fired, so no cue is left running.
        [Test]
        public void StartRestoredCues_SubscriberRemovesTheEffect_StopsLaterAdds()
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate("GE_TwoCues", DurationPolicy.Infinite, default, default, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition>(), null, null, new List<string> { "GameplayCue.A", "GameplayCue.B" });
            var a = Actor();
            a.ApplyEffect(e);
            var snapshot = a.CaptureSnapshot();

            var b = Actor();
            var events = new List<string>();
            b.OnGameplayCue += ev =>
            {
                events.Add(ev.Type + ":" + ev.CueTag);
                if (ev.Type == CueNotifyType.Add) b.RemoveEffect(ev.EffectHandle);
            };
            b.RestoreSnapshot(snapshot);

            Assert.That(events, Is.EqualTo(new[]
                { "Add:GameplayCue.A", "Remove:GameplayCue.A", "Remove:GameplayCue.B" }));
            Assert.That(b.Effects.ActiveEffects, Is.Empty);
        }
            private GameplayEffectDefinition SequenceCueEffect(float duration)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate("GE_SeqCue", DurationPolicy.HasDuration, MagnitudeDefinition.Scalable(duration), default,
                ExecutionPolicy.RunInSequence, 0, new List<ModifierDefinition>(), null, null,
                new List<string> { "GameplayCue.Seq" });
            return e;
        }

        // §12: a RunInSequence successor promoted when its predecessor expires starts its own looping
        // cue under its own handle, and stops it when it ends.
        [Test]
        public void SequenceSuccessor_OnPromotion_FiresAdd_AndRemoveOnItsExpiry()
        {
            var gc = Actor();
            var e = SequenceCueEffect(1f);
            var events = new List<GameplayCueEvent>();
            gc.OnGameplayCue += ev => events.Add(ev);

            gc.ApplyEffect(e);
            gc.ApplyEffect(e); // queued behind the first
            Assert.That(events.Select(ev => ev.Type), Is.EqualTo(new[] { CueNotifyType.Add }));
            int first = events[0].EffectHandle;

            gc.Tick(1.1f); // first expires, second promoted
            Assert.That(events.Select(ev => ev.Type),
                Is.EqualTo(new[] { CueNotifyType.Add, CueNotifyType.Remove, CueNotifyType.Add }));
            Assert.That(events[1].EffectHandle, Is.EqualTo(first));
            int second = events[2].EffectHandle;
            Assert.That(second, Is.Not.EqualTo(first));

            gc.Tick(1.1f); // successor expires
            Assert.That(events, Has.Count.EqualTo(4));
            Assert.That(events[3].Type, Is.EqualTo(CueNotifyType.Remove));
            Assert.That(events[3].EffectHandle, Is.EqualTo(second));
        }

        [Test]
        public void SequenceSuccessor_RemovedByHandle_FiresRemove()
        {
            var gc = Actor();
            var e = SequenceCueEffect(1f);
            var events = new List<GameplayCueEvent>();
            gc.OnGameplayCue += ev => events.Add(ev);
            gc.ApplyEffect(e);
            gc.ApplyEffect(e);
            gc.Tick(1.1f);
            int second = events[events.Count - 1].EffectHandle;

            Assert.That(gc.RemoveEffect(second), Is.True);
            var last = events[events.Count - 1];
            Assert.That(last.Type, Is.EqualTo(CueNotifyType.Remove));
            Assert.That(last.EffectHandle, Is.EqualTo(second));
        }

        // A tag-change callback that removes the promoted successor and applies another effect may reuse
        // the successor's pooled record: the sequence's Add cue must not fire under the replacement's handle.
        [Test]
        public void SequenceSuccessor_RemovedAndRecycledByTagCallback_FiresNoAddForTheReplacement()
        {
            var gc = Actor();
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate("GE_SeqCue", DurationPolicy.HasDuration, MagnitudeDefinition.Scalable(1f), default,
                ExecutionPolicy.RunInSequence, 0, new List<ModifierDefinition>(), new List<string> { "Status.Seq" },
                null, new List<string> { "GameplayCue.Seq" });
            var other = CueEffect("GameplayCue.Other", DurationPolicy.Infinite);
            gc.ApplyEffect(e);
            gc.ApplyEffect(e);

            var events = new List<GameplayCueEvent>();
            gc.OnGameplayCue += ev => events.Add(ev);
            bool done = false;
            int successorHandle = -1;
            gc.OwnedTags.OnTagChanged += (tag, added) =>
            {
                if (!added || done) return;
                done = true;
                var successor = gc.Effects.ActiveEffects.First(a => a.Definition == e);
                successorHandle = successor.Handle;
                gc.RemoveEffect(successor.Handle);
                gc.ApplyEffect(other);
            };

            gc.Tick(1.1f); // first expires, successor promoted, then removed and replaced by the callback

            Assert.That(done, Is.True);
            int replacement = gc.Effects.ActiveEffects.Single().Handle;
            // The tag handler runs after the whole promotion (§9.8 rule 1): the successor's cue started, then stopped.
            Assert.That(events.Where(ev => ev.CueTag == "GameplayCue.Seq" && ev.EffectHandle == successorHandle).Select(ev => (ev.Type, ev.EffectHandle)),
                Is.EqualTo(new[] { (CueNotifyType.Add, successorHandle), (CueNotifyType.Remove, successorHandle) }));
            Assert.That(events.Where(ev => ev.EffectHandle == replacement).Select(ev => ev.CueTag),
                Is.EqualTo(new[] { "GameplayCue.Other" }));
        }

        // Restoring a running sequence with a queued successor starts exactly one looping cue (the head's);
        // the successor's starts only on promotion.
        [Test]
        public void SequenceRestore_StartsEachCueOnce()
        {
            var e = SequenceCueEffect(1f);
            var a = Actor();
            a.ApplyEffect(e);
            a.ApplyEffect(e);
            var snapshot = a.CaptureSnapshot();

            var b = Actor();
            var events = new List<GameplayCueEvent>();
            b.OnGameplayCue += ev => events.Add(ev);
            b.RestoreSnapshot(snapshot);
            Assert.That(events.Select(ev => ev.Type), Is.EqualTo(new[] { CueNotifyType.Add }));

            b.Tick(1.1f);
            Assert.That(events.Select(ev => ev.Type),
                Is.EqualTo(new[] { CueNotifyType.Add, CueNotifyType.Remove, CueNotifyType.Add }));
        }
    }
}
