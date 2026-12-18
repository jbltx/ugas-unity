# <a id="Jbltx_Ugas_Runtime_GameplayAbility"></a> Class GameplayAbility

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

A live gameplay ability and its §8 lifecycle state machine, re-homed onto the Unity-native
runtime. Drives NotGranted → Granted → Activating → Active → Ending → Granted, with
Activating → Granted on validation failure. Activation-tag checks use interned handles
resolved once at grant time. Cost and cooldown are applied as GameplayEffects; ability-task
execution (§10) remains a virtual stub.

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

Called on entering Active: instantiates the ability's tasks (§10) and activates the FIRST one.
Tasks run in declaration order — each pauses the ability until it completes, then the next is
activated (§10.1/§10.2: a task "pauses ability execution … then resumes the owning ability").
They are sequential, not concurrent: at most one task is Active at a time. See [TickTasks(float)](Jbltx.Ugas.Runtime.GameplayAbility.md#Jbltx_Ugas_Runtime_GameplayAbility_TickTasks_System_Single_).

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

Advances this ability's task sequence one step, called by the controller each tick (§10.2):
ticks the current (only) Active task, and when it completes, activates the next. When the last
task completes the ability auto-ends (releasing its owned tags and returning to Granted so it can
re-activate). A cancelled task cancels the ability.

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
