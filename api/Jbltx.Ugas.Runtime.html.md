# <a id="Jbltx_Ugas_Runtime"></a> Namespace Jbltx.Ugas.Runtime

### Classes

 [ActivationAttempt](Jbltx.Ugas.Runtime.ActivationAttempt.md)

One activation request under an immutable attempt ID (§8.8.1), distinct from the ability's grant.
The controller owns it; callers only read it.

 [ActivationStream](Jbltx.Ugas.Runtime.ActivationStream.md)

The activation stream of one attempt that commits (§9.5 rule 3): the stream of its <code>PredictionKey</code>
(<code>Seed</code>, <code>Sub</code>), or, for an attempt with none, of a derived seed its controller stream gave at the start
of Commit, with Sub 0. Every application its Commit or its tasks make takes its seed from this stream, in the
order they are made. It gives derived seeds and nothing else, and it ends with the attempt.

 [ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md)

A live instance of a non-Instant [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md) applied to a
controller (SPEC §9, §14). These records are pooled by [GameplayEffectsSystem](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md)
(reset and reused) to avoid per-application GC allocations on the hot path.

 [ChannelTable](Jbltx.Ugas.Runtime.ChannelTable.md)

Interns modifier-channel names to dense int ids for the [AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md).
The kernel addresses channels by index into a scratch buffer, so channel ids are kept compact
(0..Count-1) and the controller can size one reusable scratch buffer of length [Count](Jbltx.Ugas.Runtime.ChannelTable.md#Jbltx_Ugas_Runtime_ChannelTable_Count).

 [ExecutionContext](Jbltx.Ugas.Runtime.ExecutionContext.md)

The inputs an [IExecutionCalculation](Jbltx.Ugas.Runtime.IExecutionCalculation.md) reads and the surface it writes through (SPEC
§9.6/§9.9). Carries the source (instigator) and target runtimes, the effect level, and the
deterministic [Rng](Jbltx.Ugas.Runtime.ExecutionContext.md#Jbltx_Ugas_Runtime_ExecutionContext_Rng) (§9/§13.8.1) — draws advance its monotonic index within this
execution, so a predicted calc and its server replay agree.

 [GameplayAbility](Jbltx.Ugas.Runtime.GameplayAbility.md)

A live gameplay ability and its §8 lifecycle state machine, re-homed onto the Unity-native
runtime. Drives NotGranted → Granted → Activating → Active → Ending → Granted, with
Activating → Granted on validation failure. Activation-tag checks use interned handles
resolved once at grant time. Cost and cooldown are applied as GameplayEffects; the ability's
tasks run as a §10.7 sequence on the effects timeline.

 [GameplayEffectsSystem](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md)

Manages a controller's gameplay effects (SPEC §9). Instant effects mutate base values
immediately; HasDuration / Infinite effects are tracked as pooled
[ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md) records and advanced over time. Re-homes the validated
Instant/periodic/expiry logic onto Unity-native types.

 [MagnitudeCalculationContext](Jbltx.Ugas.Runtime.MagnitudeCalculationContext.md)

Read-only inputs an [IMagnitudeCalculation](Jbltx.Ugas.Runtime.IMagnitudeCalculation.md) reads (SPEC §9.4.2). No write surface.

 [RuntimeAttribute](Jbltx.Ugas.Runtime.RuntimeAttribute.md)

A live attribute instance implementing the dual-value Base/Current pattern (SPEC §5).
[BaseValue](Jbltx.Ugas.Runtime.RuntimeAttribute.md#Jbltx_Ugas_Runtime_RuntimeAttribute_BaseValue) is permanent (changed by Instant effects, persisted);
[CurrentValue](Jbltx.Ugas.Runtime.RuntimeAttribute.md#Jbltx_Ugas_Runtime_RuntimeAttribute_CurrentValue) is derived by the aggregation kernel from the base value plus all
active modifiers and is not persisted.

 [RuntimeAttributeSet](Jbltx.Ugas.Runtime.RuntimeAttributeSet.md)

A live attribute-set instance (SPEC §6): a named collection of [RuntimeAttribute](Jbltx.Ugas.Runtime.RuntimeAttribute.md)
created from an [AttributeSetDefinition](Jbltx.Ugas.Definitions.AttributeSetDefinition.md). Stores the attributes and resolves clamp
bounds (including bounds that reference another attribute's current value, e.g. Health →
MaxHealth). The actual aggregation is driven by [UgasController](Jbltx.Ugas.Runtime.UgasController.md) via the shared
kernel.

 [SnapshotRefusedException](Jbltx.Ugas.Runtime.SnapshotRefusedException.md)

Thrown when a load of a snapshot is refused (SPEC §14.4.1). [Reason](Jbltx.Ugas.Runtime.SnapshotRefusedException.md#Jbltx_Ugas_Runtime_SnapshotRefusedException_Reason) is the §14.4.1 reason
(<code>malformed</code>, <code>content-mismatch</code>, ...). A refused load changes nothing.

 [UgasActivationException](Jbltx.Ugas.Runtime.UgasActivationException.md)

Thrown by [BeginActivation(string, AbilitySpecHandle, double?, IReadOnlyDictionary<string, float>)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_BeginActivation_System_String_Jbltx_Ugas_Runtime_AbilitySpecHandle_System_Nullable_System_Double__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__); the controller is left unchanged.

 [UgasBackend](Jbltx.Ugas.Runtime.UgasBackend.md)

Reports the active aggregation backend. The DOTS path is selected automatically when the
package is compiled with <code>com.unity.entities</code> present (which defines <code>UGAS_DOTS</code>);
otherwise the managed path is used. Both call the same [AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md),
so behaviour is identical — only performance differs.

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

The reference Gameplay Controller (SPEC §4) as a Unity [MonoBehaviour](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour): the
authoritative container wiring the four pillars. It owns runtime attribute sets, the owned-tag
container, granted abilities, and the effects system, and ticks them from <code>Update</code>.

 [UgasDependencyException](Jbltx.Ugas.Runtime.UgasDependencyException.md)

Thrown when an attribute set's declared dependencies are not satisfied (SPEC §6).

 [UgasException](Jbltx.Ugas.Runtime.UgasException.md)

Base type for exceptions raised by the UGAS runtime.

 [UgasSpec](Jbltx.Ugas.Runtime.UgasSpec.md)

The UGAS specification this package implements.

 [UgasWorld](Jbltx.Ugas.Runtime.UgasWorld.md)

The tick-time clock shared by controllers that can affect one another (SPEC §9.3 rule 4, §10.7 rule 8).
At one instant it processes the events of every member together: the calls made from outside first,
then the waits due at it in the order they began waiting, each followed by its tasks, then the periodic
executions of every member in the order their instances became active, then the expiries in that order.
The order in which the controllers were created or added plays no part.

### Structs

 [AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)

Identifies one grant of an ability on a controller (SPEC §4.5, §8.1 <code>AbilitySpec.Handle</code>).
Handles come from the controller's grant sequence: they increase in grant order and are never
reissued, so a stale handle never names a later grant. The exception is a restore (§14.4): it puts
the controller back on its save's timeline, so handles issued after the capture are dropped and may
be issued again. Two grants of the same ability are two
grants with two handles. The default value is invalid.

 [ActivationSeed](Jbltx.Ugas.Runtime.ActivationSeed.md)

A <code>PredictionKey</code>'s seed and stream selector (§9.5.1, §13.8.1) given to an activation: its activation stream
is the stream of ([Seed](Jbltx.Ugas.Runtime.ActivationSeed.md#Jbltx_Ugas_Runtime_ActivationSeed_Seed), [Sub](Jbltx.Ugas.Runtime.ActivationSeed.md#Jbltx_Ugas_Runtime_ActivationSeed_Sub)).

 [AreaApplicationResult](Jbltx.Ugas.Runtime.AreaApplicationResult.md)

The result of an area application (SPEC §4.5 <code>ApplyGameplayEffectInArea</code>, §17.3): whether it was made and,
when it was, its targets in order, each with the instance its application returned (null when that application
failed or left no instance, as an Instant one does).

 [AttributeCapture](Jbltx.Ugas.Runtime.AttributeCapture.md)

§9.5 <code>AttributeCapture</code>: one attribute an Execution Calculation captures, and when.

 [EffectEvent](Jbltx.Ugas.Runtime.EffectEvent.md)

One effect event. [DueTime](Jbltx.Ugas.Runtime.EffectEvent.md#Jbltx_Ugas_Runtime_EffectEvent_DueTime) is when the event was due on the effects system's clock
(§9.3 rule 1: the schedule runs from the activation time), not the time of the tick that
processed it.

### Interfaces

 [IExecutionCalculation](Jbltx.Ugas.Runtime.IExecutionCalculation.md)

The stateful/branching math seam for effects (SPEC §9.6): an <code>ExecCalc_*</code> that reads source
and target attributes and applies a computed result, for logic a static modifier can't express —
damage mitigation, conditional bonuses, random rolls. Registered by name on a controller and
invoked when an effect that names it executes.

 [IMagnitudeCalculation](Jbltx.Ugas.Runtime.IMagnitudeCalculation.md)

A Modifier Magnitude Calculator (MMC — SPEC §9.4.2 <code>CustomCalculation</code>): computes a single
modifier magnitude from source/target attributes, the effect level, and SetByCaller data. Named by
a magnitude's <code>CalculatorClass</code> and registered on a controller via
[RegisterMagnitudeCalculation(string, IMagnitudeCalculation)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_RegisterMagnitudeCalculation_System_String_Jbltx_Ugas_Runtime_IMagnitudeCalculation_).

 [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

The runtime surface that the Effects and Abilities systems use to act on their owning
controller, decoupling those systems from the concrete [UgasController](Jbltx.Ugas.Runtime.UgasController.md)
MonoBehaviour.

### Enums

 [ActivationError](Jbltx.Ugas.Runtime.ActivationError.md)

Why [BeginActivation(string, AbilitySpecHandle, double?, IReadOnlyDictionary<string, float>)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_BeginActivation_System_String_Jbltx_Ugas_Runtime_AbilitySpecHandle_System_Nullable_System_Double__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__) refused a request.

 [ActivationEvent](Jbltx.Ugas.Runtime.ActivationEvent.md)

What [OnActivationAttempt](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_OnActivationAttempt) reports.

 [ActivationOutcome](Jbltx.Ugas.Runtime.ActivationOutcome.md)

The terminal outcome of an activation request (§8.8.2). Set exactly once.

 [ActivationPhase](Jbltx.Ugas.Runtime.ActivationPhase.md)

Where an activation attempt is in its §8.8 life.

 [CaptureTime](Jbltx.Ugas.Runtime.CaptureTime.md)

§9.5 <code>CaptureTime</code>: when a capture reads its attribute.

 [EffectEventKind](Jbltx.Ugas.Runtime.EffectEventKind.md)

What happened to a gameplay effect (SPEC §9.1, §9.3, §9.6).

 [UgasBackendKind](Jbltx.Ugas.Runtime.UgasBackendKind.md)

Which aggregation backend is compiled into this build.
