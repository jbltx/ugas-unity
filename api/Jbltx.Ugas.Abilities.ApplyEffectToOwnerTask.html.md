# <a id="Jbltx_Ugas_Abilities_ApplyEffectToOwnerTask"></a> Class ApplyEffectToOwnerTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Applies an effect to the ability's owner (SPEC §10.3): the payload of self-targeted verbs like
gather (grant materials), consume (restore a need), or buff-self. Resolves its <code>EffectClass</code>
against the instigator's effect registry and applies it, with the owner as the source.

```csharp
public sealed class ApplyEffectToOwnerTask : AbilityTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[ApplyEffectToOwnerTask](Jbltx.Ugas.Abilities.ApplyEffectToOwnerTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Constructors

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToOwnerTask__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_System_Single_System_Int32_"></a> ApplyEffectToOwnerTask\(UgasController, GameplayEffectDefinition, int, float, int\)

```csharp
public ApplyEffectToOwnerTask(UgasController owner, GameplayEffectDefinition effect, int level, float tickInterval = 0, int priority = 0)
```

#### Parameters

`owner` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToOwnerTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public override string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToOwnerTask_OnTick_System_Single_"></a> OnTick\(float\)

Advances the task by one (interval-quantized) step; call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when done.

```csharp
protected override void OnTick(float step)
```

#### Parameters

`step` [float](https://learn.microsoft.com/dotnet/api/system.single)
