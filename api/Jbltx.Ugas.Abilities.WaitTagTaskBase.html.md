# <a id="Jbltx_Ugas_Abilities_WaitTagTaskBase"></a> Class WaitTagTaskBase

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Latent task that pauses the ability until the owner's tag state meets a condition (SPEC §10.8
<code>WaitTagAdded</code> / <code>WaitTagRemoved</code>). Completes during its activation if the condition already
holds; otherwise right after the effect event that meets it, before the next event (§10.7 rule 9).
A tag changed outside an effect event (a loose tag) is seen on the owner's next update.

```csharp
public abstract class WaitTagTaskBase : AbilityTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[WaitTagTaskBase](Jbltx.Ugas.Abilities.WaitTagTaskBase.md)

#### Derived

[WaitTagAddedTask](Jbltx.Ugas.Abilities.WaitTagAddedTask.md), 
[WaitTagRemovedTask](Jbltx.Ugas.Abilities.WaitTagRemovedTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Constructors

### <a id="Jbltx_Ugas_Abilities_WaitTagTaskBase__ctor_Jbltx_Ugas_Runtime_UgasController_System_String_System_Single_System_Int32_"></a> WaitTagTaskBase\(UgasController, string, float, int\)

```csharp
protected WaitTagTaskBase(UgasController owner, string tagName, float tickInterval, int priority)
```

#### Parameters

`owner` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`tagName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="Jbltx_Ugas_Abilities_WaitTagTaskBase_Met_System_Boolean_"></a> Met\(bool\)

True when the owner's tags meet the wait's condition.

```csharp
protected abstract bool Met(bool ownerHasTag)
```

#### Parameters

`ownerHasTag` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Abilities_WaitTagTaskBase_OnActivate"></a> OnActivate\(\)

Called once on Ready → Active. An instantaneous task does its work and completes here.

```csharp
protected override void OnActivate()
```

### <a id="Jbltx_Ugas_Abilities_WaitTagTaskBase_OnCancel"></a> OnCancel\(\)

Called once when cancelled: release subscriptions and scheduled waits.

```csharp
protected override void OnCancel()
```

### <a id="Jbltx_Ugas_Abilities_WaitTagTaskBase_OnTick_System_Single_"></a> OnTick\(float\)

Advances a polled task by one (interval-quantized) step; call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when done.

```csharp
protected override void OnTick(float step)
```

#### Parameters

`step` [float](https://learn.microsoft.com/dotnet/api/system.single)
