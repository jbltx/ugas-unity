using System.Collections.Generic;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Persistence;
using Jbltx.Ugas.Runtime;
using Jbltx.Ugas.Spatial;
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

        [Test]
        public void RestoreActiveAndQueued_ExplicitHandle_AdvancesTheSequence_AndRefusesAHeldHandle()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var song = Effect("Song", DurationPolicy.HasDuration, 5f, ExecutionPolicy.RunInSequence);
            var gc = Gc();
            int held = gc.ApplyEffect(burn).Handle; // 1

            Assert.Throws<System.ArgumentException>(() => gc.Effects.RestoreActive(burn, 1, false, 0, 0, 0, 1, handle: held));
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(1), "a refused restore changes nothing");

            gc.Effects.RestoreActive(burn, 1, false, 0, 0, 0, 1, handle: 7);
            Assert.That(gc.ApplyEffect(burn).Handle, Is.EqualTo(8), "issued above an explicit restored handle (§9.9)");

            gc.ApplyEffect(song); // 9, running
            Assert.Throws<System.ArgumentException>(() => gc.Effects.RestoreQueued(song, 1, 5, handle: 7));
            gc.Effects.RestoreQueued(song, 1, 5, handle: 20);
            Assert.That(gc.ApplyEffect(burn).Handle, Is.EqualTo(21));
        }

        [Test]
        public void Restore_RefusesHandleSequencesWithNoRoomLeft()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var src = Gc();
            src.ApplyEffect(burn);
            var dst = Gc();
            int before = dst.ApplyEffect(burn).Handle;

            var effects = src.CaptureSnapshot();
            effects.LastEffectHandle = int.MaxValue;
            Assert.That(Assert.Throws<SnapshotRefusedException>(() => dst.RestoreSnapshot(effects)).Reason, Is.EqualTo("malformed"));
            Assert.That(dst.Effects.ActiveEffects.Count, Is.EqualTo(1), "a refused load changes nothing");
            Assert.That(dst.Effects.ActiveEffects[0].Handle, Is.EqualTo(before));

            var grants = src.CaptureSnapshot();
            grants.LastGrantHandle = ulong.MaxValue;
            Assert.That(Assert.Throws<SnapshotRefusedException>(() => dst.RestoreSnapshot(grants)).Reason, Is.EqualTo("malformed"));
            Assert.That(dst.ApplyEffect(burn).Handle, Is.EqualTo(before + 1), "the sequence is untouched");
        }

        // §14.4 step 2: queued records without a Handle (older snapshots) take the handles PlanEffectHandles reserved.
        [Test]
        public void Restore_LegacyQueuedRecords_TakeTheirPlannedHandles()
        {
            var song = Effect("Song", DurationPolicy.HasDuration, 5f, ExecutionPolicy.RunInSequence);
            var src = Gc();
            for (int i = 0; i < 4; i++) src.ApplyEffect(song); // 1 running, 2-4 wait
            var snapshot = src.CaptureSnapshot();
            for (int i = 0; i < snapshot.ActiveEffects.Count; i++)
            {
                var r = snapshot.ActiveEffects[i];
                r.Handle = 0;
                snapshot.ActiveEffects[i] = r;
            }
            snapshot.LastEffectHandle = 0;

            var dst = Gc();
            dst.RestoreSnapshot(snapshot);
            Assert.That(dst.Effects.ActiveEffects[0].Handle, Is.EqualTo(1));
            var queued = new List<int>();
            foreach (var q in dst.Effects.QueuedEffects) queued.Add(q.Handle);
            Assert.That(queued, Is.EqualTo(new[] { 2, 3, 4 }));
            Assert.That(dst.ApplyEffect(song).Handle, Is.EqualTo(5));
        }

        // §12 / §14.4: an Add cue callback that restores another snapshot replaces the instance under the same
        // handle; the outer restore stops starting the replaced instance's cues.
        [Test]
        public void RestoreFromACueCallback_ReplacingTheInstanceUnderItsHandle_LeaksNoCue()
        {
            var two = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(two);
            two.Populate("Two", DurationPolicy.Infinite, default, default, ExecutionPolicy.RunInParallel, 0, null,
                new List<string>(), null, new List<string> { "GameplayCue.X", "GameplayCue.Y" });
            var one = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(one);
            one.Populate("One", DurationPolicy.Infinite, default, default, ExecutionPolicy.RunInParallel, 0, null,
                new List<string>(), null, new List<string> { "GameplayCue.Z" });
            var a = Gc();
            a.ApplyEffect(two);
            var first = a.CaptureSnapshot();
            var b = Gc();
            b.ApplyEffect(one);
            var second = b.CaptureSnapshot();

            var gc = Gc();
            var live = new HashSet<string>();
            bool swapped = false;
            gc.Effects.OnCue += (tag, type, handle) =>
            {
                string key = tag + "@" + handle;
                if (type == Jbltx.Ugas.Cues.CueNotifyType.Add) live.Add(key);
                else if (type == Jbltx.Ugas.Cues.CueNotifyType.Remove) live.Remove(key);
                if (!swapped && tag == "GameplayCue.X" && type == Jbltx.Ugas.Cues.CueNotifyType.Add)
                {
                    swapped = true;
                    gc.RestoreSnapshot(second); // One takes handle 1
                }
            };
            gc.RestoreSnapshot(first);
            Assert.That(swapped, Is.True);
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(1));
            Assert.That(gc.Effects.ActiveEffects[0].Definition, Is.EqualTo(one));
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.Z@1" }), "no cue of the replaced instance is left");
        }
            private GameplayEffectDefinition CueEffect(string name, ExecutionPolicy exec, double period = 0)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate(name, DurationPolicy.Infinite, default, new PeriodDefinition { Period = period }, exec, 0, null,
                new List<string>(), null, new List<string> { "GameplayCue." + name });
            return e;
        }

        private static HashSet<string> TrackLoops(GameplayEffectsSystem effects)
        {
            var live = new HashSet<string>();
            effects.OnCue += (tag, type, handle) =>
            {
                string key = tag + "@" + handle;
                if (type == Jbltx.Ugas.Cues.CueNotifyType.Add) live.Add(key);
                else if (type == Jbltx.Ugas.Cues.CueNotifyType.Remove) live.Remove(key);
            };
            return live;
        }

        // Review PR 105 (round 3), finding 1: a restore run from OnEffectExecuted during a Tick starts the restored
        // instance's cue after the held teardown Remove of the replaced one, so the restored loop stays live.
        [Test]
        public void RestoreFromOnEffectExecuted_DuringTick_KeepsTheRestoredLoopLive()
        {
            var pulse = CueEffect("Pulse", ExecutionPolicy.RunInParallel, 1.0);
            var gc = Gc();
            gc.ApplyEffect(pulse);
            var snapshot = gc.CaptureSnapshot();
            var live = TrackLoops(gc.Effects);
            live.Add("GameplayCue.Pulse@1");
            bool done = false;
            gc.Effects.OnEffectExecuted += (e, l) => { if (!done) { done = true; gc.RestoreSnapshot(snapshot); } };
            gc.Tick(1.5f);
            Assert.That(done, Is.True);
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(1));
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.Pulse@1" }));
        }

        // Review PR 105 (round 3), finding 2: the public restore primitives move a merged instance's loop to its
        // restored handle when the restore completes (StartRestoredCues).
        [Test]
        public void PublicRestoreActive_MergingIntoAnInstance_MovesItsLoopOnStartRestoredCues()
        {
            var anthem = CueEffect("Anthem", ExecutionPolicy.RunInMerge);
            var gc = Gc();
            var live = TrackLoops(gc.Effects);
            Assert.That(gc.ApplyEffect(anthem).Handle, Is.EqualTo(1));
            gc.Effects.RestoreActive(anthem, 1, false, 0, double.PositiveInfinity, 0, 1, handle: 7);
            gc.Effects.StartRestoredCues();
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(1));
            Assert.That(gc.Effects.ActiveEffects[0].Handle, Is.EqualTo(7));
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.Anthem@7" }));
        }

        private GameplayEffectDefinition TimedCueEffect(string name, DurationPolicy policy, float duration, double period, bool onApplication = false, ExecutionPolicy exec = ExecutionPolicy.RunInParallel)
        {
            var e = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(e);
            e.Populate(name, policy, MagnitudeDefinition.Scalable(duration),
                new PeriodDefinition { Period = period, ExecuteOnApplication = onApplication }, exec, 0, null,
                new List<string>(), null, new List<string> { "GameplayCue." + name });
            return e;
        }

        private RegionDefinition RegionOf(GameplayEffectDefinition fx)
        {
            var so = ScriptableObject.CreateInstance<RegionDefinition>();
            _spawned.Add(so);
            so.Populate("Zone", RegionShape.Sphere, 5f, new List<string>());
            so.SetAppliedEffects(new List<GameplayEffectDefinition> { fx });
            return so;
        }

        // Review PR 105 (round 4), finding 1: a restore from OnEffectExecuted moves a retained region instance whose
        // execution the world already collected at this instant; it still runs before its expiry at the same instant.
        [Test]
        public void RestoreFromOnEffectExecuted_MovedRegionInstance_KeepsItsCollectedExecution()
        {
            var tick = CueEffect("Tick", ExecutionPolicy.RunInParallel, 1.0);
            var src = Gc();
            src.ApplyEffect(tick);
            src.ApplyEffect(tick);
            var snapshot = src.CaptureSnapshot(); // saves handles 1 and 2

            var gc = Gc();
            gc.ApplyEffect(tick); // handle 1, executes first at t=1
            var zap = TimedCueEffect("Zap", DurationPolicy.HasDuration, 1f, 1.0);
            var world = new UgasSpatialWorld();
            world.Register(gc);
            world.AddRegion(RegionOf(zap), Vector3.zero);
            world.Tick();
            Assert.That(gc.Effects.ActiveEffects[1].Definition, Is.EqualTo(zap));
            Assert.That(gc.Effects.ActiveEffects[1].Handle, Is.EqualTo(2));

            int zapRuns = 0;
            bool done = false;
            gc.Effects.OnEffectExecuted += (e, l) =>
            {
                if (e == zap) zapRuns++;
                else if (!done) { done = true; gc.RestoreSnapshot(snapshot); }
            };
            gc.Tick(1.5f);
            Assert.That(done, Is.True);
            Assert.That(zapRuns, Is.EqualTo(1), "its final execution runs before it expires");
        }

        // Review PR 105 (round 4), finding 2: a restore from OnEffectExecuted during a long Tick holds the restored
        // loop's Add until the Tick commits; an instance that expired by then gets no Add after its Remove.
        [Test]
        public void RestoreFromOnEffectExecuted_RestoredInstanceExpiringInTheSameTick_LeavesNoLoop()
        {
            var pulse = TimedCueEffect("Pulse", DurationPolicy.HasDuration, 2f, 1.0);
            var gc = Gc();
            gc.ApplyEffect(pulse);
            var snapshot = gc.CaptureSnapshot();
            var live = TrackLoops(gc.Effects);
            live.Add("GameplayCue.Pulse@1");
            bool done = false;
            gc.Effects.OnEffectExecuted += (e, l) => { if (!done) { done = true; gc.RestoreSnapshot(snapshot); } };
            gc.Tick(4f);
            Assert.That(done, Is.True);
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(0));
            Assert.That(live, Is.Empty, "no orphaned loop");
        }

        // Review PR 105 (round 4), finding 3: a restore from the execution on application of a region instance moves
        // it before its loops start; they start once, under the new handle.
        [Test]
        public void RestoreFromExecutionOnApplication_MovedRegionInstance_StartsItsLoopOnce()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var src = Gc();
            src.ApplyEffect(burn);
            var snapshot = src.CaptureSnapshot(); // saves handle 1

            var gc = Gc();
            var aura = TimedCueEffect("Aura", DurationPolicy.Infinite, 0f, 1.0, onApplication: true);
            var cues = new List<string>();
            gc.Effects.OnCue += (tag, type, handle) => { if (tag == "GameplayCue.Aura" && type != Jbltx.Ugas.Cues.CueNotifyType.Execute) cues.Add(type + "@" + handle); };
            bool done = false;
            gc.Effects.OnEffectExecuted += (e, l) => { if (e == aura && !done) { done = true; gc.RestoreSnapshot(snapshot); } };
            var world = new UgasSpatialWorld();
            world.Register(gc);
            world.AddRegion(RegionOf(aura), Vector3.zero);
            world.Tick();
            Assert.That(done, Is.True);
            Assert.That(cues, Is.EqualTo(new[] { "Add@2" }));
        }

        // Review PR 105 (round 3), finding 3: a retained instance's high handle counts toward the room a restore needs.
        [Test]
        public void Restore_RefusesWhenARetainedHandleLeavesNoRoom()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var src = Gc();
            src.ApplyEffect(burn);
            src.ApplyEffect(burn);
            var snapshot = src.CaptureSnapshot();

            var dst = Gc();
            var generated = GameplayEffectDefinition.CreateGenerated("GE_Generated_Room", new List<string> { "State.Room" });
            _spawned.Add(generated);
            dst.ApplyEffect(generated); // 1
            dst.ApplyEffect(generated); // 2
            dst.Effects.RestoreActive(generated, 1, false, 0, double.PositiveInfinity, 0, 1, handle: int.MaxValue - 1);

            Assert.That(Assert.Throws<SnapshotRefusedException>(() => dst.RestoreSnapshot(snapshot)).Reason, Is.EqualTo("malformed"));
            foreach (var a in dst.Effects.ActiveEffects) Assert.That(a.Handle, Is.GreaterThan(0));
        }

        // Review PR 105 (round 5), finding 1: an application made after a restore from OnEffectExecuted may reuse
        // the handle of a discarded instance whose Remove is still held; its Add comes after that Remove.
        [Test]
        public void ApplyAfterRestoreFromOnEffectExecuted_OnAReusedHandle_KeepsTheNewLoopLive()
        {
            var pulse = CueEffect("Pulse", ExecutionPolicy.RunInParallel, 1.0);
            var glow = CueEffect("Glow", ExecutionPolicy.RunInParallel);
            var gc = Gc();
            gc.ApplyEffect(pulse); // 1
            var snapshot = gc.CaptureSnapshot(); // LastEffectHandle 1
            var live = TrackLoops(gc.Effects);
            live.Add("GameplayCue.Pulse@1");
            Assert.That(gc.ApplyEffect(glow).Handle, Is.EqualTo(2));
            int reused = 0;
            bool done = false;
            gc.Effects.OnEffectExecuted += (e, l) =>
            {
                if (done) return;
                done = true;
                gc.RestoreSnapshot(snapshot); // discards Glow@2
                reused = gc.ApplyEffect(glow).Handle;
            };
            gc.Tick(1.5f);
            Assert.That(reused, Is.EqualTo(2));
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.Pulse@1", "GameplayCue.Glow@2" }));
        }

        // Review PR 105 (round 5), finding 2: a region-applied sequence successor moved by a restore from its
        // execution on application starts its loop under its new handle, not the one it was promoted under.
        [Test]
        public void RestoreFromPromotedSuccessorExecution_StartsItsLoopUnderItsNewHandle()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var src = Gc();
            src.ApplyEffect(burn);
            src.ApplyEffect(burn);
            var snapshot = src.CaptureSnapshot(); // saves handles 1 and 2

            var gc = Gc();
            var song = TimedCueEffect("Song", DurationPolicy.HasDuration, 1f, 5.0, onApplication: true, exec: ExecutionPolicy.RunInSequence);
            Assert.That(gc.ApplyEffect(song).Handle, Is.EqualTo(1));
            var world = new UgasSpatialWorld();
            world.Register(gc);
            world.AddRegion(RegionOf(song), Vector3.zero);
            world.Tick();
            Assert.That(gc.Effects.QueuedEffects.Count, Is.EqualTo(1));
            Assert.That(gc.Effects.QueuedEffects[0].Handle, Is.EqualTo(2));

            var live = TrackLoops(gc.Effects);
            live.Add("GameplayCue.Song@1");
            bool done = false;
            gc.Effects.OnEffectExecuted += (e, l) => { if (e == song && !done) { done = true; gc.RestoreSnapshot(snapshot); } };
            gc.Tick(1.5f);
            Assert.That(done, Is.True);
            int moved = -1;
            foreach (var a in gc.Effects.ActiveEffects) if (a.Definition == song) moved = a.Handle;
            Assert.That(moved, Is.EqualTo(3));
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.Song@3" }));
        }

        // Review PR 105 (round 5), finding 3: an instance moved by the public restore primitives and removed before
        // StartRestoredCues still has its loop under the old handle ended.
        [Test]
        public void PublicRestoreActive_MovedInstanceRemovedBeforeStartRestoredCues_LeavesNoLoop()
        {
            var anthem = CueEffect("Anthem", ExecutionPolicy.RunInMerge);
            var gc = Gc();
            var live = TrackLoops(gc.Effects);
            Assert.That(gc.ApplyEffect(anthem).Handle, Is.EqualTo(1));
            gc.Effects.RestoreActive(anthem, 1, false, 0, double.PositiveInfinity, 0, 1, handle: 7);
            Assert.That(gc.RemoveEffect(7), Is.True);
            gc.Effects.StartRestoredCues();
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(0));
            Assert.That(live, Is.Empty);
        }
    

        // Review PR 105 (round 6), finding 1: a region instance moved by a restore from its first loop's Add starts
        // its other loops once, under the new handle (the move starts them; the activation stops).
        [Test]
        public void RestoreFromFirstLoopAdd_MovedRegionInstance_StartsEachLoopOnce()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var src = Gc();
            src.ApplyEffect(burn);
            var snapshot = src.CaptureSnapshot(); // saves handle 1

            var aura = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(aura);
            aura.Populate("Aura", DurationPolicy.Infinite, default, default, ExecutionPolicy.RunInParallel, 0, null,
                new List<string>(), null, new List<string> { "GameplayCue.X", "GameplayCue.Y" });
            var gc = Gc();
            var adds = new List<string>();
            bool done = false;
            gc.Effects.OnCue += (tag, type, handle) =>
            {
                if (type != Jbltx.Ugas.Cues.CueNotifyType.Add) return;
                adds.Add(tag + "@" + handle);
                if (tag == "GameplayCue.X" && !done) { done = true; gc.RestoreSnapshot(snapshot); }
            };
            var live = TrackLoops(gc.Effects);
            var world = new UgasSpatialWorld();
            world.Register(gc);
            world.AddRegion(RegionOf(aura), Vector3.zero);
            world.Tick();
            Assert.That(done, Is.True);
            Assert.That(adds, Is.EquivalentTo(new[] { "GameplayCue.X@1", "GameplayCue.X@2", "GameplayCue.Y@2" }));
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.X@2", "GameplayCue.Y@2" }));
        }

        // Review PR 105 (round 6), finding 2: a staged move whose instance ended does not hide the move of a new
        // instance on its reused record.
        [Test]
        public void PublicRestoreActive_ReusedRecordMovedAgain_MovesItsLoop()
        {
            var anthem = CueEffect("Anthem", ExecutionPolicy.RunInMerge);
            var gc = Gc();
            var live = TrackLoops(gc.Effects);
            Assert.That(gc.ApplyEffect(anthem).Handle, Is.EqualTo(1));
            gc.Effects.RestoreActive(anthem, 1, false, 0, double.PositiveInfinity, 0, 1, handle: 7);
            Assert.That(gc.RemoveEffect(7), Is.True);
            Assert.That(gc.ApplyEffect(anthem).Handle, Is.EqualTo(8));
            gc.Effects.RestoreActive(anthem, 1, false, 0, double.PositiveInfinity, 0, 1, handle: 9);
            gc.Effects.StartRestoredCues();
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(1));
            Assert.That(gc.Effects.ActiveEffects[0].Handle, Is.EqualTo(9));
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.Anthem@9" }));
            Assert.That(gc.RemoveEffect(9), Is.True);
            Assert.That(live, Is.Empty);
        }

        private sealed class CallbackMMC : IMagnitudeCalculation
        {
            public System.Action OnCalculate;
            public float Calculate(MagnitudeCalculationContext c) { OnCalculate?.Invoke(); return 1f; }
        }

        private UgasController GcWithHealth()
        {
            var set = ScriptableObject.CreateInstance<AttributeSetDefinition>();
            _spawned.Add(set);
            set.Populate("S", null, new List<AttributeDefinition>
            {
                new AttributeDefinition { Name = "MaxHealth", DefaultBaseValue = 100f, Category = AttributeCategory.Statistic },
            });
            var gc = Gc();
            gc.RegisterAttributeSet(new RuntimeAttributeSet(set));
            return gc;
        }

        // An instance removed while a restore has it off its saved handle (here from a magnitude calculation the
        // restore runs) ends its loop under the handle it started on, not the temporary one.
        [Test]
        public void Restore_RemovingAParkedRegionInstance_EndsItsLoop()
        {
            var buff = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(buff);
            buff.Populate("Buff", DurationPolicy.Infinite, default, default, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition>
                {
                    new ModifierDefinition { Attribute = "MaxHealth", Operation = Jbltx.Ugas.Kernel.ModifierOp.Add,
                        Magnitude = new MagnitudeDefinition { Type = MagnitudeType.CustomCalculation, CalculatorClass = "MMC_Cb", Value = 0f } },
                }, null, null, null);
            var src = GcWithHealth();
            src.RegisterMagnitudeCalculation("MMC_Cb", new CallbackMMC());
            src.ApplyEffect(buff);
            var snapshot = src.CaptureSnapshot(); // saves handle 1

            var aura = CueEffect("Aura", ExecutionPolicy.RunInParallel);
            var gc = GcWithHealth();
            var mmc = new CallbackMMC();
            gc.RegisterMagnitudeCalculation("MMC_Cb", mmc);
            var live = TrackLoops(gc.Effects);
            var world = new UgasSpatialWorld();
            world.Register(gc);
            world.AddRegion(RegionOf(aura), Vector3.zero);
            world.Tick();
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.Aura@1" }));
            bool removed = false;
            int parked = 0;
            mmc.OnCalculate = () =>
            {
                if (removed) return;
                foreach (var a in gc.Effects.ActiveEffects)
                    if (a.Definition == aura) { parked = a.Handle; removed = gc.RemoveEffect(a.Handle); break; }
            };
            gc.RestoreSnapshot(snapshot);
            Assert.That(removed, Is.True);
            Assert.That(parked, Is.LessThan(0), "removed while off its saved handle");
            foreach (var a in gc.Effects.ActiveEffects) Assert.That(a.Definition, Is.Not.EqualTo(aura));
            Assert.That(live, Is.Empty);
        }

        // Review PR 105 (round 9), finding 2: an instance removed while a restore has it off its saved handle reports
        // its Removed event under the handle it was applied with, not the temporary one.
        [Test]
        public void Restore_RemovingAParkedRegionInstance_ReportsItsOriginalHandle()
        {
            var buff = MmcBuff();
            var src = GcWithHealth();
            src.RegisterMagnitudeCalculation("MMC_Cb", new CallbackMMC());
            src.ApplyEffect(buff);
            var snapshot = src.CaptureSnapshot(); // saves handle 1

            var aura = CueEffect("Aura", ExecutionPolicy.RunInParallel);
            var gc = GcWithHealth();
            var mmc = new CallbackMMC();
            gc.RegisterMagnitudeCalculation("MMC_Cb", mmc);
            var world = new UgasSpatialWorld();
            world.Register(gc);
            var region = world.AddRegion(RegionOf(aura), Vector3.zero);
            world.Tick();
            Assert.That(gc.Effects.ActiveEffects[0].Handle, Is.EqualTo(1));
            var removedHandles = new List<int>();
            gc.Effects.OnEffectEvent += e => { if (e.Kind == EffectEventKind.Removed && e.EffectName == "Aura") removedHandles.Add(e.Handle); };
            bool released = false;
            mmc.OnCalculate = () => { if (!released) released = world.RemoveRegion(region); };
            gc.RestoreSnapshot(snapshot);
            Assert.That(released, Is.True);
            Assert.That(removedHandles, Is.EqualTo(new[] { 1 }));
        }

        private GameplayEffectDefinition MmcBuff()
        {
            var buff = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            _spawned.Add(buff);
            buff.Populate("Buff", DurationPolicy.Infinite, default, default, ExecutionPolicy.RunInParallel, 0,
                new List<ModifierDefinition>
                {
                    new ModifierDefinition { Attribute = "MaxHealth", Operation = Jbltx.Ugas.Kernel.ModifierOp.Add,
                        Magnitude = new MagnitudeDefinition { Type = MagnitudeType.CustomCalculation, CalculatorClass = "MMC_Cb", Value = 0f } },
                }, null, null, null);
            return buff;
        }

        // Review PR 105 (round 7), finding 1: a region released while a restore holds its instance off a saved
        // handle still removes that instance.
        [Test]
        public void Restore_ReleasingARegionWhileItsInstanceIsParked_RemovesTheInstance()
        {
            var buff = MmcBuff();
            var src = GcWithHealth();
            src.RegisterMagnitudeCalculation("MMC_Cb", new CallbackMMC());
            src.ApplyEffect(buff);
            var snapshot = src.CaptureSnapshot(); // saves handle 1

            var aura = CueEffect("Aura", ExecutionPolicy.RunInParallel);
            var gc = GcWithHealth();
            var mmc = new CallbackMMC();
            gc.RegisterMagnitudeCalculation("MMC_Cb", mmc);
            var live = TrackLoops(gc.Effects);
            var world = new UgasSpatialWorld();
            world.Register(gc);
            var region = world.AddRegion(RegionOf(aura), Vector3.zero);
            world.Tick();
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.Aura@1" }));
            bool released = false;
            mmc.OnCalculate = () => { if (!released) released = world.RemoveRegion(region); };
            gc.RestoreSnapshot(snapshot);
            Assert.That(released, Is.True);
            foreach (var a in gc.Effects.ActiveEffects) Assert.That(a.Definition, Is.Not.EqualTo(aura));
            Assert.That(live, Is.Empty);
        }

        // Review PR 105 (round 7), finding 2: a retained region successor on a saved handle, promoted by the restore
        // because its independent head was cleared, starts its loop under its new handle.
        [Test]
        public void Restore_PromotedParkedSuccessor_StartsItsLoopUnderItsNewHandle()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var src = Gc();
            src.ApplyEffect(burn);
            src.ApplyEffect(burn);
            var snapshot = src.CaptureSnapshot(); // saves handles 1 and 2

            var gc = Gc();
            var song = TimedCueEffect("Song", DurationPolicy.HasDuration, 10f, 5.0, onApplication: false, exec: ExecutionPolicy.RunInSequence);
            Assert.That(gc.ApplyEffect(song).Handle, Is.EqualTo(1));
            var world = new UgasSpatialWorld();
            world.Register(gc);
            world.AddRegion(RegionOf(song), Vector3.zero);
            world.Tick();
            Assert.That(gc.Effects.QueuedEffects.Count, Is.EqualTo(1));
            Assert.That(gc.Effects.QueuedEffects[0].Handle, Is.EqualTo(2));

            var live = TrackLoops(gc.Effects);
            live.Add("GameplayCue.Song@1");
            gc.RestoreSnapshot(snapshot);
            int promoted = -1;
            foreach (var a in gc.Effects.ActiveEffects) if (a.Definition == song) promoted = a.Handle;
            Assert.That(promoted, Is.EqualTo(3));
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.Song@3" }));
        }

        // Review PR 105 (round 7), finding 3: a restore started while another is in progress is refused before it
        // changes anything, and the outer restore still gives its parked instances valid handles.
        [Test]
        public void Restore_FromInsideAnotherRestore_IsRefused()
        {
            var buff = MmcBuff();
            var src = GcWithHealth();
            src.RegisterMagnitudeCalculation("MMC_Cb", new CallbackMMC());
            src.ApplyEffect(buff);
            var snapshot = src.CaptureSnapshot(); // saves handle 1

            var aura = CueEffect("Aura", ExecutionPolicy.RunInParallel);
            var gc = GcWithHealth();
            var mmc = new CallbackMMC();
            gc.RegisterMagnitudeCalculation("MMC_Cb", mmc);
            var live = TrackLoops(gc.Effects);
            var world = new UgasSpatialWorld();
            world.Register(gc);
            world.AddRegion(RegionOf(aura), Vector3.zero);
            world.Tick();
            UgasException refused = null;
            bool tried = false;
            mmc.OnCalculate = () =>
            {
                if (tried) return;
                tried = true;
                try { gc.RestoreSnapshot(snapshot); }
                catch (UgasException e) { refused = e; }
            };
            gc.RestoreSnapshot(snapshot);
            Assert.That(refused, Is.Not.Null);
            int auraHandle = 0;
            foreach (var a in gc.Effects.ActiveEffects) if (a.Definition == aura) auraHandle = a.Handle;
            Assert.That(auraHandle, Is.EqualTo(2));
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.Aura@2" }));
        }
    
        // Review PR 105 (round 8), finding 1: the promotion of a parked successor waits until the restore has given
        // it its new handle, so its Applied event carries that handle, not the temporary one.
        [Test]
        public void Restore_PromotedParkedSuccessor_ReportsItsNewHandle()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var src = Gc();
            src.ApplyEffect(burn);
            src.ApplyEffect(burn);
            var snapshot = src.CaptureSnapshot(); // saves handles 1 and 2

            var gc = Gc();
            var song = TimedCueEffect("Song", DurationPolicy.HasDuration, 10f, 5.0, onApplication: false, exec: ExecutionPolicy.RunInSequence);
            Assert.That(gc.ApplyEffect(song).Handle, Is.EqualTo(1));
            var world = new UgasSpatialWorld();
            world.Register(gc);
            world.AddRegion(RegionOf(song), Vector3.zero);
            world.Tick();
            Assert.That(gc.Effects.QueuedEffects[0].Handle, Is.EqualTo(2));

            var applied = new List<int>();
            gc.Effects.OnEffectEvent += e => { if (e.Kind == EffectEventKind.Applied && e.EffectName == "Song") applied.Add(e.Handle); };
            gc.RestoreSnapshot(snapshot);
            Assert.That(applied, Is.EqualTo(new[] { 3 }));
            Assert.That(gc.RemoveEffect(applied[0]), Is.True);
        }

        // Review PR 105 (round 8), finding 2: a parked successor whose head a restore-time callback removes is not
        // promoted under its temporary handle; no loop ever starts on a negative handle, and none is left behind.
        [Test]
        public void Restore_RemovingAParkedHeadFromACallback_StartsNoLoopOnATemporaryHandle()
        {
            var buff = MmcBuff();
            var src = GcWithHealth();
            src.RegisterMagnitudeCalculation("MMC_Cb", new CallbackMMC());
            src.ApplyEffect(buff);
            src.ApplyEffect(buff);
            var snapshot = src.CaptureSnapshot(); // saves handles 1 and 2

            var song = CueEffect("Song", ExecutionPolicy.RunInSequence);
            var gc = GcWithHealth();
            var mmc = new CallbackMMC();
            gc.RegisterMagnitudeCalculation("MMC_Cb", mmc);
            var world = new UgasSpatialWorld();
            world.Register(gc);
            world.AddRegion(RegionOf(song), Vector3.zero);
            world.AddRegion(RegionOf(song), new Vector3(1f, 0f, 0f));
            world.Tick();
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(1));
            Assert.That(gc.Effects.QueuedEffects.Count, Is.EqualTo(1));
            var live = TrackLoops(gc.Effects);
            live.Add("GameplayCue.Song@" + gc.Effects.ActiveEffects[0].Handle);
            var negative = new List<int>();
            gc.Effects.OnCue += (tag, type, handle) => { if (type == Jbltx.Ugas.Cues.CueNotifyType.Add && handle < 0) negative.Add(handle); };
            bool removed = false;
            mmc.OnCalculate = () =>
            {
                if (removed) return;
                foreach (var a in gc.Effects.ActiveEffects)
                    if (a.Definition == song) { removed = gc.RemoveEffect(a.Handle); break; }
            };
            gc.RestoreSnapshot(snapshot);
            Assert.That(removed, Is.True);
            Assert.That(negative, Is.Empty);
            var handles = new List<int>();
            foreach (var a in gc.Effects.ActiveEffects) if (a.Definition == song) handles.Add(a.Handle);
            Assert.That(handles.Count, Is.EqualTo(1));
            Assert.That(handles[0], Is.GreaterThan(2));
            Assert.That(live, Is.EquivalentTo(new[] { "GameplayCue.Song@" + handles[0] }));
            gc.RemoveEffect(handles[0]);
            Assert.That(live, Is.Empty);
        }

        // Review PR 105 (round 8), finding 3: once the sequence reaches int.MaxValue, an application is refused and
        // changes nothing, instead of wrapping to a negative handle.
        [Test]
        public void Apply_AtTheLastHandle_IsRefused()
        {
            var burn = Effect("Burn", DurationPolicy.Infinite, 0f, ExecutionPolicy.RunInParallel);
            var snapshot = Gc().CaptureSnapshot();
            snapshot.LastEffectHandle = int.MaxValue - 1;
            var gc = Gc();
            gc.RestoreSnapshot(snapshot);
            Assert.That(gc.ApplyEffect(burn).Handle, Is.EqualTo(int.MaxValue));
            Assert.Throws<UgasException>(() => gc.ApplyEffect(burn));
            Assert.That(gc.Effects.ActiveEffects.Count, Is.EqualTo(1), "a refused application changes nothing");
            Assert.That(gc.Effects.LastHandle, Is.EqualTo(int.MaxValue));
            Assert.That(gc.CaptureSnapshot().LastEffectHandle, Is.EqualTo(int.MaxValue));
        }
}
}
