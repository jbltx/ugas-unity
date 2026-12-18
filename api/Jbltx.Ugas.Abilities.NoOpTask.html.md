# <a id="Jbltx_Ugas_Abilities_NoOpTask"></a> Class NoOpTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Completes on its first tick — fallback for task types not yet modeled (SPEC §10).

```csharp
public sealed class NoOpTask : AbilityTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[NoOpTask](Jbltx.Ugas.Abilities.NoOpTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Constructors

### <a id="Jbltx_Ugas_Abilities_NoOpTask__ctor_System_String_System_Single_System_Int32_"></a> NoOpTask\(string, float, int\)

```csharp
public NoOpTask(string type, float tickInterval = 0, int priority = 0)
```

#### Parameters

`type` [string](https://learn.microsoft.com/dotnet/api/system.string)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_NoOpTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public override string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_NoOpTask_OnTick_System_Single_"></a> OnTick\(float\)

Advances the task by one (interval-quantized) step; call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when done.

```csharp
protected override void OnTick(float step)
```

#### Parameters

`step` [float](https://learn.microsoft.com/dotnet/api/system.single)
