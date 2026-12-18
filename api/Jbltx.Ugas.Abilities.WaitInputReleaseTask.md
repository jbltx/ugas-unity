# <a id="Jbltx_Ugas_Abilities_WaitInputReleaseTask"></a> Class WaitInputReleaseTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Latent input task (SPEC §10.3 Input-Based / WaitInputRelease): pauses the ability until the
triggering input action is released — the "hold to aim / charge, release to fire" shape. Polls the
owner's [IInputStateSource](Jbltx.Ugas.Input.IInputStateSource.md) (auto-wired by the input system), completing
once the action is no longer held. If no input state is attached (an unwired eval-sim) or no action
is named, it completes immediately rather than hanging the ability.

```csharp
public sealed class WaitInputReleaseTask : AbilityTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[WaitInputReleaseTask](Jbltx.Ugas.Abilities.WaitInputReleaseTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Constructors

### <a id="Jbltx_Ugas_Abilities_WaitInputReleaseTask__ctor_Jbltx_Ugas_Runtime_UgasController_System_String_System_Single_System_Int32_"></a> WaitInputReleaseTask\(UgasController, string, float, int\)

```csharp
public WaitInputReleaseTask(UgasController owner, string action, float tickInterval = 0, int priority = 0)
```

#### Parameters

`owner` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_WaitInputReleaseTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public override string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_WaitInputReleaseTask_OnTick_System_Single_"></a> OnTick\(float\)

Advances a polled task by one (interval-quantized) step; call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when done.

```csharp
protected override void OnTick(float step)
```

#### Parameters

`step` [float](https://learn.microsoft.com/dotnet/api/system.single)
