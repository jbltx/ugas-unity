# <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask"></a> Class ApplyEffectToTargetTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Applies an effect to a single acquired target (SPEC §10.3, the "spatial / WaitForTarget" family):
the payload of a directed verb like a shot, a bolt, or a single-target debuff. Acquires the
<b>nearest</b> controller within <code>MaxRange</code> of the instigator that matches the tag filter
(e.g. <code>RequireTag: Faction.Hostile</code>), then applies the effect with the instigator as source.

```csharp
public sealed class ApplyEffectToTargetTask : AbilityTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[ApplyEffectToTargetTask](Jbltx.Ugas.Abilities.ApplyEffectToTargetTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Remarks

This is the engine-agnostic reference model: auto-acquire the nearest matching target via a §17.2
query. A title with real hit resolution (raycast / projectile) supplies the target through an
<code>ExecCalc_HitResolution</code> seam instead; here the nearest-in-range query keeps the verb
deterministically verifiable. Tag matching is by name (sound across registries, §7). Completes on
its first evaluation whether or not a target was found, so the ability never hangs.

## Constructors

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Spatial_ISpatialQueryProvider_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Single_System_String_System_String_System_Int32_System_Single_System_Int32_"></a> ApplyEffectToTargetTask\(UgasController, ISpatialQueryProvider, GameplayEffectDefinition, float, string, string, int, float, int\)

```csharp
public ApplyEffectToTargetTask(UgasController instigator, ISpatialQueryProvider provider, GameplayEffectDefinition effect, float range, string requireTag, string ignoreTag, int level, float tickInterval = 0, int priority = 0)
```

#### Parameters

`instigator` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`range` [float](https://learn.microsoft.com/dotnet/api/system.single)

`requireTag` [string](https://learn.microsoft.com/dotnet/api/system.string)

`ignoreTag` [string](https://learn.microsoft.com/dotnet/api/system.string)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask_LastTarget"></a> LastTarget

The controller hit by the most recent execution, or null if none matched (for inspection/tests).

```csharp
public UgasController LastTarget { get; }
```

#### Property Value

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public override string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask_OnTick_System_Single_"></a> OnTick\(float\)

Advances the task by one (interval-quantized) step; call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when done.

```csharp
protected override void OnTick(float step)
```

#### Parameters

`step` [float](https://learn.microsoft.com/dotnet/api/system.single)
