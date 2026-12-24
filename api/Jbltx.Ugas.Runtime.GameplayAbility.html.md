# <a id="Jbltx_Ugas_Runtime_GameplayAbility"></a> Class GameplayAbility

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

A live gameplay ability and its §8 lifecycle state machine, re-homed onto the Unity-native
runtime. Drives NotGranted → Granted → Activating → Active → Ending → Granted, with
Activating → Granted on validation failure. Activation-tag checks use interned handles
resolved once at grant time. Cost and cooldown are applied as GameplayEffects; the ability's
tasks run as a §10.7 sequence on the effects timeline.

```csharp
public class GameplayAbility
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GameplayAbility](Jbltx.Ugas.Runtime.GameplayAbility.md)

## Constructors

### <a id="Jbltx_Ugas_Runtime_GameplayAbility__ctor_Jbltx_Ugas_Definitions_GameplayAbilityDefinition_System_Int32_"></a> GameplayAbility\(GameplayAbilityDefinition, int\)

```csharp
public GameplayAbility(GameplayAbilityDefinition definition, int level = 1)
```

#### Parameters

`definition` [GameplayAbilityDefinition](Jbltx.Ugas.Definitions.GameplayAbilityDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_AbilityTags"></a> AbilityTags

This ability's identity tags (§8.7 AbilityTags), resolved at grant time.

```csharp
public IReadOnlyList<GameplayTag> AbilityTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)\>

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_ActivationStream"></a> ActivationStream

The activation stream of the attempt this ability is running (§9.5 rule 3), from the start of its Commit until
it ends; null otherwise. Its Commit's and its tasks' applications take their seeds from it.

```csharp
public ActivationStream ActivationStream { get; }
```

#### Property Value

 [ActivationStream](Jbltx.Ugas.Runtime.ActivationStream.md)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_ActivationTarget"></a> ActivationTarget

The target data the running activation carries (§4.5 <code>TryActivateAbility(handle, target)</code>), or null.
Its tasks read it as their supplied target (§10.8 target selection rule 1). Cleared when the ability ends.

```csharp
public UgasController ActivationTarget { get; }
```

#### Property Value

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_BlockAbilitiesWithTags"></a> BlockAbilitiesWithTags

Ability-identity tags this ability blocks from activating while it is active (§8.7 BlockAbilitiesWithTags).

```csharp
public IReadOnlyList<GameplayTag> BlockAbilitiesWithTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)\>

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_CancelAbilitiesWithTags"></a> CancelAbilitiesWithTags

Ability-identity tags this ability cancels on activation (§8.6/§8.7 CancelAbilitiesWithTags).

```csharp
public IReadOnlyList<GameplayTag> CancelAbilitiesWithTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)\>

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_Definition"></a> Definition

```csharp
public GameplayAbilityDefinition Definition { get; }
```

#### Property Value

 [GameplayAbilityDefinition](Jbltx.Ugas.Definitions.GameplayAbilityDefinition.md)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_Handle"></a> Handle

The grant this instance is (§4.5, §8.1): set by the controller when it grants it; invalid until then.

```csharp
public AbilitySpecHandle Handle { get; }
```

#### Property Value

 [AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_HeldByEffect"></a> HeldByEffect

The handle of the effect instance that holds this grant (§9.8), or 0 for a grant no instance holds
(configuration or title code). A held grant goes only with its instance: RemoveAbility refuses it.

```csharp
public int HeldByEffect { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_InputID"></a> InputID

The Input Action this grant is bound to (§4.6 <code>InputID</code>, §11.9), or null.

```csharp
public string InputID { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_Level"></a> Level

```csharp
public int Level { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_RunningTasks"></a> RunningTasks

The ability's currently-instantiated tasks (§10), in declaration order.

```csharp
public IReadOnlyList<IAbilityTask> RunningTasks { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)\>

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_Runtime"></a> Runtime

```csharp
protected IUgasRuntime Runtime { get; }
```

#### Property Value

 [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_State"></a> State

```csharp
public AbilityState State { get; }
```

#### Property Value

 [AbilityState](Jbltx.Ugas.Abilities.AbilityState.md)

## Methods

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_CanActivate_Jbltx_Ugas_Runtime_IUgasRuntime_"></a> CanActivate\(IUgasRuntime\)

True if currently Granted and all §8 requirements are met.

```csharp
public bool CanActivate(IUgasRuntime runtime)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_CancelAbility"></a> CancelAbility\(\)

Active → Ending → Granted (cancellation).

```csharp
public void CancelAbility()
```

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_CheckCooldown_Jbltx_Ugas_Runtime_IUgasRuntime_"></a> CheckCooldown\(IUgasRuntime\)

Validates the ability is not on cooldown (no cooldown-granted tag present, §8.5).

```csharp
protected virtual bool CheckCooldown(IUgasRuntime runtime)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_CheckCost_Jbltx_Ugas_Runtime_IUgasRuntime_"></a> CheckCost\(IUgasRuntime\)

Validates the cost can be paid (§8.3): see [CanAfford(GameplayEffectDefinition, int)](Jbltx.Ugas.Runtime.IUgasRuntime.md#Jbltx_Ugas_Runtime_IUgasRuntime_CanAfford_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_).

```csharp
protected virtual bool CheckCost(IUgasRuntime runtime)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_CheckCost_Jbltx_Ugas_Runtime_IUgasRuntime_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__"></a> CheckCost\(IUgasRuntime, IReadOnlyDictionary<string, float\>\)

Cost check with per-attempt SetByCaller values (§8.8). The default reads them through
[CanAfford(GameplayEffectDefinition, int, IReadOnlyDictionary<string, float>)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_CanAfford_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__);
other runtimes fall back to [CheckCost(IUgasRuntime)](Jbltx.Ugas.Runtime.GameplayAbility.md#Jbltx_Ugas_Runtime_GameplayAbility_CheckCost_Jbltx_Ugas_Runtime_IUgasRuntime_).

```csharp
protected virtual bool CheckCost(IUgasRuntime runtime, IReadOnlyDictionary<string, float> setByCaller)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

`setByCaller` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_CheckRange_Jbltx_Ugas_Runtime_IUgasRuntime_Jbltx_Ugas_Runtime_UgasController_"></a> CheckRange\(IUgasRuntime, UgasController\)

§8.3 check 8 (§17.3 Targeting range): when the ability declares a <code>MaxRange</code> and the activation names
a target, the target's anchor must be within <code>MaxRange</code> of the owner's. An owner or target without an
anchor is out of range. Without a <code>MaxRange</code> or without a target there is nothing to check. A supplied
reference to a destroyed controller is still a target (Unity's <code>==</code> calls it null): it has no anchor,
so it is out of range.

```csharp
protected virtual bool CheckRange(IUgasRuntime runtime, UgasController target)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

`target` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_CheckTarget_Jbltx_Ugas_Runtime_IUgasRuntime_Jbltx_Ugas_Runtime_UgasController_"></a> CheckTarget\(IUgasRuntime, UgasController\)

§8.3 check 9 (§17.2 Target): when the ability declares a <code>Target</code> and the activation names a target, the
target must match that affiliation relative to the owner. Without a <code>Target</code> or without a target there is
nothing to check. With <code>SelfOnly</code> a target other than the owner fails. A supplied reference to a
destroyed controller matches no affiliation. Only affiliation is read, never tags. A failure here is a Target
failure, distinct from the Range failure of [CheckRange(IUgasRuntime, UgasController)](Jbltx.Ugas.Runtime.GameplayAbility.md#Jbltx_Ugas_Runtime_GameplayAbility_CheckRange_Jbltx_Ugas_Runtime_IUgasRuntime_Jbltx_Ugas_Runtime_UgasController_).

```csharp
protected virtual bool CheckTarget(IUgasRuntime runtime, UgasController target)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

`target` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_Commit_Jbltx_Ugas_Runtime_IUgasRuntime_"></a> Commit\(IUgasRuntime\)

Commit phase (§8): apply Cost (Instant) + Cooldown (durational) effects, grant owned tags.

```csharp
protected virtual void Commit(IUgasRuntime runtime)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_Commit_Jbltx_Ugas_Runtime_IUgasRuntime_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__"></a> Commit\(IUgasRuntime, IReadOnlyDictionary<string, float\>\)

Commit with per-attempt SetByCaller values (§8.8): the cost resolves against them.

```csharp
protected virtual void Commit(IUgasRuntime runtime, IReadOnlyDictionary<string, float> setByCaller)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

`setByCaller` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_EndAbility"></a> EndAbility\(\)

Active → Ending → Granted.

```csharp
public void EndAbility()
```

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_Grant_Jbltx_Ugas_Runtime_IUgasRuntime_"></a> Grant\(IUgasRuntime\)

NotGranted → Granted. Resolves activation-tag handles against the runtime registry.

```csharp
public void Grant(IUgasRuntime runtime)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_HoldsActivationOwnedTags_Jbltx_Ugas_Runtime_IUgasRuntime_"></a> HoldsActivationOwnedTags\(IUgasRuntime\)

True while this ability holds every one of its ActivationOwnedTags (false when it has none).

```csharp
public bool HoldsActivationOwnedTags(IUgasRuntime runtime)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_MeetsActivationRequirements_Jbltx_Ugas_Runtime_IUgasRuntime_"></a> MeetsActivationRequirements\(IUgasRuntime\)

State-independent §8 requirement checks (tags, cost, cooldown).

```csharp
protected bool MeetsActivationRequirements(IUgasRuntime runtime)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_MeetsActivationRequirements_Jbltx_Ugas_Runtime_IUgasRuntime_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__"></a> MeetsActivationRequirements\(IUgasRuntime, IReadOnlyDictionary<string, float\>\)

§8 requirement checks with per-attempt SetByCaller values for the cost (§8.8 attempts carry their payload).

```csharp
protected bool MeetsActivationRequirements(IUgasRuntime runtime, IReadOnlyDictionary<string, float> setByCaller)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

`setByCaller` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_OnActivate_Jbltx_Ugas_Runtime_IUgasRuntime_"></a> OnActivate\(IUgasRuntime\)

Called on entering Active: instantiates the ability's tasks (§10) and runs the sequence (§10.7).
Tasks run one at a time in declaration order; each activates when its predecessor completes, at
that time. An instantaneous task completes during its activation, so the next one activates in
the same step (rule 2); a wait resumes the sequence from the moment it completes: a WaitDelay
at its due time on the effects timeline, a tag wait right after the event that meets it.

```csharp
protected virtual void OnActivate(IUgasRuntime runtime)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_OnEnd_System_Boolean_"></a> OnEnd\(bool\)

Called when ending: cancels any in-flight tasks. <code class="paramref">cancelled</code> distinguishes cancel from normal end.

```csharp
protected virtual void OnEnd(bool cancelled)
```

#### Parameters

`cancelled` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_TickTasks_System_Single_"></a> TickTasks\(float\)

Ticks the current task when it is polled (§10.2): a task whose trigger has no event, such as
<code>WaitInputRelease</code> or a custom task. Waits on the effects timeline complete on their own.
A cancelled task cancels the ability.

```csharp
public void TickTasks(float deltaSeconds)
```

#### Parameters

`deltaSeconds` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_GameplayAbility_TryActivate_Jbltx_Ugas_Runtime_IUgasRuntime_"></a> TryActivate\(IUgasRuntime\)

Granted → Activating → Active on success; back to Granted on failure.

```csharp
public bool TryActivate(IUgasRuntime runtime)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
