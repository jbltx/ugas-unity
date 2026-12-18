# <a id="Jbltx_Ugas_Abilities_IAbilityTask"></a> Interface IAbilityTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

A latent ability task (SPEC §10): an asynchronous node that pauses ability execution until a
trigger condition (timer, gameplay event, input, tag change, overlap, animation notify) is
met, then resumes the owning ability.

```csharp
public interface IAbilityTask
```

## Remarks

This is an interface stub. A full implementation provides concrete task types (WaitDelay,
WaitGameplayEvent, PlayMontage, ...) and a scheduler honoring [TickInterval](Jbltx.Ugas.Abilities.IAbilityTask.md#Jbltx_Ugas_Abilities_IAbilityTask_TickInterval) and
per-frame tick budgeting. See the <code>// TODO(tasks)</code> markers in
GameplayAbility.

## Properties

### <a id="Jbltx_Ugas_Abilities_IAbilityTask_Priority"></a> Priority

Tick scheduling priority when the per-frame budget is exhausted; higher ticks first.

```csharp
int Priority { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Abilities_IAbilityTask_State"></a> State

Current lifecycle state.

```csharp
AbilityTaskState State { get; }
```

#### Property Value

 [AbilityTaskState](Jbltx.Ugas.Abilities.AbilityTaskState.md)

### <a id="Jbltx_Ugas_Abilities_IAbilityTask_TickInterval"></a> TickInterval

Seconds between [Tick(float)](Jbltx.Ugas.Abilities.IAbilityTask.md#Jbltx_Ugas_Abilities_IAbilityTask_Tick_System_Single_) evaluations; 0 means every frame.

```csharp
float TickInterval { get; }
```

#### Property Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Abilities_IAbilityTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_IAbilityTask_Activate"></a> Activate\(\)

Begins listening / executing (Ready → Active).

```csharp
void Activate()
```

### <a id="Jbltx_Ugas_Abilities_IAbilityTask_Cancel"></a> Cancel\(\)

Aborts the task (→ Cancelled), releasing subscriptions and resources.

```csharp
void Cancel()
```

### <a id="Jbltx_Ugas_Abilities_IAbilityTask_Tick_System_Single_"></a> Tick\(float\)

Advances the task. Implementations transition to Completed when their trigger fires.

```csharp
void Tick(float deltaSeconds)
```

#### Parameters

`deltaSeconds` [float](https://learn.microsoft.com/dotnet/api/system.single)
