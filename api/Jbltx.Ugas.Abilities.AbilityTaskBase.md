# <a id="Jbltx_Ugas_Abilities_AbilityTaskBase"></a> Class AbilityTaskBase

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Base class for latent ability tasks (SPEC §10). Handles the lifecycle state and
[TickInterval](Jbltx.Ugas.Abilities.IAbilityTask.md#Jbltx_Ugas_Abilities_IAbilityTask_TickInterval) accumulation so concrete tasks only implement
[OnTick(float)](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_OnTick_System_Single_) and call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when their trigger fires.

```csharp
public abstract class AbilityTaskBase : IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md)

#### Derived

[ApplyEffectInRadiusTask](Jbltx.Ugas.Abilities.ApplyEffectInRadiusTask.md), 
[ApplyEffectToOwnerTask](Jbltx.Ugas.Abilities.ApplyEffectToOwnerTask.md), 
[ApplyEffectToTargetTask](Jbltx.Ugas.Abilities.ApplyEffectToTargetTask.md), 
[NoOpTask](Jbltx.Ugas.Abilities.NoOpTask.md), 
[RemoveEffectFromOwnerTask](Jbltx.Ugas.Abilities.RemoveEffectFromOwnerTask.md), 
[WaitDelayTask](Jbltx.Ugas.Abilities.WaitDelayTask.md), 
[WaitInputReleaseTask](Jbltx.Ugas.Abilities.WaitInputReleaseTask.md), 
[WaitTagAddedTask](Jbltx.Ugas.Abilities.WaitTagAddedTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Constructors

### <a id="Jbltx_Ugas_Abilities_AbilityTaskBase__ctor_System_Single_System_Int32_"></a> AbilityTaskBase\(float, int\)

```csharp
protected AbilityTaskBase(float tickInterval = 0, int priority = 0)
```

#### Parameters

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_AbilityTaskBase_Priority"></a> Priority

Tick scheduling priority when the per-frame budget is exhausted; higher ticks first.

```csharp
public int Priority { get; protected set; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskBase_State"></a> State

Current lifecycle state.

```csharp
public AbilityTaskState State { get; protected set; }
```

#### Property Value

 [AbilityTaskState](Jbltx.Ugas.Abilities.AbilityTaskState.md)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskBase_TickInterval"></a> TickInterval

Seconds between [Tick(float)](Jbltx.Ugas.Abilities.IAbilityTask.md#Jbltx_Ugas_Abilities_IAbilityTask_Tick_System_Single_) evaluations; 0 means every frame.

```csharp
public float TickInterval { get; protected set; }
```

#### Property Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskBase_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public abstract string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_AbilityTaskBase_Activate"></a> Activate\(\)

Begins listening / executing (Ready → Active).

```csharp
public virtual void Activate()
```

### <a id="Jbltx_Ugas_Abilities_AbilityTaskBase_Cancel"></a> Cancel\(\)

Aborts the task (→ Cancelled), releasing subscriptions and resources.

```csharp
public virtual void Cancel()
```

### <a id="Jbltx_Ugas_Abilities_AbilityTaskBase_Complete"></a> Complete\(\)

```csharp
protected void Complete()
```

### <a id="Jbltx_Ugas_Abilities_AbilityTaskBase_OnTick_System_Single_"></a> OnTick\(float\)

Advances the task by one (interval-quantized) step; call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when done.

```csharp
protected abstract void OnTick(float step)
```

#### Parameters

`step` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskBase_Tick_System_Single_"></a> Tick\(float\)

Advances the task. Implementations transition to Completed when their trigger fires.

```csharp
public void Tick(float deltaSeconds)
```

#### Parameters

`deltaSeconds` [float](https://learn.microsoft.com/dotnet/api/system.single)
