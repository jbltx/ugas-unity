using System;
using System.Collections.Generic;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Runtime;
using Jbltx.Ugas.Scene;

namespace Jbltx.Ugas.Persistence
{
    /// <summary>
    /// The scheduled executions of one instance that an offline advance lists and does not perform (SPEC §14.5
    /// <c>MissedExecutions</c>).
    /// </summary>
    public sealed class MissedExecutions
    {
        /// <summary>The <c>OwnerActorID</c> of the snapshot that holds the instance: a handle is unique in one GC only (§9.9).</summary>
        public string Owner;

        /// <summary>The instance, as its record was in the document before the advance.</summary>
        public ActiveEffectRecord Record;

        /// <summary>Tick time after the capture of the first listed execution (0 &lt; FirstAt &lt;= elapsed).</summary>
        public double FirstAt;

        /// <summary>The instance's <c>Period</c>.</summary>
        public double Period;

        /// <summary>The listed executions: <c>Count</c> executions of the instance's schedule (§9.3 rule 1), the first at
        /// <see cref="FirstAt"/>, each next one <see cref="Period"/> later. At least 1.</summary>
        public long Count;

        /// <summary>True: the first listed execution is the execution on application of a record that started in the gap.</summary>
        public bool OnApplication;
    }

    /// <summary>
    /// Offline duration advancement (SPEC §14.5): advances a saved document by the time that passed between the save and
    /// the load, before the load. The advanced document is what a capture would write of a world loaded from the document
    /// and run for <c>elapsed</c> with no call from the host, except that no periodic execution is performed: each is
    /// listed instead. Base Values, <c>ExecutionCount</c> and every <c>Stream</c> stay as saved, and no event is emitted.
    /// </summary>
    /// <remarks>
    /// This runtime performs none of the listed executions: what to do with the list is the title's decision (a reward of
    /// its own, nothing, or performing the executions after the load, §14.5). An advance changes no GC and may be made at
    /// any time; the document it is given is not changed.
    /// </remarks>
    public static class OfflineAdvance
    {
        /// <summary>
        /// Advances a lone snapshot by <paramref name="elapsed"/> tick-time units (§14.5 <c>AdvanceOfflineTime</c>).
        /// </summary>
        /// <param name="snapshot">The document; it is not changed.</param>
        /// <param name="elapsed">The gap since the capture, already converted to tick time by the title: finite, not negative.</param>
        /// <param name="timestamp">The title's clock reading for the advanced document, written as its
        /// <c>CaptureTimestamp</c>; null removes it. An advance by 0 leaves it as saved.</param>
        /// <param name="missed">The executions of the gap, one entry per instance, in the order the instances became active.</param>
        /// <returns>The advanced document.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="elapsed"/> is negative or not finite: refused, with
        /// no reason of §14.4.1.</exception>
        /// <exception cref="SnapshotRefusedException">The document fails the check of §14.4.1 (except
        /// <c>value-mismatch</c> and <c>dependency-cycle</c>). A lone snapshot does not say which GC it is for, so its
        /// owner, the attributes that GC registers and the regions of its world are not checked: the load checks them.</exception>
        public static GCSnapshot Advance(GCSnapshot snapshot, double elapsed, double? timestamp, out List<MissedExecutions> missed)
        {
            if (snapshot == null) throw new ArgumentNullException(nameof(snapshot));
            CheckElapsed(elapsed);
            UgasController.CheckDocument(snapshot, regionsResolved: false);
            var copy = Clone(snapshot);
            missed = new List<MissedExecutions>();
            if (elapsed == 0) return copy;
            Run(new List<GCSnapshot> { copy }, worldSave: false, elapsed, origin: 0.0, timestamp, missed);
            return copy;
        }

        /// <summary>
        /// Advances a world save by <paramref name="elapsed"/> tick-time units, as one document (§14.5, §14.6 rule 4): the
        /// records that start in the gap rank across every controller as they would have live, and the list is one list.
        /// </summary>
        /// <param name="save">The world save; it is not changed.</param>
        /// <param name="elapsed">The gap since the capture, in tick time: finite, not negative.</param>
        /// <param name="timestamp">The clock reading written on the save and each of its snapshots; null removes it.</param>
        /// <param name="scene">The scene definition of the data named <see cref="WorldSave.Scene"/>, or null when the data has none.</param>
        /// <param name="configurations">The controller configuration of a <c>Name</c>, or null when the data has none.</param>
        /// <param name="missed">The executions of the gap, one list for the save, in the order the instances became active.</param>
        /// <returns>The advanced world save, its <c>Time</c> increased by <paramref name="elapsed"/>.</returns>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="elapsed"/> is negative or not finite.</exception>
        /// <exception cref="ArgumentException"><paramref name="scene"/> is a scene other than the one the save names: a
        /// caller error, with no reason of §14.4.1.</exception>
        /// <exception cref="SnapshotRefusedException">The save fails the check a world load makes (§14.4.1), except
        /// <c>value-mismatch</c> and <c>dependency-cycle</c>; each instance is checked against its configuration.</exception>
        public static WorldSave Advance(WorldSave save, double elapsed, double? timestamp, SceneDefinition scene,
            Func<string, GameplayControllerConfig> configurations, out List<MissedExecutions> missed)
        {
            if (save == null) throw new ArgumentNullException(nameof(save));
            if (scene != null && !string.IsNullOrEmpty(save.Scene) && LoadedScene.SceneNameOfDefinition(scene) != save.Scene)
                throw new ArgumentException($"World save names scene '{save.Scene}'; the scene given is '{LoadedScene.SceneNameOfDefinition(scene)}' (§14.5).", nameof(scene));
            return Advance(save, elapsed, timestamp, n => scene, configurations, out missed);
        }

        /// <summary>
        /// Advances a world save (§14.5), its scene found by the <see cref="WorldSave.Scene"/> it names.
        /// </summary>
        /// <param name="scenes">The scene definition of a scene name, or null when the data has none
        /// (refused as <c>unknown-reference</c>).</param>
        public static WorldSave Advance(WorldSave save, double elapsed, double? timestamp, Func<string, SceneDefinition> scenes,
            Func<string, GameplayControllerConfig> configurations, out List<MissedExecutions> missed)
        {
            if (save == null) throw new ArgumentNullException(nameof(save));
            if (scenes == null) throw new ArgumentNullException(nameof(scenes));
            CheckElapsed(elapsed);
            CheckWorldSave(save, scenes, configurations);
            var copy = new WorldSave
            {
                Version = save.Version,
                ContentVersion = save.ContentVersion,
                CaptureTimestamp = save.CaptureTimestamp,
                Scene = save.Scene,
                Time = save.Time,
            };
            foreach (var e in save.Instances)
                copy.Instances.Add(new SavedInstance
                {
                    InstanceId = e.InstanceId,
                    Controller = e.Controller,
                    Team = e.Team,
                    Position = e.Position,
                    Rotation = e.Rotation,
                    Snapshot = Clone(e.Snapshot),
                });
            missed = new List<MissedExecutions>();
            if (elapsed == 0) return copy;
            var snapshots = new List<GCSnapshot>();
            foreach (var e in copy.Instances) snapshots.Add(e.Snapshot);
            // The clock the advance compares at and writes: Time and elapsed are each finite, their sum need not be.
            double clock = save.Time + elapsed;
            if (double.IsInfinity(clock))
                throw new ArgumentOutOfRangeException(nameof(elapsed), elapsed, $"World save Time {save.Time} advanced by {elapsed} is not a finite clock (§14.5, §14.6).");
            Run(snapshots, worldSave: true, elapsed, origin: save.Time, timestamp, missed);
            copy.Time = clock;
            copy.CaptureTimestamp = timestamp;
            return copy;
        }

        private static void CheckElapsed(double elapsed)
        {
            if (double.IsNaN(elapsed) || double.IsInfinity(elapsed) || elapsed < 0)
                throw new ArgumentOutOfRangeException(nameof(elapsed), elapsed, "An offline advance takes a finite, not negative elapsed time (§14.5).");
        }

        // §14.5: a world save's advance checks it as the world load does: its form, each snapshot, and each instance
        // against the configuration it is created from (its sets, their attributes, a Base Value for each) and the
        // regions of the save's scene.
        private static void CheckWorldSave(WorldSave save, Func<string, SceneDefinition> scenes, Func<string, GameplayControllerConfig> configurations)
        {
            if (save.Version != WorldSave.CurrentVersion)
                throw new SnapshotRefusedException("unsupported-version", $"World save version {save.Version} is not supported (this runtime reads {WorldSave.CurrentVersion}).");
            SceneLoader.CheckWorldSaveForm(save);
            var scene = string.IsNullOrEmpty(save.Scene) ? null : scenes(save.Scene);
            if (scene == null || LoadedScene.SceneNameOfDefinition(scene) != save.Scene)
                throw new SnapshotRefusedException("unknown-reference", $"World save names scene '{save.Scene}', which the data does not have (§14.4.1).");
            var regions = new HashSet<string>();
            foreach (var r in scene.Regions)
                if (r?.Region != null) regions.Add(!string.IsNullOrEmpty(r.Region.RegionName) ? r.Region.RegionName : r.Region.name);

            // The configuration and placement of each entry, as the world load resolves them (§14.6 rule 2, §18.2).
            var resolved = SceneLoader.ResolveWorldSaveEntries(save, scene, configurations);
            for (int i = 0; i < save.Instances.Count; i++)
            {
                var entry = save.Instances[i];
                var config = resolved[i].Config;
                var snapshot = entry.Snapshot;
                UgasController.CheckDocument(snapshot, regionsResolved: true);
                foreach (var m in snapshot.Regions)
                    if (!regions.Contains(m.Region.Name))
                        throw new SnapshotRefusedException("unknown-reference", $"World save entry '{entry.InstanceId}' is a member of region '{m.Region.Name}', which is not a region of scene '{save.Scene}' (§14.4.1).");

                // The sets and attributes the configuration registers, and a Base Value for each (§14.4.1).
                var registered = new Dictionary<string, HashSet<string>>();
                foreach (var set in config.AttributeSets)
                {
                    if (set == null) continue;
                    var names = new HashSet<string>();
                    foreach (var a in set.Attributes) names.Add(a.Name);
                    registered[set.SetName] = names;
                }
                var given = new HashSet<string>();
                foreach (var a in snapshot.Attributes)
                {
                    if (!registered.TryGetValue(a.Set ?? "", out var names))
                        throw new SnapshotRefusedException("unknown-reference", $"World save entry '{entry.InstanceId}' has Attribute Set '{a.Set}', which its configuration does not register (§14.4.1).");
                    if (!names.Contains(a.Name))
                        throw new SnapshotRefusedException("unknown-reference", $"World save entry '{entry.InstanceId}' has Attribute '{a.Set}.{a.Name}', which its configuration does not register (§14.4.1).");
                    given.Add(a.Set + "\n" + a.Name);
                }
                foreach (var kv in registered)
                    foreach (var name in kv.Value)
                        if (!given.Contains(kv.Key + "\n" + name))
                            throw new SnapshotRefusedException("content-mismatch", $"World save entry '{entry.InstanceId}' has no Base Value for '{kv.Key}.{name}', which its configuration registers (§14.4.1).");
            }
        }

        /// <summary>A copy of a snapshot that shares nothing an advance changes.</summary>
        internal static GCSnapshot Clone(GCSnapshot s)
        {
            var copy = new GCSnapshot
            {
                Version = s.Version,
                OwnerActorId = s.OwnerActorId,
                CaptureTimestamp = s.CaptureTimestamp,
                LastGrantHandle = s.LastGrantHandle,
                LastEffectHandle = s.LastEffectHandle,
            };
            copy.Attributes.AddRange(s.Attributes);
            foreach (var r in s.ActiveEffects) copy.ActiveEffects.Add(CloneRecord(r));
            copy.GrantedAbilities.AddRange(s.GrantedAbilities);
            copy.OwnedTags.AddRange(s.OwnedTags);
            foreach (var m in s.Regions)
                copy.Regions.Add(new RegionMembership { Region = m.Region, AppliedEffects = m.AppliedEffects == null ? null : new List<int>(m.AppliedEffects) });
            return copy;
        }

        private static ActiveEffectRecord CloneRecord(ActiveEffectRecord r)
        {
            if (r.GrantHandles != null) r.GrantHandles = new List<AbilitySpecHandle>(r.GrantHandles);
            return r;
        }

        // One record of the document while it is advanced.
        private sealed class Slot
        {
            public GCSnapshot Snapshot;
            public ActiveEffectRecord Record;
            public ActiveEffectRecord Saved;   // as it was in the document before the advance
            public bool Waiting;
            public bool Removed;
            public int QueueIndex;              // the saved QueueIndex of a waiting record
        }

        // An instance that runs during the gap (§14.5 NewRun), scheduled on the clock as live play schedules it: a
        // restored record from the load's clock (GameplayEffectsSystem.RestoreActive), a promoted one from its
        // predecessor's compensated end (§9.3 rule 7).
        private sealed class Running
        {
            public Slot Slot;
            public Deadline Start;
            public double FirstExecutionAt = double.NaN;   // a restored record's first scheduled execution
            public double End = double.PositiveInfinity;   // its expiry; +Infinity for an Infinite record
            public double EndError;
            public double Period;                          // 0 when not periodic
            public long Scheduled;                         // scheduled executions due so far
            public long Count;                             // listed executions, the one on application included
            public double FirstAt = double.NaN;            // clock of the first listed execution
            public bool OnApplication;
            public bool Ended;

            public double NextExecutionAt => Period > 0
                ? ActiveGameplayEffect.ExecutionDueAt(Start, FirstExecutionAt, Scheduled, Period)
                : double.PositiveInfinity;
        }

        private static void Run(List<GCSnapshot> snapshots, bool worldSave, double elapsed, double origin, double? timestamp, List<MissedExecutions> missed)
        {
            // The records of each snapshot, and the order the running ones keep in it.
            var slots = new Dictionary<GCSnapshot, List<Slot>>();
            var runningOrder = new Dictionary<GCSnapshot, List<Slot>>();
            var lastGrant = new Dictionary<GCSnapshot, ulong>();
            var lastEffect = new Dictionary<GCSnapshot, int>();
            long nextOrder = 1;
            bool ordersExhausted = false;       // a given ActivationOrder is long.MaxValue: none is left above it
            var runs = new List<Running>();
            foreach (var s in snapshots)
            {
                // The records as given, for the list; then the document is read as the current version, as a restore
                // reads it (handles, timings, counts, sequence state), before anything is simulated.
                var given = new List<ActiveEffectRecord>();
                foreach (var r in s.ActiveEffects) given.Add(CloneRecord(r));
                UgasController.NormalizeForLoad(s);
                var list = new List<Slot>();
                var order = new List<Slot>();
                for (int i = 0; i < s.ActiveEffects.Count; i++)
                {
                    var r = s.ActiveEffects[i];
                    var saved = given[i];
                    bool waiting = r.ExecutionPolicyState.HasValue && r.ExecutionPolicyState.Value.QueueIndex > 0;
                    var slot = new Slot
                    {
                        Snapshot = s, Record = r, Saved = saved, Waiting = waiting,
                        QueueIndex = r.ExecutionPolicyState?.QueueIndex ?? 0,
                    };
                    list.Add(slot);
                    if (!waiting) order.Add(slot);
                    if (r.ActivationOrder is long o && o >= nextOrder)
                    {
                        if (o == long.MaxValue) ordersExhausted = true;
                        else nextOrder = o + 1;
                    }
                }
                slots[s] = list;
                runningOrder[s] = order;
                lastGrant[s] = s.LastGrantHandle != 0 ? s.LastGrantHandle : GreatestGrantHandle(s);
                int effect = s.LastEffectHandle;
                if (effect == 0) foreach (var r in s.ActiveEffects) if (r.Handle > effect) effect = r.Handle;
                lastEffect[s] = effect;
            }

            // Every instance that runs during the gap, in the order it became active (§14.3.5): by ActivationOrder in a
            // world save, in record order in a lone snapshot.
            var initial = new List<Slot>();
            foreach (var s in snapshots) initial.AddRange(runningOrder[s]);
            if (worldSave)
            {
                var position = new Dictionary<Slot, int>();
                for (int i = 0; i < initial.Count; i++) position[initial[i]] = i;
                initial.Sort((a, b) =>
                {
                    int c = (a.Record.ActivationOrder ?? 0).CompareTo(b.Record.ActivationOrder ?? 0);
                    return c != 0 ? c : position[a].CompareTo(position[b]);
                });
            }
            foreach (var slot in initial) runs.Add(Restored(slot, origin));

            // 1. Live play from the load: the Tick that starts it closes the instant at the load, then processes every
            // instant due before the gap's end, earliest first; the capture closes the instant at the end (§9.3 rule 4,
            // §14.5). Each instant is grouped by the live scheduler's own rule (GameplayEffectsSystem.InInstant):
            // executions before expiries, each in the order the instances became active. No execution is performed:
            // each is counted against the instant it is processed in.
            bool changed = false;
            double target = origin + elapsed;
            double now = origin;

            void Expire(Running x)
            {
                x.Ended = true;
                changed = true;
                var s = x.Slot.Snapshot;
                x.Slot.Removed = true;
                // Dropped with its GrantHandles: those grants are gone (§9.8); its handle leaves every membership.
                foreach (var m in s.Regions) m.AppliedEffects?.RemoveAll(h => h == x.Slot.Record.Handle);
                var next = FirstWaiting(slots[s], x.Slot.Record.Effect);
                if (next == null) return;
                // The hand-over (§9.6): it starts at x's exact end, behind every record that runs in its snapshot.
                next.Waiting = false;
                runningOrder[s].Add(next);
                var record = next.Record;
                if (x.Slot.Record.ActivationOrder != null)
                {
                    // Above every ActivationOrder of the document as given (§14.5): a value that wraps would rank it
                    // first. The document is well formed; the arithmetic has no room, so the call is refused.
                    if (ordersExhausted)
                        throw new ArgumentException($"No ActivationOrder is left above {long.MaxValue} for a record that starts in the gap (§14.5).",
                            worldSave ? "save" : "snapshot");
                    record.ActivationOrder = nextOrder;
                    if (nextOrder == long.MaxValue) ordersExhausted = true;
                    else nextOrder++;
                }
                // Its grants, above LastGrantHandle, in declaration order (§9.8, §14.5).
                List<AbilitySpecHandle> held = null;
                ulong grant = lastGrant[s];
                // A load keeps room above the grant handles for every grant (UgasController.ValidateForRestore):
                // a promotion that would leave none is refused rather than writing a handle that wraps.
                ulong room = (ulong)s.GrantedAbilities.Count + 1;
                foreach (var e in record.Effect.GrantedAbilities)
                    if (UgasController.GrantRefusal(e.Ability) == null)
                    {
                        if (grant >= ulong.MaxValue - room)
                            throw new SnapshotRefusedException("malformed", $"Snapshot grant handles reach {grant}; no grant handle is left for the grants of a record that starts in the gap (§14.4.1, §14.5).");
                        (held ??= new List<AbilitySpecHandle>()).Add(new AbilitySpecHandle(++grant));
                    }
                lastGrant[s] = grant;
                record.GrantHandles = held;
                next.Record = record;
                runs.Add(Promoted(next, new Deadline(x.End, x.EndError)));
            }

            // One instant (UgasWorld.ProcessInstant): the events collected at its start, so a record promoted in it
            // waits for the next one.
            void Instant(double t, double limit)
            {
                var collected = runs.ToArray();
                foreach (var x in collected)
                    if (!x.Ended && GameplayEffectsSystem.InInstant(x.NextExecutionAt, t, limit))
                    {
                        double at = x.NextExecutionAt;
                        if (x.Count == 0) x.FirstAt = at;
                        x.Scheduled++;
                        x.Count++;
                    }
                foreach (var x in collected)
                    if (!x.Ended && GameplayEffectsSystem.InInstant(x.End, t, limit)) Expire(x);
            }

            bool DueAt(double t)
            {
                foreach (var x in runs)
                    if (!x.Ended && (GameplayEffectsSystem.InInstant(x.NextExecutionAt, t, double.PositiveInfinity)
                        || GameplayEffectsSystem.InInstant(x.End, t, double.PositiveInfinity))) return true;
                return false;
            }

            Instant(now, double.PositiveInfinity);
            for (int instants = 0; ; instants++)
            {
                SkipExecutions(runs, target, elapsed, ref now);
                double due = double.PositiveInfinity;
                foreach (var x in runs)
                {
                    if (x.Ended) continue;
                    double next = x.NextExecutionAt;
                    if (next < due && GameplayEffectsSystem.BeforeTarget(next, target)) due = next;
                    if (x.End < due && GameplayEffectsSystem.BeforeTarget(x.End, target)) due = x.End;
                }
                if (double.IsPositiveInfinity(due)) break;
                if (due > now) now = due;
                Instant(now, target);
            }
            now = target;
            for (int pass = 0; DueAt(now); pass++)
            {
                if (pass >= MaxCloseInstantPasses) throw UnsettledInstant(now, elapsed);
                // Once no expiry is due here, each pass runs one execution of every instance still due: the passes
                // decide nothing but the counts, which are taken at once.
                bool expiry = false;
                foreach (var x in runs)
                    if (!x.Ended && GameplayEffectsSystem.InInstant(x.End, now, double.PositiveInfinity)) expiry = true;
                if (!expiry)
                {
                    foreach (var x in runs)
                        if (!x.Ended && x.Period > 0)
                        {
                            long before = x.Scheduled;
                            Take(x, k => GameplayEffectsSystem.InInstant(Due(x, k), now, double.PositiveInfinity), elapsed);
                            // Live play's capture gives up past that many passes (UgasWorld.CloseInstant).
                            if (x.Scheduled - before > MaxCloseInstantPasses - pass) throw UnsettledInstant(now, elapsed);
                        }
                    break;
                }
                Instant(now, double.PositiveInfinity);
            }

            // 2. The executions of the gap, one entry per instance, and the timers of the records that remain, as the
            // capture writes them (GameplayEffectsSystem.CaptureTiming).
            foreach (var x in runs)
            {
                var record = x.Slot.Record;
                if (x.Count > 0)
                    missed.Add(new MissedExecutions
                    {
                        Owner = x.Slot.Snapshot.OwnerActorId,
                        Record = x.Slot.Saved,
                        Period = x.Period,
                        Count = x.Count,
                        OnApplication = x.OnApplication,
                        FirstAt = x.FirstAt - origin,
                    });
                if (!x.Ended)
                {
                    GameplayEffectsSystem.CaptureTiming(now, x.Period, x.NextExecutionAt, record.HasDuration, x.End,
                        record.Effect.name, out double remaining, out double periodElapsed);
                    if (x.Period > 0) record.PeriodElapsed = periodElapsed;
                    if (record.HasDuration) record.RemainingDuration = remaining;
                }
                x.Slot.Record = record;
            }

            // 3. The document.
            foreach (var s in snapshots)
            {
                // §14.3: the running records, then the waiting records by queue, the queues in the order of their running
                // records, with QueueIndex from 0.
                var records = new List<ActiveEffectRecord>();
                var running = new List<Slot>();
                foreach (var slot in runningOrder[s]) if (!slot.Removed) running.Add(slot);
                foreach (var slot in running)
                {
                    var r = slot.Record;
                    if (r.ExecutionPolicyState.HasValue) r.ExecutionPolicyState = new ExecutionPolicyState { QueueIndex = 0 };
                    records.Add(r);
                }
                foreach (var head in running)
                {
                    if (!head.Record.ExecutionPolicyState.HasValue) continue;
                    var queue = new List<Slot>();
                    foreach (var slot in slots[s])
                        if (slot.Waiting && !slot.Removed && slot.Record.Effect == head.Record.Effect) queue.Add(slot);
                    queue.Sort((a, b) => a.QueueIndex.CompareTo(b.QueueIndex));
                    for (int i = 0; i < queue.Count; i++)
                    {
                        var r = queue[i].Record;
                        r.ExecutionPolicyState = new ExecutionPolicyState { QueueIndex = i + 1 };
                        records.Add(r);
                    }
                }
                s.ActiveEffects.Clear();
                s.ActiveEffects.AddRange(records);
                // The last handles, as given or defaulted, past the grant handles the advance issued; 0 stays absent.
                s.LastEffectHandle = lastEffect[s];
                s.LastGrantHandle = lastGrant[s];
            }
            // A CurrentValue copy is a value of the saved state: when a record ended or started, every copy of the
            // document goes, in a world save from every snapshot (§14.5).
            if (changed)
                foreach (var s in snapshots)
                    for (int i = 0; i < s.Attributes.Count; i++)
                    {
                        var a = s.Attributes[i];
                        a.CurrentValue = null;
                        s.Attributes[i] = a;
                    }
            // The caller's clock reading, where the host would have given one; none removes it (§14.5).
            foreach (var s in snapshots) s.CaptureTimestamp = timestamp;
        }

        // Well under long.MaxValue, so the count, its adjustment by one or two and the execution on application fit.
        private const double MaxCount = 1L << 62;

        // The passes live play's capture makes to close the instant at the end of the gap before it gives up
        // (UgasWorld.MaxCloseInstantPasses): one execution of each instance due per pass.
        private const int MaxCloseInstantPasses = 1000;

        private static ArgumentOutOfRangeException TooManyExecutions(double elapsed) =>
            new ArgumentOutOfRangeException("elapsed", elapsed, $"An offline advance lists at most {MaxCount} executions of one instance (§14.5).");

        // The instant at the end of the gap holds more executions of one instance than live play's capture closes.
        private static ArgumentOutOfRangeException UnsettledInstant(double clock, double elapsed) =>
            new ArgumentOutOfRangeException("elapsed", elapsed,
                $"The instant at clock {clock} holds more executions than a capture closes in {MaxCloseInstantPasses} passes; live play could not capture it (§14.5).");

        // A running record of the document, restored at the load's clock (GameplayEffectsSystem.RestoreActive).
        private static Running Restored(Slot slot, double now)
        {
            var r = slot.Record;
            var x = new Running { Slot = slot, Start = Deadline.At(now) };
            if (r.Effect.IsPeriodic)
            {
                x.Period = r.Effect.Period.Period;
                x.FirstExecutionAt = now + Math.Max(0.0, x.Period - r.PeriodElapsed);
            }
            if (r.HasDuration) x.End = now + Math.Max(0.0, r.RemainingDuration);
            return x;
        }

        // A waiting record that starts at its predecessor's compensated end (GameplayEffectsSystem.StartSchedule),
        // with its execution on application.
        private static Running Promoted(Slot slot, Deadline start)
        {
            var r = slot.Record;
            var x = new Running { Slot = slot, Start = start };
            if (r.Effect.IsPeriodic) x.Period = r.Effect.Period.Period;
            if (r.HasDuration)
            {
                var end = start.Plus(Math.Max(0.0, r.RemainingDuration));
                x.End = end.Value;
                x.EndError = end.Error;
            }
            if (x.Period > 0 && r.Effect.Period.ExecuteOnApplication)
            {
                x.OnApplication = true;
                x.Count = 1;
                x.FirstAt = start.Value;
            }
            return x;
        }

        // Counts at once, per instance, the executions due before a cut C ahead of the next structural event (an
        // expiry, which may promote a record, or the gap's end). Between structural events the running instances are
        // fixed, and how executions group into instants changes no count, except where an instant reaches past the cut:
        // an instant opened at a skipped execution d holds every event due by d + TimeResolution(d), so the cut is taken
        // where that reach of every skipped execution ends before the first execution left of another instance (an
        // instant holds one execution of each instance). The instant loop then
        // processes every instant from the cut exactly as live play groups them. The cost is per structural event and
        // instance (with a few tries for the cut), not per execution.
        // Deadlines that round to one clock are not stuck: each is processed in an instant of its own at that clock, and
        // the exact schedule moves the clock again after a few of them (Deadline keeps the rounding error).
        private static void SkipExecutions(List<Running> runs, double target, double elapsed, ref double now)
        {
            double limit = double.PositiveInfinity;
            foreach (var y in runs)
                if (!y.Ended && y.End < limit) limit = y.End;
            var periodic = new List<Running>();
            foreach (var x in runs)
                if (!x.Ended && x.Period > 0) periodic.Add(x);
            if (periodic.Count == 0) return;
            if (double.IsPositiveInfinity(limit))
            {
                // No expiry is pending: every execution due before the target instant is processed before it, whatever
                // instants live play groups it into, and nothing else happens until the target.
                foreach (var x in periodic) Take(x, k => GameplayEffectsSystem.BeforeTarget(Due(x, k), target), elapsed);
                return;
            }
            var until = new long[periodic.Count];
            var next = new double[periodic.Count];
            double cut = double.PositiveInfinity;
            for (int attempt = 0; attempt < MaxCutAttempts; attempt++)
            {
                // The earliest execution left, and the earliest of another instance: an instant holds one execution
                // of each instance, so a skipped instant can absorb only another instance's execution.
                double first = double.PositiveInfinity, second = double.PositiveInfinity;
                int owner = -1;
                for (int i = 0; i < periodic.Count; i++)
                {
                    var x = periodic[i];
                    until[i] = Find(x, k =>
                    {
                        double d = Due(x, k);
                        return d < cut && d + GameplayEffectsSystem.TimeResolution(d) < limit && GameplayEffectsSystem.BeforeTarget(d, target);
                    }, elapsed);
                    next[i] = Due(x, until[i]);
                    if (next[i] < first) { second = first; first = next[i]; owner = i; }
                    else if (next[i] < second) second = next[i];
                }
                double latest = double.NegativeInfinity;
                for (int i = 0; i < periodic.Count; i++)
                {
                    var x = periodic[i];
                    if (until[i] == x.Scheduled) continue;
                    double last = Due(x, until[i] - 1);
                    if (last + GameplayEffectsSystem.TimeResolution(last) >= (i == owner ? second : first)) latest = Math.Max(latest, last);
                }
                if (double.IsNegativeInfinity(latest))
                {
                    for (int i = 0; i < periodic.Count; i++) Commit(periodic[i], until[i], elapsed);
                    return;
                }
                // A skipped instant would reach another instance's execution left: cut before the latest that does.
                cut = latest;
            }
            // No cut found: some schedules are dense (each instant reaches the next execution of another instance).
            // Batch the rounds of the instances due first, dropping the latest due ones until the rest run in rounds
            // that reach none of the dropped instances: the work grows with the events of slower instances, not with
            // the executions of the dense ones.
            var order = new List<Running>(periodic);
            var due = new Dictionary<Running, double>();
            foreach (var x in order) due[x] = Due(x, x.Scheduled);
            order.Sort((a, b) => due[a].CompareTo(due[b]));
            for (int n = order.Count; n >= 1; n--)
                if (Rounds(order.GetRange(0, n), order.GetRange(n, order.Count - n), limit, target, elapsed, ref now)) return;
        }

        // Dense schedules: while every instant holds exactly one execution of every instance of `dense`, no execution
        // of the `others` and no expiry, live play runs them in rounds, one instant each, opened at the earliest of the
        // round's executions. Takes the longest run of such rounds at once (doubling then bisecting); the instant loop
        // processes what follows. False when not even the first round qualifies.
        private static bool Rounds(List<Running> dense, List<Running> others, double limit, double target, double elapsed, ref double now)
        {
            double start = now;
            long room = long.MaxValue;
            foreach (var x in dense) room = Math.Min(room, (long)MaxCount - x.Count);
            double other = double.PositiveInfinity;
            foreach (var y in others) other = Math.Min(other, Due(y, y.Scheduled));

            double Opened(long r)
            {
                double first = double.PositiveInfinity;
                foreach (var x in dense) first = Math.Min(first, Due(x, x.Scheduled + r));
                return Math.Max(start, first);
            }

            bool Round(long r)
            {
                double t = Opened(r);
                double reach = t + GameplayEffectsSystem.TimeResolution(t);
                if (!(limit > reach) || !(other > reach)) return false;
                foreach (var x in dense)
                {
                    double d = Due(x, x.Scheduled + r);
                    if (d > reach || !GameplayEffectsSystem.BeforeTarget(d, target)) return false;
                }
                return true;
            }

            if (!Round(0)) return false;
            // Rounds 0 to lo hold; at most `room` rounds fit a count, so the probe stops at round `room`.
            long lo = 0, hi, step = 1;
            while (true)
            {
                long probe = step >= room - lo ? room : lo + step;
                if (!Round(probe)) { hi = probe; break; }
                if (probe == room) throw TooManyExecutions(elapsed);
                lo = probe;
                step *= 2;
            }
            while (hi - lo > 1)
            {
                long mid = lo + (hi - lo) / 2;
                if (Round(mid)) lo = mid; else hi = mid;
            }
            // Rounds 0 to lo, then the clock of the last one.
            now = Opened(lo);
            foreach (var x in dense) Commit(x, x.Scheduled + lo + 1, elapsed);
            return true;
        }

        // The tries for a cut before the instant loop processes one instant of its own.
        private const int MaxCutAttempts = 16;

        // Counts the executions of x from its next one while `due` holds of their index (monotone), doubling then
        // bisecting: bounded whatever the ratio of the period to the clock.
        private static void Take(Running x, Func<long, bool> due, double elapsed) => Commit(x, Find(x, due, elapsed), elapsed);

        // The index of x's first execution from its next one for which `due` fails.
        private static long Find(Running x, Func<long, bool> due, double elapsed)
        {
            long from = x.Scheduled;
            if (!due(from)) return from;
            // At most `room` executions fit the count: the probe stops at index from + room, whose being due refuses.
            long max = from + ((long)MaxCount - x.Count);
            long lo = from, hi, step = 1;
            while (true)
            {
                long probe = step >= max - lo ? max : lo + step;
                if (!due(probe)) { hi = probe; break; }
                if (probe == max) throw TooManyExecutions(elapsed);
                lo = probe;
                step *= 2;
            }
            while (hi - lo > 1)
            {
                long mid = lo + (hi - lo) / 2;
                if (due(mid)) lo = mid; else hi = mid;
            }
            return hi;
        }

        // Lists x's executions up to index `hi` (excluded).
        private static void Commit(Running x, long hi, double elapsed)
        {
            long from = x.Scheduled;
            if (hi == from) return;
            if (x.Count == 0) x.FirstAt = x.NextExecutionAt;
            x.Count += hi - from;
            x.Scheduled = hi;
        }

        private static double Due(Running x, long scheduled) =>
            ActiveGameplayEffect.ExecutionDueAt(x.Start, x.FirstExecutionAt, scheduled, x.Period);

        // The waiting record of that effect with the lowest QueueIndex left in the snapshot.
        private static Slot FirstWaiting(List<Slot> slots, GameplayEffectDefinition effect)
        {
            Slot first = null;
            foreach (var s in slots)
                if (s.Waiting && !s.Removed && s.Record.Effect == effect && (first == null || s.QueueIndex < first.QueueIndex)) first = s;
            return first;
        }

        private static ulong GreatestGrantHandle(GCSnapshot s)
        {
            ulong greatest = 0;
            foreach (var g in s.GrantedAbilities) if (g.Handle.Value > greatest) greatest = g.Handle.Value;
            foreach (var r in s.ActiveEffects)
                if (r.GrantHandles != null) foreach (var h in r.GrantHandles) if (h.Value > greatest) greatest = h.Value;
            return greatest;
        }
    }
}
