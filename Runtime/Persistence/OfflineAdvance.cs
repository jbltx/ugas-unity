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

        // An instance that runs during the gap (§14.5 NewRun).
        private sealed class Running
        {
            public Slot Slot;
            public double Start;
            public double End;                  // +Infinity for an Infinite record
            public bool Started;
            public bool Ended;
        }

        // The resolution live play has at the compared time (§14.5, §9.3 rule 7): the live scheduler's own
        // GameplayEffectsSystem.TimeResolution, at the clock of offset t into the gap: origin + t, where origin is 0 for a
        // lone snapshot and the save's Time for a world save. It depends on no record: not on how long an instance has
        // been active nor on its interval, so two records compare times alike, and each comparison matches the run the
        // advance stands for.
        private static double Tolerance(double origin, double t) => GameplayEffectsSystem.TimeResolution(origin + t);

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
            foreach (var slot in initial) runs.Add(NewRun(slot, 0.0));

            double endTol = Tolerance(origin, elapsed);
            bool changed = false;
            // 1. Expiries and starts, in the order of §9.3 rule 4.
            for (;;)
            {
                var due = new List<Running>();
                foreach (var x in runs)
                    if (!x.Ended && !double.IsPositiveInfinity(x.End) && x.End <= elapsed + endTol) due.Add(x);
                if (due.Count == 0) break;
                double t = double.PositiveInfinity;
                foreach (var x in due) if (x.End < t) t = x.End;
                double tol = Tolerance(origin, t);
                foreach (var x in due)
                {
                    if (Math.Abs(x.End - t) > tol) continue;
                    x.Ended = true;
                    changed = true;
                    var s = x.Slot.Snapshot;
                    x.Slot.Removed = true;
                    // Dropped with its GrantHandles: those grants are gone (§9.8); its handle leaves every membership.
                    foreach (var m in s.Regions) m.AppliedEffects?.RemoveAll(h => h == x.Slot.Record.Handle);
                    var next = FirstWaiting(slots[s], x.Slot.Record.Effect);
                    if (next == null) continue;
                    // The hand-over (§9.6): it starts at x.End, behind every record that runs in its snapshot.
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
                    var y = NewRun(next, x.End);
                    y.Started = true;
                    runs.Add(y);
                }
            }

            // 2. The executions of the gap, one entry per instance, and the timers of the records that remain.
            foreach (var x in runs)
            {
                var record = x.Slot.Record;
                double stop = x.Ended ? x.End : elapsed;
                // Live play compares each execution with the instant it is processed in: the instance's end, or the
                // gap's end.
                double tol = Tolerance(origin, stop);
                var effect = record.Effect;
                if (effect.IsPeriodic)
                {
                    double period = effect.Period.Period;
                    double phase = record.PeriodElapsed;
                    bool onApplication = x.Started && effect.Period.ExecuteOnApplication;
                    // Due times come from the schedule and are compared as instants: x.Start + k * period - phase.
                    // The estimate counts the tolerance too: a clock term that swamps the period would otherwise leave
                    // the correction below with no end.
                    double estimate = Math.Max(0.0, Math.Floor((stop + tol - x.Start + phase) / period) - 1.0);
                    // MissedExecutions.Count is a long: a gap of more executions than it holds is refused.
                    if (estimate >= MaxCount)
                        throw TooManyExecutions(elapsed);
                    long n = (long)estimate;
                    // Each correction is bounded: a few steps from the estimate, never past MaxCount.
                    for (int steps = 0; n > 0 && !(x.Start + n * period - phase <= stop + tol); steps++)
                    {
                        if (steps >= MaxCorrection) throw TooManyExecutions(elapsed);
                        n--;
                    }
                    for (int steps = 0; x.Start + (n + 1) * period - phase <= stop + tol; steps++)
                    {
                        if (steps >= MaxCorrection || n + 1 >= (long)MaxCount) throw TooManyExecutions(elapsed);
                        n++;
                    }
                    long count = n + (onApplication ? 1 : 0);
                    if (count > 0)
                        missed.Add(new MissedExecutions
                        {
                            Owner = x.Slot.Snapshot.OwnerActorId,
                            Record = x.Slot.Saved,
                            Period = period,
                            Count = count,
                            OnApplication = onApplication,
                            FirstAt = onApplication ? x.Start : x.Start + period - phase,
                        });
                    if (!x.Ended)
                    {
                        double last = x.Start + n * period - phase;
                        record.PeriodElapsed = Math.Abs(last - elapsed) <= tol ? 0.0 : Math.Max(0.0, elapsed - last);
                    }
                }
                if (!x.Ended && record.HasDuration)
                {
                    double remaining = x.End - elapsed;
                    // §14.3.3: an expiry in the same instant as one of the instance's executions is written as exactly
                    // that execution's offset; only RemainingDuration moves.
                    if (effect.IsPeriodic)
                    {
                        double period = effect.Period.Period;
                        double toNext = period - record.PeriodElapsed;
                        double k = Math.Round((remaining - toNext) / period);
                        if (k >= 0 && Math.Abs(toNext + k * period - remaining) <= Tolerance(origin, x.End))
                            remaining = toNext + k * period;
                    }
                    record.RemainingDuration = remaining;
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

        // The steps a count may move from its estimate: rounding moves it by a few, even where the period is near the
        // clock term; far more means the comparison no longer resolves the period, and the advance is refused.
        private const int MaxCorrection = 1 << 20;

        private static ArgumentOutOfRangeException TooManyExecutions(double elapsed) =>
            new ArgumentOutOfRangeException("elapsed", elapsed, $"An offline advance lists at most {MaxCount} executions of one instance (§14.5).");

        private static Running NewRun(Slot slot, double start)
        {
            var r = slot.Record;
            return new Running
            {
                Slot = slot,
                Start = start,
                End = r.HasDuration ? start + r.RemainingDuration : double.PositiveInfinity,
            };
        }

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
