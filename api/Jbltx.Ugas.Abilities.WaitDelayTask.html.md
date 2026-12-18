# <a id="Jbltx_Ugas_Abilities_WaitDelayTask"></a> Class WaitDelayTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

A latent task that waits a fixed number of seconds, then completes (SPEC §10) — the canonical
cast-time / wind-up primitive. Built from a <code>WaitDelay</code> task entry with a <code>Seconds</code>
parameter.

```csharp
public sealed class WaitDelayTask : AbilityTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[WaitDelayTask](Jbltx.Ugas.Abilities.WaitDelayTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Constructors

### <a id="Jbltx_Ugas_Abilities_WaitDelayTask__ctor_System_Single_System_Single_System_Int32_"></a> WaitDelayTask\(float, float, int\)

```csharp
public WaitDelayTask(float seconds, float tickInterval = 0, int priority = 0)
```

#### Parameters

`seconds` [float](https://learn.microsoft.com/dotnet/api/system.single)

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

### <a id="Jbltx_Ugas_Abilities_WaitDelayTask_OnTick_System_Single_"></a> OnTick\(float\)

Advances the task by one (interval-quantized) step; call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when done.

```csharp
protected override void OnTick(float step)
```

#### Parameters

`step` [float](https://learn.microsoft.com/dotnet/api/system.single)
