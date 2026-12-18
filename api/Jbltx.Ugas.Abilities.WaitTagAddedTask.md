# <a id="Jbltx_Ugas_Abilities_WaitTagAddedTask"></a> Class WaitTagAddedTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Latent task that pauses the ability until a tag is present on the owner (SPEC §10.3 State-Based /
<code>WaitTagAdded</code>) — e.g. "resume once <code>State.Reloaded</code> appears". Completes immediately if
the tag is already present (§10.3). Matched by name against the owner's registry (§7).

```csharp
public sealed class WaitTagAddedTask : AbilityTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[WaitTagAddedTask](Jbltx.Ugas.Abilities.WaitTagAddedTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Constructors

### <a id="Jbltx_Ugas_Abilities_WaitTagAddedTask__ctor_Jbltx_Ugas_Runtime_UgasController_System_String_System_Single_System_Int32_"></a> WaitTagAddedTask\(UgasController, string, float, int\)

```csharp
public WaitTagAddedTask(UgasController owner, string tagName, float tickInterval = 0, int priority = 0)
```

#### Parameters

`owner` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`tagName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_WaitTagAddedTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public override string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_WaitTagAddedTask_OnTick_System_Single_"></a> OnTick\(float\)

Advances the task by one (interval-quantized) step; call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when done.

```csharp
protected override void OnTick(float step)
```

#### Parameters

`step` [float](https://learn.microsoft.com/dotnet/api/system.single)
