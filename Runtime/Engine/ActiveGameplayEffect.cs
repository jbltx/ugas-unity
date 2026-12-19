using System.Collections.Generic;
using Jbltx.Ugas.Definitions;

namespace Jbltx.Ugas.Runtime
{
    /// <summary>
    /// A live instance of a non-Instant <see cref="GameplayEffectDefinition"/> applied to a
    /// controller (SPEC §9, §14). These records are pooled by <see cref="GameplayEffectsSystem"/>
    /// (reset and reused) to avoid per-application GC allocations on the hot path.
    /// </summary>
    public sealed class ActiveGameplayEffect
    {
        public int Handle;
        public GameplayEffectDefinition Definition;

        // This instance's identity within its controller, issued when the record is taken from the pool and never
        // reused (0 once it is pooled). Unlike Handle it does not change when a restore moves the instance to
        // another handle (§14.4 step 2), so a holder that must find the instance later (a region) keeps this.
        internal long Serial;

        // Whether this instance's looping cues (§12) have started under its handle: false until its activation (or a
        // restore's StartRestoredCues) raises their Add, so a handle move before then moves no cue.
        internal bool CuesStarted;

        /// <summary>
        /// When this instance became active, as a position in its <see cref="UgasWorld"/>'s activation order
        /// (§9.3 rule 4): at one instant the executions, then the expiries, of every controller in the world are
        /// processed in ascending order of this value. 0 while the instance waits in a RunInSequence queue.
        /// </summary>
        public long ActivationOrder;
        public int Level = 1;

        public bool HasDuration;

        // Absolute schedule on the effects clock (§9.3 rule 1: the schedule runs from activation).
        /// <summary>When this instance became active (or, after a v1 snapshot migration, its schedule anchor).</summary>
        public double ActivatedAt;
        /// <summary>When a HasDuration instance ends; +Infinity for Infinite or not-yet-active (queued) instances.</summary>
        public double ExpiresAt = double.PositiveInfinity;
        /// <summary>The period in tick-time units, 0 when not periodic.</summary>
        public double Period;
        /// <summary>Scheduled periodic executions performed so far (excludes ExecuteOnApplication).</summary>
        public int ScheduledExecutions;
        /// <summary>The duration resolved at application, used when a queued instance starts.</summary>
        public double Duration;
        /// <summary>
        /// When a restored instance's first scheduled execution is due (§14.3.3); NaN when the schedule
        /// runs from <see cref="ActivatedAt"/>. Execution j is then due at FirstExecutionAt + (j − 1) × Period.
        /// </summary>
        public double FirstExecutionAt = double.NaN;

        /// <summary>When the next scheduled periodic execution is due; +Infinity when not periodic.</summary>
        public double NextExecutionAt
        {
            get
            {
                if (!(Period > 0)) return double.PositiveInfinity;
                return double.IsNaN(FirstExecutionAt)
                    ? ActivatedAt + (ScheduledExecutions + 1) * Period
                    : FirstExecutionAt + ScheduledExecutions * Period;
            }
        }

        /// <summary>Time left at <paramref name="now"/> (HasDuration); negative means Infinite/none.</summary>
        public double RemainingAt(double now) => HasDuration ? ExpiresAt - now : -1.0;

        /// <summary>Time since the last periodic execution (or activation) at <paramref name="now"/>.</summary>
        public double PeriodElapsedAt(double now) => Period > 0 ? Period - (NextExecutionAt - now) : 0.0;

        /// <summary>
        /// How many applications this instance stands for (§9.6): 1, plus one per RunInMerge re-application
        /// folded into it. Informational only: modifiers and granted tags stay present once, whatever the count.
        /// </summary>
        public int InstanceCount = 1;
        public int ExecutionCount;
        public int InstigatorId = -1;

        /// <summary>The source/instigator, for resolving Source-scaled magnitudes (§9.4.2/§9.9). Null = self.</summary>
        public IUgasRuntime Source;

        /// <summary>Per-application SetByCaller magnitudes (§9.4.2), keyed by DataTag; set at ApplyEffect time. Null = none.</summary>
        public IReadOnlyDictionary<string, float> SetByCaller;

        /// <summary>
        /// Magnitudes captured at application, by modifier index (§9.4.2): a <c>Snapshot</c> AttributeBased
        /// magnitude, or a live one frozen when its source GC was destroyed. NaN = live. Null = none captured.
        /// </summary>
        public float[] Captured;

        /// <summary>
        /// §14.3.2: the values of the instigator's attributes this instance reads by a late <c>Source</c> read, kept
        /// when that instigator (another GC) was destroyed, so a later capture can still write them. Null = none kept.
        /// </summary>
        internal IReadOnlyDictionary<string, float> KeptSourceValues;

        /// <summary>
        /// Restored from a snapshot that carried no captured magnitudes: its Snapshot magnitudes are taken
        /// when the restore ends, and until then they contribute nothing (§9.4.2, §14.3).
        /// </summary>
        public bool PendingCapture;

        /// <summary>The captured magnitude of modifier <paramref name="index"/>, if it has one.</summary>
        public bool TryGetCaptured(int index, out float value)
        {
            value = Captured != null && index < Captured.Length ? Captured[index] : float.NaN;
            return !float.IsNaN(value);
        }

        /// <summary>Captures <paramref name="value"/> as modifier <paramref name="index"/>'s magnitude.</summary>
        public void Capture(int index, int modifierCount, float value)
        {
            if (Captured == null)
            {
                Captured = new float[modifierCount];
                for (int i = 0; i < Captured.Length; i++) Captured[i] = float.NaN;
            }
            Captured[index] = value;
        }

        /// <summary>
        /// How many of this instance's applications (§9.6: its creation plus every merge) a §17.4 region made.
        /// An instance only regions refer to is derived from occupancy and, like runtime-generated effects
        /// (§9.7), is neither serialized nor cleared by a restore (§14.4 step 4). An instance that an
        /// independent application also refers to (a RunInMerge merge either way) is persisted state.
        /// </summary>
        internal int RegionApplications;

        // §9.8: the handles of the grants this instance holds, in declaration order (refused entries skipped).
        // Empty while it waits in a RunInSequence queue and once it has ended.
        internal readonly List<AbilitySpecHandle> HeldGrants = new List<AbilitySpecHandle>();

        /// <summary>The grants this running instance holds (§9.8), in declaration order; empty when it holds none.</summary>
        public IReadOnlyList<AbilitySpecHandle> GrantHandles => HeldGrants;

        /// <summary>Whether every application of this instance was a region's.</summary>
        internal bool RegionApplied => RegionApplications > 0 && RegionApplications >= InstanceCount;

        /// <summary>Whether this instance is derived state that a §14 snapshot leaves out.</summary>
        internal bool IsDerived => RegionApplied || (Definition != null && Definition.IsGenerated);

        public bool IsInfinite => Definition != null && Definition.DurationPolicy == DurationPolicy.Infinite;
        public bool IsPeriodic => Definition != null && Definition.IsPeriodic;

        /// <summary>Resets the record for reuse from the pool.</summary>
        public void Reset()
        {
            Handle = 0;
            Serial = 0;
            CuesStarted = false;
            Definition = null;
            ActivationOrder = 0;
            Level = 1;
            HasDuration = false;
            ActivatedAt = 0;
            ExpiresAt = double.PositiveInfinity;
            Period = 0;
            ScheduledExecutions = 0;
            Duration = 0;
            FirstExecutionAt = double.NaN;
            InstanceCount = 1;
            ExecutionCount = 0;
            InstigatorId = -1;
            Source = null;
            SetByCaller = null;
            Captured = null;
            KeptSourceValues = null;
            PendingCapture = false;
            RegionApplications = 0;
            HeldGrants.Clear();
        }
    }
}
