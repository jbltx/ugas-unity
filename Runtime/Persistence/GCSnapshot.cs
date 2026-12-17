using System.Collections.Generic;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Runtime;

namespace Jbltx.Ugas.Persistence
{
    /// <summary>
    /// A snapshot of a controller's persistable state (SPEC §14.2): attribute base values, active
    /// (non-Instant) effects, and directly-granted abilities. Current values and owned tags are
    /// <i>derived</i> — recomputed on restore from the base values + re-applied effects — and are never
    /// the authoritative snapshot state (§14.2).
    /// </summary>
    /// <remarks>
    /// This reference snapshot holds live <see cref="GameplayEffectDefinition"/> /
    /// <see cref="GameplayAbilityDefinition"/> references for in-memory round-trips (save/load within a
    /// session, reconnection, replay). Disk serialization — writing effect/ability <i>class names</i>
    /// and resolving them through registries on load — is a follow-up that reuses
    /// <c>UgasController.ResolveEffect</c>.
    /// </remarks>
    public sealed class GCSnapshot
    {
        /// <summary>The snapshot format this runtime writes.</summary>
        public const int CurrentVersion = 2;

        /// <summary>
        /// Monotonic snapshot version for forward-compatibility checks (§14.2). Version 2 stores each
        /// effect's schedule in absolute time on <see cref="EffectsClock"/>; version 1 stored timer
        /// accumulators and is migrated on restore. A version above <see cref="CurrentVersion"/> is rejected.
        /// </summary>
        public int Version = CurrentVersion;

        /// <summary>The effects clock (<c>GameplayEffectsSystem.Now</c>) at capture (v2).</summary>
        public double EffectsClock;

        /// <summary>The snapshotted controller's identity.</summary>
        public string OwnerActorId;

        /// <summary>Game/wall-clock time at capture; the reference point for offline advancement (§14.5).</summary>
        public double CaptureTimestamp;

        public readonly List<AttributeState> Attributes = new List<AttributeState>();
        public readonly List<ActiveEffectRecord> ActiveEffects = new List<ActiveEffectRecord>();
        public readonly List<AbilityGrant> GrantedAbilities = new List<AbilityGrant>();

        /// <summary>
        /// Tags owned by the controller that are NOT contributed by an active effect's <c>GrantedTags</c>
        /// (SPEC §14.2 / §7): loose/directly-granted tags — lifecycle (<c>State.Alive</c>), class, faction,
        /// quest flags, etc. Effect-granted tags are re-derived on restore from the re-applied effects, so
        /// they are deliberately excluded here to avoid double-granting a ref-counted tag.
        /// </summary>
        public readonly List<string> OwnedTags = new List<string>();
    }

    /// <summary>A restored attribute's authoritative base value (§14.2).</summary>
    public struct AttributeState
    {
        public string Set;
        public string Name;
        public float BaseValue;
    }

    /// <summary>
    /// A non-Instant active effect's resumable state (SPEC §14.3). Instant effects leave no active
    /// state — they are captured implicitly through the attribute base values.
    /// </summary>
    public struct ActiveEffectRecord
    {
        public GameplayEffectDefinition Effect;
        public int Level;
        public bool HasDuration;

        /// <summary>v2: when the instance expires, on the snapshot's effects clock (§14.3.1).</summary>
        public double ExpiresAt;

        /// <summary>v2: when the next periodic execution is due, on the snapshot's effects clock (§14.3.3).</summary>
        public double NextExecutionAt;

        /// <summary>v2: when the instance's schedule started, on the snapshot's effects clock (§9.3 rule 1).</summary>
        public double ActivatedAt;

        /// <summary>v2: scheduled periodic executions performed so far (excludes ExecuteOnApplication).</summary>
        public int ScheduledExecutions;

        /// <summary>v2: the duration resolved at application (widened), in tick-time units.</summary>
        public double Duration;

        /// <summary>
        /// v2: the expiry's relation to the schedule, decided on the capturing clock
        /// (<c>GameplayEffectsSystem.ExpiryAnchorAt</c>): 0 keeps the offset from capture, -1 means due
        /// at capture, -2 means activation + Duration, n &gt;= 1 means execution boundary n.
        /// </summary>
        public int ExpiryAnchor;

        /// <summary>v1 only: seconds of effect time remaining at capture. Migrated on restore.</summary>
        public float RemainingDuration;

        /// <summary>v1 only: seconds since the last periodic execution. Migrated on restore.</summary>
        public float PeriodElapsed;

        /// <summary>Total periodic executions fired so far (§14.3.3).</summary>
        public int ExecutionCount;

        /// <summary>
        /// v2: how many applications the instance stands for (§9.6 InstanceCount, §14.3.4). Modifiers and
        /// granted tags are present once regardless. A value below 1 restores as 1.
        /// </summary>
        public int InstanceCount;

        /// <summary>
        /// v1 only: the old stack count. Migrated on restore into <see cref="InstanceCount"/>; modifiers then
        /// count once, so a v1 snapshot with merged stacks restores to different (now correct) values.
        /// </summary>
        public int Stacks;

        /// <summary>
        /// The effect's instigator id (§14.3.2 provenance) and its live source runtime, so a source-scaled
        /// magnitude (§9.4.2) re-derives against the original instigator on restore instead of falling back
        /// to the restoring controller. <see cref="Source"/> is the in-memory live reference (this snapshot
        /// holds live definition references); disk serialization would resolve <see cref="InstigatorId"/>.
        /// </summary>
        public int InstigatorId;
        public IUgasRuntime Source;

        /// <summary>Per-application SetByCaller magnitudes (§9.4.2), so a durational SetByCaller effect resolves
        /// to the same values after restore instead of falling back to the static magnitude.</summary>
        public IReadOnlyDictionary<string, float> SetByCaller;
    }

    /// <summary>A granted ability not sourced from an active effect (§14.2).</summary>
    public struct AbilityGrant
    {
        public GameplayAbilityDefinition Ability;
        public int Level;
    }
}
