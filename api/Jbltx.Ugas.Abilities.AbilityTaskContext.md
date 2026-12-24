# <a id="Jbltx_Ugas_Abilities_AbilityTaskContext"></a> Struct AbilityTaskContext

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

The execution context a task needs beyond its authored definition (SPEC §10): the instigating
controller, the spatial provider it queries (§17), the ability level, the activation's target data
(§4.5) and the ability's <code>MaxRange</code> (§8.7). Supplied by <code>GameplayAbility.OnActivate</code>;
<code>default</code> for context-free tasks.

```csharp
public readonly struct AbilityTaskContext
```


## Constructors

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Spatial_ISpatialQueryProvider_System_Int32_"></a> AbilityTaskContext\(UgasController, ISpatialQueryProvider, int\)

```csharp
public AbilityTaskContext(UgasController instigator, ISpatialQueryProvider provider, int level)
```

#### Parameters

`instigator` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Spatial_ISpatialQueryProvider_System_Int32_Jbltx_Ugas_Runtime_UgasController_System_Single_"></a> AbilityTaskContext\(UgasController, ISpatialQueryProvider, int, UgasController, float\)

```csharp
public AbilityTaskContext(UgasController instigator, ISpatialQueryProvider provider, int level, UgasController target, float abilityMaxRange)
```

#### Parameters

`instigator` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`target` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`abilityMaxRange` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Spatial_ISpatialQueryProvider_System_Int32_Jbltx_Ugas_Runtime_UgasController_System_Single_System_String_Jbltx_Ugas_Runtime_ActivationStream_System_Nullable_Jbltx_Ugas_Spatial_Affiliation__"></a> AbilityTaskContext\(UgasController, ISpatialQueryProvider, int, UgasController, float, string, ActivationStream, Affiliation?\)

```csharp
public AbilityTaskContext(UgasController instigator, ISpatialQueryProvider provider, int level, UgasController target, float abilityMaxRange, string sourceAbility, ActivationStream activation, Affiliation? abilityTarget)
```

#### Parameters

`instigator` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`target` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`abilityMaxRange` [float](https://learn.microsoft.com/dotnet/api/system.single)

`sourceAbility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`activation` [ActivationStream](Jbltx.Ugas.Runtime.ActivationStream.md)

`abilityTarget` [Affiliation](Jbltx.Ugas.Spatial.Affiliation.md)?

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Spatial_ISpatialQueryProvider_System_Int32_Jbltx_Ugas_Runtime_UgasController_System_Single_System_String_"></a> AbilityTaskContext\(UgasController, ISpatialQueryProvider, int, UgasController, float, string\)

```csharp
public AbilityTaskContext(UgasController instigator, ISpatialQueryProvider provider, int level, UgasController target, float abilityMaxRange, string sourceAbility)
```

#### Parameters

`instigator` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`target` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`abilityMaxRange` [float](https://learn.microsoft.com/dotnet/api/system.single)

`sourceAbility` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Spatial_ISpatialQueryProvider_System_Int32_Jbltx_Ugas_Runtime_UgasController_System_Single_System_String_Jbltx_Ugas_Runtime_ActivationStream_"></a> AbilityTaskContext\(UgasController, ISpatialQueryProvider, int, UgasController, float, string, ActivationStream\)

```csharp
public AbilityTaskContext(UgasController instigator, ISpatialQueryProvider provider, int level, UgasController target, float abilityMaxRange, string sourceAbility, ActivationStream activation)
```

#### Parameters

`instigator` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`target` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`abilityMaxRange` [float](https://learn.microsoft.com/dotnet/api/system.single)

`sourceAbility` [string](https://learn.microsoft.com/dotnet/api/system.string)

`activation` [ActivationStream](Jbltx.Ugas.Runtime.ActivationStream.md)

## Fields

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext_AbilityMaxRange"></a> AbilityMaxRange

The ability's <code>MaxRange</code> (§8.7), the fallback of a task's own; 0 = unbounded.

```csharp
public readonly float AbilityMaxRange
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext_AbilityTarget"></a> AbilityTarget

The ability's <code>target</code> (§8.7), the fallback of a task's own <code>Affiliation</code> (§10.8); null = none.

```csharp
public readonly Affiliation? AbilityTarget
```

#### Field Value

 [Affiliation](Jbltx.Ugas.Spatial.Affiliation.md)?

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext_Activation"></a> Activation

The activation stream of the activation whose tasks these are (§9.5 rule 3): what they apply takes its seed from it.

```csharp
public readonly ActivationStream Activation
```

#### Field Value

 [ActivationStream](Jbltx.Ugas.Runtime.ActivationStream.md)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext_Instigator"></a> Instigator

```csharp
public readonly UgasController Instigator
```

#### Field Value

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext_Level"></a> Level

```csharp
public readonly int Level
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext_Provider"></a> Provider

```csharp
public readonly ISpatialQueryProvider Provider
```

#### Field Value

 [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext_SourceAbility"></a> SourceAbility

The <code>Name</code> of the ability whose tasks these are: the <code>SourceAbility</code> of what they apply (§10.8, §9.9).

```csharp
public readonly string SourceAbility
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskContext_Target"></a> Target

The target the activation carries (§4.5), or null: the supplied target of §10.8 rule 1.

```csharp
public readonly UgasController Target
```

#### Field Value

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)
