# <a id="Jbltx_Ugas_Abilities_WaitTagAddedTask"></a> Class WaitTagAddedTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Waits until the owner has <code>Tag</code> (SPEC §10.8 <code>WaitTagAdded</code>), e.g. "resume once <code>State.Reloaded</code> appears".

```csharp
public sealed class WaitTagAddedTask : WaitTagTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[WaitTagTaskBase](Jbltx.Ugas.Abilities.WaitTagTaskBase.md) ← 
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

### <a id="Jbltx_Ugas_Abilities_WaitTagAddedTask_Met_System_Boolean_"></a> Met\(bool\)

True when the owner's tags meet the wait's condition.

```csharp
protected override bool Met(bool ownerHasTag)
```

#### Parameters

`ownerHasTag` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
