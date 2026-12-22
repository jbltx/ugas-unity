# <a id="Jbltx_Ugas_Abilities_RemoveEffectFromOwnerTask"></a> Class RemoveEffectFromOwnerTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Removes an active effect from the ability's owner by effect class (SPEC §10.3): the payload of
verbs that clear a state — dropping a stance, cancelling a channel, ending a self-applied buff.
Removes every active and queued instance of the effect, whoever applied it, together (§9.6 rule 5): the
waiting ones first so none starts, then the running ones in the order they became active. No-op when there is none.
Instantaneous: it completes during its own activation (§10.7 rule 2).

```csharp
public sealed class RemoveEffectFromOwnerTask : AbilityTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[RemoveEffectFromOwnerTask](Jbltx.Ugas.Abilities.RemoveEffectFromOwnerTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Constructors

### <a id="Jbltx_Ugas_Abilities_RemoveEffectFromOwnerTask__ctor_Jbltx_Ugas_Runtime_UgasController_System_String_System_Single_System_Int32_"></a> RemoveEffectFromOwnerTask\(UgasController, string, float, int\)

```csharp
public RemoveEffectFromOwnerTask(UgasController owner, string effectName, float tickInterval = 0, int priority = 0)
```

#### Parameters

`owner` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`effectName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_RemoveEffectFromOwnerTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public override string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_RemoveEffectFromOwnerTask_OnActivate"></a> OnActivate\(\)

Called once on Ready → Active. An instantaneous task does its work and completes here.

```csharp
protected override void OnActivate()
```
