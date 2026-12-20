# <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask"></a> Class ApplyEffectToTargetTask

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Applies an effect to one target (SPEC §10.8 <code>ApplyEffectToTarget</code>), with the instigator as source
(§9.4.2). The target is selected when the task activates, by the first §10.8 rule that applies:

<ol><li><b>Supplied target.</b> When the activation carries target data (§4.5), that target is the only
candidate: it is selected when it passes the filter and is within range, otherwise nothing is selected and
rule 2 does not apply.</li><li><b>Nearest candidate.</b> Without target data, the first result of <code>Nearest(ownerAnchor, 1, filter)</code>
(§17.2) that lies within range.</li></ol>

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

The filter is the task's <code>RequireTags</code>, <code>ExcludeTags</code> and <code>Affiliation</code>, relative to the
instigator and <code>ExcludeSelf</code> by default, so the instigator never matches unless the data asks for it.
Range is the task's <code>MaxRange</code>, falling back to the ability's; 0 or neither means unbounded. If no
target is selected nothing is applied, and the task completes either way, so the sequence continues.

## Constructors

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Spatial_ISpatialQueryProvider_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Single_System_String_System_String_System_Int32_System_Single_System_Int32_"></a> ApplyEffectToTargetTask\(UgasController, ISpatialQueryProvider, GameplayEffectDefinition, float, string, string, int, float, int\)

Legacy form: one required and one excluded tag, nearest selection, default affiliation.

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

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Spatial_ISpatialQueryProvider_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Single_Jbltx_Ugas_Spatial_SpatialFilter_Jbltx_Ugas_Runtime_UgasController_System_Int32_System_Single_System_Int32_"></a> ApplyEffectToTargetTask\(UgasController, ISpatialQueryProvider, GameplayEffectDefinition, float, SpatialFilter, UgasController, int, float, int\)

```csharp
public ApplyEffectToTargetTask(UgasController instigator, ISpatialQueryProvider provider, GameplayEffectDefinition effect, float range, SpatialFilter filter, UgasController suppliedTarget, int level, float tickInterval = 0, int priority = 0)
```

#### Parameters

`instigator` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`range` [float](https://learn.microsoft.com/dotnet/api/system.single)

The resolved range (task's, else ability's); 0 or less = unbounded.

`filter` [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)

Tags and Affiliation; its Querier is set to <code class="paramref">instigator</code> here.

`suppliedTarget` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

The activation's target data (§4.5), or null.

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`tickInterval` [float](https://learn.microsoft.com/dotnet/api/system.single)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask_Activation"></a> Activation

The activation stream of the activation that runs this task (§9.5 rule 3); null: none.

```csharp
public ActivationStream Activation { get; set; }
```

#### Property Value

 [ActivationStream](Jbltx.Ugas.Runtime.ActivationStream.md)

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask_LastTarget"></a> LastTarget

The controller hit by the most recent execution, or null if none was selected (for inspection/tests).

```csharp
public UgasController LastTarget { get; }
```

#### Property Value

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask_SourceAbility"></a> SourceAbility

The <code>Name</code> of the ability that runs this task: the <code>SourceAbility</code> of what it applies (§10.8, §9.9).

```csharp
public string SourceAbility { get; set; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask_Type"></a> Type

Task type identifier (matches the schema <code>Type</code>).

```csharp
public override string Type { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Abilities_ApplyEffectToTargetTask_OnActivate"></a> OnActivate\(\)

Called once on Ready → Active. An instantaneous task does its work and completes here.

```csharp
protected override void OnActivate()
```
