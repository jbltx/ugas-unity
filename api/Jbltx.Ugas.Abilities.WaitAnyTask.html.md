# <a id="Jbltx_Ugas_Abilities_WaitAnyTask"></a> Class WaitAnyTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Waits on alternatives (SPEC §10.7 Concurrency, §10.8 <code>WaitAny</code>): activates its children in declaration
order, completes when the first one completes and cancels the others. A child that completes during its own
activation completes the task at once, and the children after it are not activated. Children that complete
in the same tick are taken in declaration order. Cancelling the task cancels every child still waiting.

```csharp
public sealed class WaitAnyTask : AbilityTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[WaitAnyTask](Jbltx.Ugas.Abilities.WaitAnyTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Constructors

### <a id="Jbltx_Ugas_Abilities_WaitAnyTask__ctor_System_Collections_Generic_IReadOnlyList_Jbltx_Ugas_Abilities_IAbilityTask__System_Single_System_Int32_"></a> WaitAnyTask\(IReadOnlyList<IAbilityTask\>, float, int\)

```csharp
public WaitAnyTask(IReadOnlyList<IAbilityTask> children, float tickInterval = 0, int priority = 0)
```

#### Parameters

`children` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)\>

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_WaitAnyTask_Children"></a> Children

The child tasks, in declaration order (for inspection/tests).

```csharp
public IReadOnlyList<IAbilityTask> Children { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)\>

### <a id="Jbltx_Ugas_Abilities_WaitAnyTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public override string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_WaitAnyTask_OnActivate"></a> OnActivate\(\)

Called once on Ready → Active. An instantaneous task does its work and completes here.

```csharp
protected override void OnActivate()
```

### <a id="Jbltx_Ugas_Abilities_WaitAnyTask_OnCancel"></a> OnCancel\(\)

Called once when cancelled: release subscriptions and scheduled waits.

```csharp
protected override void OnCancel()
```

### <a id="Jbltx_Ugas_Abilities_WaitAnyTask_OnTick_System_Single_"></a> OnTick\(float\)

Advances a polled task by one (interval-quantized) step; call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when done.

```csharp
protected override void OnTick(float step)
```

#### Parameters

`step` [float](https://learn.microsoft.com/dotnet/api/system.single)
