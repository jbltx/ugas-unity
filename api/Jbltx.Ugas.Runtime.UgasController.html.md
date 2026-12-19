# <a id="Jbltx_Ugas_Runtime_UgasController"></a> Class UgasController

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

The reference Gameplay Controller (SPEC §4) as a Unity [MonoBehaviour](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour): the
authoritative container wiring the four pillars. It owns runtime attribute sets, the owned-tag
container, granted abilities, and the effects system, and ticks them from <code>Update</code>.

```csharp
[AddComponentMenu("UGAS/UGAS Controller")]
[DisallowMultipleComponent]
public sealed class UgasController : MonoBehaviour, IUgasRuntime
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[Component](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/component) ← 
[Behaviour](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/behaviour) ← 
[MonoBehaviour](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/monobehaviour) ← 
[UgasController](Jbltx.Ugas.Runtime.UgasController.md)

#### Implements

[IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

## Remarks

<p>Aggregation uses the shared [AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md) over reusable buffers, so the
per-frame recompute is allocation-free on the managed path. When the package is compiled with
<code>com.unity.entities</code> present, a DOTS-accelerated provider can take over batched
evaluation (see <code>Jbltx.Ugas.Dots</code>); behaviour is identical, the path is faster.</p>
<p>Assign a [GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md) in the inspector (authored or imported
from a spec pack) and the controller bootstraps itself in <code>Awake</code>.</p>

## Properties

### <a id="Jbltx_Ugas_Runtime_UgasController_ActivationAttempts"></a> ActivationAttempts

Every attempt ID this controller knows, in start order.

```csharp
public IReadOnlyList<ActivationAttempt> ActivationAttempts { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[ActivationAttempt](Jbltx.Ugas.Runtime.ActivationAttempt.md)\>

### <a id="Jbltx_Ugas_Runtime_UgasController_ActivationCommitHook"></a> ActivationCommitHook

The adapter's commit step (§8.8.3), for instance an idempotent remote reserve/commit keyed by the
attempt ID. Called inside the commit transaction after the recheck and before any mutation; returning
false fails the commit, which rejects the attempt with nothing spent.

```csharp
public Func<ActivationAttempt, bool> ActivationCommitHook { get; set; }
```

#### Property Value

 [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[ActivationAttempt](Jbltx.Ugas.Runtime.ActivationAttempt.md), [bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="Jbltx_Ugas_Runtime_UgasController_AttributeSets"></a> AttributeSets

```csharp
public IReadOnlyDictionary<string, RuntimeAttributeSet> AttributeSets { get; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [RuntimeAttributeSet](Jbltx.Ugas.Runtime.RuntimeAttributeSet.md)\>

### <a id="Jbltx_Ugas_Runtime_UgasController_CreationOrder"></a> CreationOrder

Creation order of this controller in the process: a strictly increasing number taken when the component
is constructed. Spatial queries break distance ties by it (nearest-first, earliest created first).

```csharp
public long CreationOrder { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Runtime_UgasController_DefaultActivationTimeoutMs"></a> DefaultActivationTimeoutMs

The documented default for an omitted timeout (§8.8.1): 5000 ms. Must be finite and positive.

```csharp
public double DefaultActivationTimeoutMs { get; set; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_UgasController_Effects"></a> Effects

The effects system; created on first access, so EditMode callers can subscribe before Awake.

```csharp
public GameplayEffectsSystem Effects { get; }
```

#### Property Value

 [GameplayEffectsSystem](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_InputState"></a> InputState

The current input-action state for latent input tasks (§10.3 WaitInputRelease). Auto-wired by
[UgasInputSystem](Jbltx.Ugas.Input.UgasInputSystem.md) on construction (from the router's owner); may be
set directly by the engine binding. Null when no input stack is attached — such tasks then
complete immediately rather than hanging.

```csharp
public IInputStateSource InputState { get; set; }
```

#### Property Value

 [IInputStateSource](Jbltx.Ugas.Input.IInputStateSource.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_MaxActivationRequests"></a> MaxActivationRequests

How many attempt IDs this controller can know (default 64). Every new ID counts, whatever its outcome,
until [ForgetEndedActivationAttempts()](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_ForgetEndedActivationAttempts); a retransmission adds nothing.

```csharp
public int MaxActivationRequests { get; set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_UgasController_MonotonicClock"></a> MonotonicClock

The monotonic clock (milliseconds) that activation deadlines are measured on (§8.8.1). Elapsed
real time, unaffected by pause or time scale. Defaults to a stopwatch started on first use;
assign one to drive deadlines from a server clock or a test.

```csharp
public Func<double> MonotonicClock { get; set; }
```

#### Property Value

 [Func](https://learn.microsoft.com/dotnet/api/system.func-1)<[double](https://learn.microsoft.com/dotnet/api/system.double)\>

### <a id="Jbltx_Ugas_Runtime_UgasController_MonotonicMillis"></a> MonotonicMillis

Milliseconds on [MonotonicClock](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_MonotonicClock).

```csharp
public double MonotonicMillis { get; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_UgasController_OwnedTags"></a> OwnedTags

The owned-tag container (interned handles).

```csharp
public GameplayTagContainer OwnedTags { get; }
```

#### Property Value

 [GameplayTagContainer](Jbltx.Ugas.Tags.GameplayTagContainer.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_RandomSeed"></a> RandomSeed

Base seed for this controller's deterministic execution RNG (§13.8.1). Set it for reproducible
prediction/tests; when 0 (the default) the process-local instance id is used.

```csharp
public ulong RandomSeed { get; set; }
```

#### Property Value

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

### <a id="Jbltx_Ugas_Runtime_UgasController_SpatialProvider"></a> SpatialProvider

The spatial index this controller queries for area/perception gameplay (§17.2). Set by the
engine binding (e.g. from a [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md)); ability tasks
that resolve actors in a radius read it from their instigator.

```csharp
public ISpatialQueryProvider SpatialProvider { get; set; }
```

#### Property Value

 [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_TagRegistry"></a> TagRegistry

```csharp
public GameplayTagRegistryRuntime TagRegistry { get; }
```

#### Property Value

 [GameplayTagRegistryRuntime](Jbltx.Ugas.Tags.GameplayTagRegistryRuntime.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_Team"></a> Team

This controller's team (§17.2), or null for none. It comes from the configuration's <code>Team</code> (§4.6),
replaced by a scene placement's <code>Team</code> (§18.2) or by the creating code through
[Bootstrap(GameplayControllerConfig, string)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_Bootstrap_Jbltx_Ugas_Definitions_GameplayControllerConfig_System_String_). Fixed for the controller's lifetime: no
effect changes it and it is not part of a snapshot (§14.2).

```csharp
public string Team { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_UgasController_TeamModel"></a> TeamModel

The team model that answers Allied, Hostile and Neutral for this controller's queries (§17.2). Null uses
[DefaultTeamModel](Jbltx.Ugas.Spatial.DefaultTeamModel.md). This is the §15.5 seam a title replaces when its
relations are not a partition into teams; data that relies on a replaced model is not portable.

```csharp
public ITeamModel TeamModel { get; set; }
```

#### Property Value

 [ITeamModel](Jbltx.Ugas.Spatial.ITeamModel.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_World"></a> World

The world whose clock this controller runs on (§9.3 rule 4). A controller starts in a world of its
own; [Add(UgasController)](Jbltx.Ugas.Runtime.UgasWorld.md#Jbltx_Ugas_Runtime_UgasWorld_Add_Jbltx_Ugas_Runtime_UgasController_) puts controllers that can affect each other in one.

```csharp
public UgasWorld World { get; }
```

#### Property Value

 [UgasWorld](Jbltx.Ugas.Runtime.UgasWorld.md)

## Methods

### <a id="Jbltx_Ugas_Runtime_UgasController_AddToBaseValue_System_String_System_Single_"></a> AddToBaseValue\(string, float\)

Adds <code class="paramref">delta</code> to the named attribute's base value (Instant effects).

```csharp
public void AddToBaseValue(string attributeName, float delta)
```

#### Parameters

`attributeName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`delta` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_UgasController_ApplyAreaEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_UnityEngine_Vector3_Jbltx_Ugas_Spatial_ISpatialQueryProvider_System_Int32_"></a> ApplyAreaEffect\(GameplayEffectDefinition, Vector3, ISpatialQueryProvider, int\)

Applies <code class="paramref">effect</code> over an area (SPEC §17.3): resolves the target set with a
single §17.2 query about <code class="paramref">origin</code> at call time (a snapshot), then applies
the effect to each matched controller — each honoring its own §9.6 execution policy exactly
as a single-target application would. Returns the affected set, nearest-first.

```csharp
public IReadOnlyList<UgasController> ApplyAreaEffect(GameplayEffectDefinition effect, Vector3 origin, ISpatialQueryProvider provider, int level = 1)
```

#### Parameters

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`origin` Vector3

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

#### Remarks

The <code class="paramref">provider</code> is the spatial index the caller maintains — the engine
binding owns it, keeping the controller free of global state. The radius resolves through
[ResolveMagnitude(in MagnitudeDefinition, int, IUgasRuntime, IReadOnlyDictionary<string, float>)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_ResolveMagnitude_Jbltx_Ugas_Definitions_MagnitudeDefinition__System_Int32_Jbltx_Ugas_Runtime_IUgasRuntime_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__) against THIS controller (the instigator), so an AttributeBased
radius scales with the caster's stat (§17.3). Tag filters are matched by name against each
candidate's own registry (§7), so they are sound across registries (see SpatialFilter). A Cone area is
swept about this controller's facing (<code>transform.forward</code>) via <code>OverlapCone</code>.

### <a id="Jbltx_Ugas_Runtime_UgasController_ApplyEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_"></a> ApplyEffect\(GameplayEffectDefinition, int\)

Applies a gameplay effect to this controller (e.g. an ability's cost/cooldown).

```csharp
public ActiveGameplayEffect ApplyEffect(GameplayEffectDefinition effect, int level = 1)
```

#### Parameters

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_ApplyEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_Jbltx_Ugas_Runtime_IUgasRuntime_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__"></a> ApplyEffect\(GameplayEffectDefinition, int, IUgasRuntime, IReadOnlyDictionary<string, float\>\)

Applies an effect from a given <code class="paramref">source</code> (the instigator), so Source-scaled
magnitudes (§9.4.2) resolve against it — e.g. damage scaled by the attacker's WeaponDamage.
A null source resolves everything against this controller. <code class="paramref">setByCaller</code> supplies
per-application SetByCaller magnitudes (§9.4.2), keyed by DataTag — e.g. one shared damage effect
whose base value each caller passes in.

```csharp
public ActiveGameplayEffect ApplyEffect(GameplayEffectDefinition effect, int level, IUgasRuntime source, IReadOnlyDictionary<string, float> setByCaller = null)
```

#### Parameters

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`source` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

`setByCaller` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

#### Returns

 [ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_AssignTeam_System_String_"></a> AssignTeam\(string\)

Sets [Team](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_Team) for a controller created outside a configuration or a scene (§17.2: "a team given
by the code that creates a GC"). Allowed once, before [Bootstrap(GameplayControllerConfig)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_Bootstrap_Jbltx_Ugas_Definitions_GameplayControllerConfig_);
the team is fixed after that. An empty string means no team.

```csharp
public void AssignTeam(string team)
```

#### Parameters

`team` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Exceptions

 [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception)

The team is already fixed.

### <a id="Jbltx_Ugas_Runtime_UgasController_BeginActivation_System_String_System_String_System_Nullable_System_Double__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__"></a> BeginActivation\(string, string, double?, IReadOnlyDictionary<string, float\>\)

Starts an asynchronous activation (§8.8.1, §8.8.3) under the immutable <code class="paramref">attemptId</code>.
The synchronous checks (granted, tags, cost, cooldown, another pending or active attempt) run first:
failing any rejects the attempt at once. Otherwise the ability enters PendingConfirmation with a
deadline of now + timeout on [MonotonicClock](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_MonotonicClock), and nothing is committed until
[ResolveActivation(string, bool)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_ResolveActivation_System_String_System_Boolean_). Repeating a known ID with the same payload is a retransmission and
returns the existing attempt unchanged; a different payload throws.
<code class="paramref">setByCaller</code> is part of the payload and feeds the cost magnitudes (§9.4.2).

```csharp
public ActivationAttempt BeginActivation(string attemptId, string abilityName, double? timeoutMs = null, IReadOnlyDictionary<string, float> setByCaller = null)
```

#### Parameters

`attemptId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`abilityName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`timeoutMs` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`setByCaller` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

#### Returns

 [ActivationAttempt](Jbltx.Ugas.Runtime.ActivationAttempt.md)

#### Exceptions

 [UgasActivationException](Jbltx.Ugas.Runtime.UgasActivationException.md)

Invalid timeout, identity reused, or request budget exhausted.

### <a id="Jbltx_Ugas_Runtime_UgasController_Bootstrap_Jbltx_Ugas_Definitions_GameplayControllerConfig_"></a> Bootstrap\(GameplayControllerConfig\)

Bootstraps attribute sets, starting values, granted abilities, and starting tags.

```csharp
public void Bootstrap(GameplayControllerConfig config)
```

#### Parameters

`config` [GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_Bootstrap_Jbltx_Ugas_Definitions_GameplayControllerConfig_System_String_"></a> Bootstrap\(GameplayControllerConfig, string\)

As [Bootstrap(GameplayControllerConfig)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_Bootstrap_Jbltx_Ugas_Definitions_GameplayControllerConfig_), on <code class="paramref">team</code> in place of the
configuration's <code>Team</code> when it is not null (a scene placement's or the creating code's, §17.2).
A team already given with [AssignTeam(string)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_AssignTeam_System_String_) stays.

```csharp
public void Bootstrap(GameplayControllerConfig config, string team)
```

#### Parameters

`config` [GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md)

`team` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_UgasController_Bootstrap_Jbltx_Ugas_Definitions_GameplayControllerConfig_System_String_System_Collections_Generic_IEnumerable_System_Collections_Generic_KeyValuePair_System_String_System_Single___"></a> Bootstrap\(GameplayControllerConfig, string, IEnumerable<KeyValuePair<string, float\>\>\)

As [Bootstrap(GameplayControllerConfig, string)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_Bootstrap_Jbltx_Ugas_Definitions_GameplayControllerConfig_System_String_), with Base Value overrides (a scene
placement's <code>AttributeOverrides</code>, §18.2 rule 3). They replace the configuration's Base Values
once the attribute sets are registered, before any effect (the configuration's <code>OwnedTags</code>
effect and startup effects included) is applied. An initial Base Value is not a write (§5.2).

```csharp
public void Bootstrap(GameplayControllerConfig config, string team, IEnumerable<KeyValuePair<string, float>> baseValueOverrides)
```

#### Parameters

`config` [GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md)

`team` [string](https://learn.microsoft.com/dotnet/api/system.string)

`baseValueOverrides` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[KeyValuePair](https://learn.microsoft.com/dotnet/api/system.collections.generic.keyvaluepair-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>\>

#### Exceptions

 [UgasException](Jbltx.Ugas.Runtime.UgasException.md)

An override names an Attribute this controller does not register
(§18.2 rule 4); checked before anything is initialised, and no Attribute is created.

### <a id="Jbltx_Ugas_Runtime_UgasController_CanAfford_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_"></a> CanAfford\(GameplayEffectDefinition, int\)

The §8.3 cost check: true when applying <code class="paramref">cost</code>'s modifiers to each Base Value,
in authored order and without clamping, leaves every modified attribute at or above its resolved
<code>Min</code> (or 0 when it has none). A null cost is always affordable.

```csharp
public bool CanAfford(GameplayEffectDefinition cost, int level = 1)
```

#### Parameters

`cost` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_UgasController_CanAfford_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__"></a> CanAfford\(GameplayEffectDefinition, int, IReadOnlyDictionary<string, float\>\)

§8.3 cost check with SetByCaller values for the cost's magnitudes (§9.4.2).

```csharp
public bool CanAfford(GameplayEffectDefinition cost, int level, IReadOnlyDictionary<string, float> setByCaller)
```

#### Parameters

`cost` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`setByCaller` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_UgasController_CancelActivation_System_String_"></a> CancelActivation\(string\)

Cancels a pending attempt (Cancelled, nothing to reverse), or ends an active one (§8.6: its cost and
cooldown stay, and its outcome stays Accepted). Ignored for unknown or ended attempts.

```csharp
public void CancelActivation(string attemptId)
```

#### Parameters

`attemptId` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_UgasController_CaptureSnapshot"></a> CaptureSnapshot\(\)

Captures this controller's persistable state (SPEC §14.2): attribute base values, active
(non-Instant) effects with their resumable timers, and directly-granted abilities. Current
values and owned tags are derived and are NOT captured as authoritative state.

```csharp
public GCSnapshot CaptureSnapshot()
```

#### Returns

 [GCSnapshot](Jbltx.Ugas.Persistence.GCSnapshot.md)

#### Remarks

A snapshot is a closed, settled instant (§14.3.1). Capture is refused while any effects operation is
in progress (an application, removal, Tick or CloseInstant, including the subscribers, cue callbacks
and wait continuations it runs before it commits), the same condition under which a positive Tick
throws: mid-operation the state can be unsettled (e.g. a RunInSequence head removed before its
successor starts). Callbacks run from the post-commit event flush may capture.

#### Exceptions

 [UgasException](Jbltx.Ugas.Runtime.UgasException.md)

Called while an effects operation is in progress; nothing is
changed.

### <a id="Jbltx_Ugas_Runtime_UgasController_FindAttribute_System_String_"></a> FindAttribute\(string\)

```csharp
public RuntimeAttribute FindAttribute(string attributeName)
```

#### Parameters

`attributeName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [RuntimeAttribute](Jbltx.Ugas.Runtime.RuntimeAttribute.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_ForgetEndedActivationAttempts"></a> ForgetEndedActivationAttempts\(\)

Drops the identities of ended attempts (a new epoch, §8.8.1), freeing request budget. Their IDs are
then unknown: a late message for one is ignored, and a start with one is a new attempt.

```csharp
public void ForgetEndedActivationAttempts()
```

### <a id="Jbltx_Ugas_Runtime_UgasController_GetAbility_System_String_"></a> GetAbility\(string\)

```csharp
public GameplayAbility GetAbility(string abilityName)
```

#### Parameters

`abilityName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [GameplayAbility](Jbltx.Ugas.Runtime.GameplayAbility.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_GetActivationAttempt_System_String_"></a> GetActivationAttempt\(string\)

The attempt with this ID, or null.

```csharp
public ActivationAttempt GetActivationAttempt(string attemptId)
```

#### Parameters

`attemptId` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [ActivationAttempt](Jbltx.Ugas.Runtime.ActivationAttempt.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_GetBaseValue_System_String_"></a> GetBaseValue\(string\)

```csharp
public float GetBaseValue(string attributeName)
```

#### Parameters

`attributeName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_UgasController_GetCurrentValue_System_String_"></a> GetCurrentValue\(string\)

Reads the named attribute's current (derived) value; 0 if absent.

```csharp
public float GetCurrentValue(string attributeName)
```

#### Parameters

`attributeName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_UgasController_GrantAbility_Jbltx_Ugas_Definitions_GameplayAbilityDefinition_System_Int32_"></a> GrantAbility\(GameplayAbilityDefinition, int\)

```csharp
public GameplayAbility GrantAbility(GameplayAbilityDefinition ability, int level = 1)
```

#### Parameters

`ability` [GameplayAbilityDefinition](Jbltx.Ugas.Definitions.GameplayAbilityDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [GameplayAbility](Jbltx.Ugas.Runtime.GameplayAbility.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_GrantTag_System_String_"></a> GrantTag\(string\)

Grants a tag (by name) for the lifetime of an active effect.

```csharp
public void GrantTag(string tag)
```

#### Parameters

`tag` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_UgasController_MultiplyBaseValue_System_String_System_Single_"></a> MultiplyBaseValue\(string, float\)

Scales the named attribute's base value by <code>(1 + <code class="paramref">magnitude</code>)</code> — the
§5.3 Multiply convention applied to the Base Value by an Instant effect (§5.2). e.g. magnitude
+1.0 doubles the base, -0.25 removes 25%.

```csharp
public void MultiplyBaseValue(string attributeName, float magnitude)
```

#### Parameters

`attributeName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`magnitude` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_UgasController_NextExecutionRandom"></a> NextExecutionRandom\(\)

A fresh deterministic RNG stream for the next execution — a disjoint sub-stream per §13.8.1.
Sub runs through 0..[MaxSub](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_MaxSub) (§9.5.1); once a seed group's Subs are exhausted the
next group takes a new deterministically derived Seed, so no (Seed, Sub) stream is ever reused (§13.8.1).

```csharp
public UgasRandom NextExecutionRandom()
```

#### Returns

 [UgasRandom](Jbltx.Ugas.Prediction.UgasRandom.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_ProcessActivationTimeouts"></a> ProcessActivationTimeouts\(\)

Rejects every pending attempt whose deadline is reached on [MonotonicClock](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_MonotonicClock), in deadline
order then start order. Runs from [Tick(float)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_Tick_System_Single_) and Update; call it after moving a custom clock.

```csharp
public void ProcessActivationTimeouts()
```

### <a id="Jbltx_Ugas_Runtime_UgasController_RecalculateAttributes"></a> RecalculateAttributes\(\)

Recomputes every attribute's current value through the §5 kernel from the active-effect
modifiers. Allocation-free: modifiers for each attribute are gathered into a reused buffer
and aggregated via [AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md).

```csharp
public void RecalculateAttributes()
```

### <a id="Jbltx_Ugas_Runtime_UgasController_RegisterAttributeSet_Jbltx_Ugas_Runtime_RuntimeAttributeSet_"></a> RegisterAttributeSet\(RuntimeAttributeSet\)

```csharp
public void RegisterAttributeSet(RuntimeAttributeSet set)
```

#### Parameters

`set` [RuntimeAttributeSet](Jbltx.Ugas.Runtime.RuntimeAttributeSet.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_RegisterCurve_System_String_System_Func_System_Single_System_Single__"></a> RegisterCurve\(string, Func<float, float\>\)

Registers a named curve table (SPEC §9.4.2): a ScalableFloat magnitude whose <code>Curve</code> names
this table resolves to <code>Value × curve(CurveInput)</code>. The curve data is content, so — like the
§9.6 ExecutionCalculation — it is an adopter-supplied seam, not shipped by the runtime.

```csharp
public void RegisterCurve(string name, Func<float, float> curve)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`curve` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[float](https://learn.microsoft.com/dotnet/api/system.single), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Runtime_UgasController_RegisterCurves_System_Collections_Generic_IEnumerable_Jbltx_Ugas_Definitions_CurveDefinition__"></a> RegisterCurves\(IEnumerable<CurveDefinition\>\)

Registers a curve data set (SPEC §9.4.2): every [CurveDefinition](Jbltx.Ugas.Definitions.CurveDefinition.md) that
[Validate()](Jbltx.Ugas.Definitions.CurveDefinition.md#Jbltx_Ugas_Definitions_CurveDefinition_Validate) accepts and whose Name is unique within <code class="paramref">dataSet</code>.
A refused curve does not stop the rest from loading; it is reported (returned and logged as a warning)
and its Name resolves nothing afterwards, so a magnitude that names it fails its application.

```csharp
public IReadOnlyList<string> RegisterCurves(IEnumerable<CurveDefinition> dataSet)
```

#### Parameters

`dataSet` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[CurveDefinition](Jbltx.Ugas.Definitions.CurveDefinition.md)\>

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

One message per refused curve, empty when every curve was registered.

### <a id="Jbltx_Ugas_Runtime_UgasController_RegisterEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_"></a> RegisterEffect\(GameplayEffectDefinition\)

Registers an effect by its [EffectName](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_EffectName) so tasks can resolve it by name (§10).

```csharp
public void RegisterEffect(GameplayEffectDefinition effect)
```

#### Parameters

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_RegisterExecution_System_String_Jbltx_Ugas_Runtime_IExecutionCalculation_"></a> RegisterExecution\(string, IExecutionCalculation\)

Registers an execution calculation by the name effects reference via <code>ExecutionClass</code> (§9.6).

```csharp
public void RegisterExecution(string name, IExecutionCalculation calculation)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`calculation` [IExecutionCalculation](Jbltx.Ugas.Runtime.IExecutionCalculation.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_RegisterMagnitudeCalculation_System_String_Jbltx_Ugas_Runtime_IMagnitudeCalculation_"></a> RegisterMagnitudeCalculation\(string, IMagnitudeCalculation\)

Registers a Modifier Magnitude Calculator (MMC) by name (SPEC §9.4.2 CustomCalculation): a
magnitude whose <code>CalculatorClass</code> names it resolves to [Calculate(MagnitudeCalculationContext)](Jbltx.Ugas.Runtime.IMagnitudeCalculation.md#Jbltx_Ugas_Runtime_IMagnitudeCalculation_Calculate_Jbltx_Ugas_Runtime_MagnitudeCalculationContext_).
Like the §9.6 ExecutionCalculation, the MMC is adopter-supplied and not shipped by the runtime.

```csharp
public void RegisterMagnitudeCalculation(string name, IMagnitudeCalculation calculation)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`calculation` [IMagnitudeCalculation](Jbltx.Ugas.Runtime.IMagnitudeCalculation.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_RemoveEffect_System_Int32_"></a> RemoveEffect\(int\)

```csharp
public bool RemoveEffect(int handle)
```

#### Parameters

`handle` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_UgasController_RemoveEffectByName_System_String_"></a> RemoveEffectByName\(string\)

Removes the first active effect whose definition name matches (§10.3 RemoveEffectFromOwner
payload). Returns false if no such effect is active.

```csharp
public bool RemoveEffectByName(string effectName)
```

#### Parameters

`effectName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_UgasController_RemoveGrantedTag_System_String_"></a> RemoveGrantedTag\(string\)

Removes a previously granted tag (by name).

```csharp
public void RemoveGrantedTag(string tag)
```

#### Parameters

`tag` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_UgasController_ResolveActivation_System_String_System_Boolean_"></a> ResolveActivation\(string, bool\)

Delivers the validation result for a pending attempt (§8.8.3). Ignored unless that attempt is pending.
Commits only when <code class="paramref">ok</code>, before the deadline (compared against the clock itself, so a
timeout callback that has not run yet does not matter), the requirements still hold, and the commit
step succeeds; recheck and commit run in one step. Otherwise the attempt is rejected with nothing spent.

```csharp
public ActivationOutcome? ResolveActivation(string attemptId, bool ok)
```

#### Parameters

`attemptId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ok` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [ActivationOutcome](Jbltx.Ugas.Runtime.ActivationOutcome.md)?

### <a id="Jbltx_Ugas_Runtime_UgasController_ResolveEffect_System_String_"></a> ResolveEffect\(string\)

Resolves an effect registered via [RegisterEffect(GameplayEffectDefinition)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_RegisterEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_); null if unknown.

```csharp
public GameplayEffectDefinition ResolveEffect(string effectName)
```

#### Parameters

`effectName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_ResolveExecution_System_String_"></a> ResolveExecution\(string\)

Resolves a registered execution calculation; null if unknown.

```csharp
public IExecutionCalculation ResolveExecution(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IExecutionCalculation](Jbltx.Ugas.Runtime.IExecutionCalculation.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_ResolveMagnitude_Jbltx_Ugas_Definitions_MagnitudeDefinition__System_Int32_Jbltx_Ugas_Runtime_IUgasRuntime_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__"></a> ResolveMagnitude\(in MagnitudeDefinition, int, IUgasRuntime, IReadOnlyDictionary<string, float\>\)

Resolves a magnitude definition to a concrete value. AttributeBased magnitudes read this
controller's attributes unless <code class="paramref">source</code> is given and the magnitude's
<code>Source</code> is <code>Source</code> (§9.4.2), in which case they read the source/instigator.

```csharp
public float ResolveMagnitude(in MagnitudeDefinition magnitude, int level, IUgasRuntime source = null, IReadOnlyDictionary<string, float> setByCaller = null)
```

#### Parameters

`magnitude` [MagnitudeDefinition](Jbltx.Ugas.Definitions.MagnitudeDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`source` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

`setByCaller` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_UgasController_RestoreSnapshot_Jbltx_Ugas_Persistence_GCSnapshot_"></a> RestoreSnapshot\(GCSnapshot\)

Restores state from a snapshot (SPEC §14.4): base values first, then active effects with
resumed timers, then non-effect abilities, then a single recompute — so current values and
owned tags are rederived. Restore onto a controller with the same attribute sets registered; its
non-generated active and queued effects are replaced by the snapshot's.

```csharp
public void RestoreSnapshot(GCSnapshot snapshot)
```

#### Parameters

`snapshot` [GCSnapshot](Jbltx.Ugas.Persistence.GCSnapshot.md)

### <a id="Jbltx_Ugas_Runtime_UgasController_SetBaseValue_System_String_System_Single_"></a> SetBaseValue\(string, float\)

Overrides the named attribute's base value (Instant Override).

```csharp
public void SetBaseValue(string attributeName, float value)
```

#### Parameters

`attributeName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_UgasController_Tick_System_Single_"></a> Tick\(float\)

```csharp
public void Tick(float deltaSeconds)
```

#### Parameters

`deltaSeconds` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_UgasController_TryActivateAbility_System_String_"></a> TryActivateAbility\(string\)

```csharp
public bool TryActivateAbility(string abilityName)
```

#### Parameters

`abilityName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_UgasController_TryActivateAbility_System_String_Jbltx_Ugas_Runtime_UgasController_"></a> TryActivateAbility\(string, UgasController\)

Attempts to activate the ability granted under <code class="paramref">abilityName</code> (§4.5), carrying
<code class="paramref">target</code> as its target data: the target of the §8.3 range check (check 8) and the
supplied target of its tasks (§10.8 target selection rule 1). Null carries no target data.

```csharp
public bool TryActivateAbility(string abilityName, UgasController target)
```

#### Parameters

`abilityName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`target` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_UgasController_UngrantAbility_System_String_"></a> UngrantAbility\(string\)

Ungrants an ability: retires its attempts in start order (pending ones are Cancelled, an active one
ends, keeping its cost and cooldown), then leaves it NotGranted. Returns false when it was not granted.

```csharp
public bool UngrantAbility(string abilityName)
```

#### Parameters

`abilityName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_UgasController_UngrantAllAbilities"></a> UngrantAllAbilities\(\)

Ungrants every ability, retiring all live attempts in the order they were started.

```csharp
public void UngrantAllAbilities()
```

### <a id="Jbltx_Ugas_Runtime_UgasController_OnActivationAttempt"></a> OnActivationAttempt

Raised after an attempt changes phase: once at start, once at its terminal outcome, once when it ends.

```csharp
public event Action<ActivationAttempt, ActivationEvent> OnActivationAttempt
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action-2)<[ActivationAttempt](Jbltx.Ugas.Runtime.ActivationAttempt.md), [ActivationEvent](Jbltx.Ugas.Runtime.ActivationEvent.md)\>

### <a id="Jbltx_Ugas_Runtime_UgasController_OnGameplayCue"></a> OnGameplayCue

Fires for each GameplayCue notification this controller raises (SPEC §12); presentation subscribes.

```csharp
public event Action<GameplayCueEvent> OnGameplayCue
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action-1)<[GameplayCueEvent](Jbltx.Ugas.Cues.GameplayCueEvent.md)\>
