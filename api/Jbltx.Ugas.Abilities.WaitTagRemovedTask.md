# <a id="Jbltx_Ugas_Abilities_WaitTagRemovedTask"></a> Class WaitTagRemovedTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Waits until the owner no longer has <code>Tag</code> (SPEC §10.8 <code>WaitTagRemoved</code>).

```csharp
public sealed class WaitTagRemovedTask : WaitTagTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[WaitTagTaskBase](Jbltx.Ugas.Abilities.WaitTagTaskBase.md) ← 
[WaitTagRemovedTask](Jbltx.Ugas.Abilities.WaitTagRemovedTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Constructors

### <a id="Jbltx_Ugas_Abilities_WaitTagRemovedTask__ctor_Jbltx_Ugas_Runtime_UgasController_System_String_System_Single_System_Int32_"></a> WaitTagRemovedTask\(UgasController, string, float, int\)

```csharp
public WaitTagRemovedTask(UgasController owner, string tagName, float tickInterval = 0, int priority = 0)
```

#### Parameters

`owner` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`tagName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_WaitTagRemovedTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public override string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_WaitTagRemovedTask_Met_System_Boolean_"></a> Met\(bool\)

True when the owner's tags meet the wait's condition.

```csharp
protected override bool Met(bool ownerHasTag)
```

#### Parameters

`ownerHasTag` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
