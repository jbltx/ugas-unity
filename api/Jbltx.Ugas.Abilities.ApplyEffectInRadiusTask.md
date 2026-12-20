# <a id="Jbltx_Ugas_Abilities_ApplyEffectInRadiusTask"></a> Class ApplyEffectInRadiusTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

The spatial ability task (SPEC §10.3 / §17.3): on its first evaluation it applies an effect to
every actor within a radius of the instigator, skipping anyone owning the ignore tag, then
completes. This is the runtime behind an authored <code>ApplyEffectToActorsInRadius</code> task — e.g.
the Barbarian Whirlwind striking every enemy in range with its damage effect.

```csharp
public sealed class ApplyEffectInRadiusTask : AbilityTaskBase, IAbilityTask
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md) ← 
[ApplyEffectInRadiusTask](Jbltx.Ugas.Abilities.ApplyEffectInRadiusTask.md)

#### Implements

[IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

## Remarks

The target set is a single §17.2 query at execution time (a snapshot); each hit receives the
effect through the normal §9 pipeline. If the instigator has no spatial provider, effect, or the
effect can't be resolved, the task completes as a no-op rather than hanging the ability.

## Constructors

### <a id="Jbltx_Ugas_Abilities_ApplyEffectInRadiusTask__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Spatial_ISpatialQueryProvider_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Single_System_String_System_Int32_System_Single_System_Int32_"></a> ApplyEffectInRadiusTask\(UgasController, ISpatialQueryProvider, GameplayEffectDefinition, float, string, int, float, int\)

```csharp
public ApplyEffectInRadiusTask(UgasController instigator, ISpatialQueryProvider provider, GameplayEffectDefinition effect, float radius, string ignoreTag, int level, float tickInterval = 0, int priority = 0)
```

#### Parameters

`instigator` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`radius` [float](https://learn.microsoft.com/dotnet/api/system.single)

`ignoreTag` [string](https://learn.microsoft.com/dotnet/api/system.string)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Abilities_ApplyEffectInRadiusTask__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Spatial_ISpatialQueryProvider_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Single_Jbltx_Ugas_Spatial_SpatialFilter_System_Int32_System_Single_System_Int32_"></a> ApplyEffectInRadiusTask\(UgasController, ISpatialQueryProvider, GameplayEffectDefinition, float, SpatialFilter, int, float, int\)

With the §10.8 filter: <code class="paramref">filter</code>'s tags and <code>Affiliation</code> (relative to the instigator,
default ExcludeSelf, so the instigator is never hit by default). Its <code>Querier</code> is set here.

```csharp
public ApplyEffectInRadiusTask(UgasController instigator, ISpatialQueryProvider provider, GameplayEffectDefinition effect, float radius, SpatialFilter filter, int level, float tickInterval = 0, int priority = 0)
```

#### Parameters

`instigator` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`radius` [float](https://learn.microsoft.com/dotnet/api/system.single)

`filter` [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_ApplyEffectInRadiusTask_Activation"></a> Activation

The activation stream of the activation that runs this task (§9.5 rule 3); null: none.

```csharp
public ActivationStream Activation { get; set; }
```

#### Property Value

 [ActivationStream](Jbltx.Ugas.Runtime.ActivationStream.md)

### <a id="Jbltx_Ugas_Abilities_ApplyEffectInRadiusTask_LastAffected"></a> LastAffected

The set affected by the most recent execution (for inspection/tests); empty until it runs.

```csharp
public IReadOnlyList<UgasController> LastAffected { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

### <a id="Jbltx_Ugas_Abilities_ApplyEffectInRadiusTask_SourceAbility"></a> SourceAbility

The <code>Name</code> of the ability that runs this task: the <code>SourceAbility</code> of what it applies (§10.8, §9.9).

```csharp
public string SourceAbility { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Abilities_ApplyEffectInRadiusTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public override string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_ApplyEffectInRadiusTask_OnActivate"></a> OnActivate\(\)

Called once on Ready → Active. An instantaneous task does its work and completes here.

```csharp
protected override void OnActivate()
```
