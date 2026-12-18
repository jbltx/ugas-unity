# <a id="Jbltx_Ugas_Abilities_WaitDelayTask"></a> Class WaitDelayTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

A latent task that waits a fixed duration, then completes (SPEC §10.8) — the canonical cast-time /
wind-up primitive. Built from a <code>WaitDelay</code> task entry with a <code>Duration</code> parameter.

```csharp
public sealed class WaitDelayTask : AbilityTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[WaitDelayTask](Jbltx.Ugas.Abilities.WaitDelayTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Remarks

With an effects timeline it is due at exactly its activation time plus the duration and completes at
that time, in the instant's §10.7 rule 8 order, whatever the update step (rule 7). Without one (a
task built with no owner) it counts the time passed to [Tick(float)](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Tick_System_Single_).

## Constructors

### <a id="Jbltx_Ugas_Abilities_WaitDelayTask__ctor_System_Single_System_Single_System_Int32_"></a> WaitDelayTask\(float, float, int\)

```csharp
public WaitDelayTask(float seconds, float tickInterval = 0, int priority = 0)
```

#### Parameters

`seconds` [float](https://learn.microsoft.com/dotnet/api/system.single)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Abilities_WaitDelayTask__ctor_System_Single_Jbltx_Ugas_Runtime_GameplayEffectsSystem_System_Single_System_Int32_"></a> WaitDelayTask\(float, GameplayEffectsSystem, float, int\)

```csharp
public WaitDelayTask(float seconds, GameplayEffectsSystem timeline, float tickInterval = 0, int priority = 0)
```

#### Parameters

`seconds` [float](https://learn.microsoft.com/dotnet/api/system.single)

`timeline` [GameplayEffectsSystem](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_WaitDelayTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public override string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_WaitDelayTask_OnActivate"></a> OnActivate\(\)

Called once on Ready → Active. An instantaneous task does its work and completes here.

```csharp
protected override void OnActivate()
```

### <a id="Jbltx_Ugas_Abilities_WaitDelayTask_OnCancel"></a> OnCancel\(\)

Called once when cancelled: release subscriptions and scheduled waits.

```csharp
protected override void OnCancel()
```

### <a id="Jbltx_Ugas_Abilities_WaitDelayTask_OnTick_System_Single_"></a> OnTick\(float\)

Advances a polled task by one (interval-quantized) step; call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when done.

```csharp
protected override void OnTick(float step)
```

#### Parameters

`step` [float](https://learn.microsoft.com/dotnet/api/system.single)
