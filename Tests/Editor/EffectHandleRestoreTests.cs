using System.Collections.Generic;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Persistence;
using Jbltx.Ugas.Runtime;
using NUnit.Framework;
using UnityEngine;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// Effect handles across a save and a restore (§14.2-§14.4): each record keeps its Handle, a restore makes every
    /// instance under it again, new handles are issued above LastEffectHandle, handles issued after the capture may
    /// be issued again, the restored state owns its saved handles, a restore emits no effect event, and a repeated
    /// handle or a LastEffectHandle below a handle refuses the load (§14.4.1).
    /// </summary>
    [TestFixture]
    public class EffectHandleRestoreTests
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
            var go = new GameObject("EffectHandles");
            _spawned.Add(go);
            return go.AddComponent<UgasController>();
        }

        private GameplayEffectDefinition Effect(string name, DurationPolicy policy, float duration, ExecutionPolicy exec)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate(name, policy, MagnitudeDefinition.Scalable(duration), default, exec, 0,
                new List<ModifierDefinition>(), new List<string> { "Status." + name }, null, null);
            return e;
        }

        [Test]
        public void Restore_KeepsRunningAndQueuedHandles_AndIssuesAboveLastEffectHandle()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var song = Effect("Song", DurationPolicy.HasDuration, 5f, ExecutionPolicy.RunInSequence);
            var src = Gc();
            src.ApplyEffect(burn);                       // 1
            src.RemoveEffect(src.ApplyEffect(burn).Handle); // 2, gone
            int running = src.ApplyEffect(song).Handle;  // 3
            src.ApplyEffect(song);                       // 4, waits
            int queued = src.Effects.QueuedEffects[0].Handle;
            var snapshot = src.CaptureSnapshot();
            Assert.That(snapshot.LastEffectHandle, Is.EqualTo(4));

            var dst = Gc();
            dst.RestoreSnapshot(snapshot);

            var handles = new List<int>();
            foreach (var a in dst.Effects.ActiveEffects) handles.Add(a.Handle);
            Assert.That(handles, Is.EquivalentTo(new[] { 1, running }));
            Assert.That(dst.Effects.QueuedEffects[0].Handle, Is.EqualTo(queued));
            Assert.That(dst.ApplyEffect(burn).Handle, Is.EqualTo(5));
        }

        [Test]
        public void Restore_IntoSameController_MayIssueHandlesIssuedAfterTheCapture_AndEmitsNoEvent()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var gc = Gc();
            int kept = gc.ApplyEffect(burn).Handle;
            var snapshot = gc.CaptureSnapshot();
            int after = gc.ApplyEffect(burn).Handle; // dropped by the restore

            var events = new List<EffectEvent>();
            gc.Effects.OnEffectEvent += e => events.Add(e);
            gc.RestoreSnapshot(snapshot);

            Assert.That(events, Is.Empty, "a restore emits no effect event (§14.4)");
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(1));
            Assert.That(gc.Effects.ActiveEffects[0].Handle, Is.EqualTo(kept));
            Assert.That(gc.ApplyEffect(burn).Handle, Is.EqualTo(after), "back on the save's timeline");
        }

        [Test]
        public void Restore_MovesRetainedGeneratedInstanceOffASavedHandle()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var src = Gc();
            src.ApplyEffect(burn);
            var snapshot = src.CaptureSnapshot();

            var dst = Gc();
            var generated = GameplayEffectDefinition.CreateGenerated("GE_Generated_Test", new List<string> { "State.Test" });
            _spawned.Add(generated);
            var retained = dst.ApplyEffect(generated);
            Assert.That(retained.Handle, Is.EqualTo(1));

            dst.RestoreSnapshot(snapshot);

            ActiveGameplayEffect restored = null, kept = null;
            foreach (var a in dst.Effects.ActiveEffects)
                if (a.Definition == burn) restored = a; else if (a.Definition == generated) kept = a;
            Assert.That(restored, Is.Not.Null);
            Assert.That(restored.Handle, Is.EqualTo(1), "the restored state owns its saved handle");
            Assert.That(kept, Is.Not.Null);
            Assert.That(kept.Handle, Is.EqualTo(2), "moved above the restored sequence");
            Assert.That(dst.ApplyEffect(burn).Handle, Is.EqualTo(3));
        }

        [Test]
        public void Restore_RefusesRepeatedHandleOrLowLastEffectHandle()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var src = Gc();
            src.ApplyEffect(burn);
            src.ApplyEffect(burn);

            var twice = src.CaptureSnapshot();
            var r = twice.ActiveEffects[1];
            r.Handle = twice.ActiveEffects[0].Handle;
            twice.ActiveEffects[1] = r;
            Assert.That(Assert.Throws<SnapshotRefusedException>(() => Gc().RestoreSnapshot(twice)).Reason, Is.EqualTo("malformed"));

            var low = src.CaptureSnapshot();
            low.LastEffectHandle = 1;
            Assert.That(Assert.Throws<SnapshotRefusedException>(() => Gc().RestoreSnapshot(low)).Reason, Is.EqualTo("malformed"));
        }
    }
}
