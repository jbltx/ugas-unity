# <a id="Jbltx_Ugas_Definitions_AreaDefinition"></a> Struct AreaDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

Area-of-effect application for an effect (SPEC §17.3): when [Enabled](Jbltx.Ugas.Definitions.AreaDefinition.md#Jbltx_Ugas_Definitions_AreaDefinition_Enabled), the effect is
applied to every spatial anchor matching the filter within the shape, resolved by a single §17.2
query at application time (a snapshot). Authored alongside the effect; consumed by
[ApplyAreaEffect(GameplayEffectDefinition, Vector3, ISpatialQueryProvider, int)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_ApplyAreaEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_UnityEngine_Vector3_Jbltx_Ugas_Spatial_ISpatialQueryProvider_System_Int32_).

```csharp
[Serializable]
public struct AreaDefinition
```


## Fields

### <a id="Jbltx_Ugas_Definitions_AreaDefinition_Affiliation"></a> Affiliation

```csharp
[Tooltip("Affiliation relative to the instigator (§17.2). Default ExcludeSelf: the instigator is not hit (§17.3).")]
public Affiliation Affiliation
```

#### Field Value

 [Affiliation](Jbltx.Ugas.Spatial.Affiliation.md)

### <a id="Jbltx_Ugas_Definitions_AreaDefinition_Enabled"></a> Enabled

```csharp
[Tooltip("When false, the effect applies to a single target (no area query).")]
public bool Enabled
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_AreaDefinition_ExcludeTags"></a> ExcludeTags

```csharp
[Tooltip("Target must own NONE of these tags.")]
public List<string> ExcludeTags
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_AreaDefinition_HalfAngleDeg"></a> HalfAngleDeg

```csharp
[Tooltip("Cone half-angle in degrees (Cone shape only).")]
public float HalfAngleDeg
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Definitions_AreaDefinition_MaxTargets"></a> MaxTargets

```csharp
[Tooltip("Cap on affected targets after nearest-first ordering (0 = unbounded).")]
public int MaxTargets
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Definitions_AreaDefinition_Radius"></a> Radius

```csharp
[Tooltip("Query radius; MAY be AttributeBased so an upgrade or stat scales it (§17.3).")]
public MagnitudeDefinition Radius
```

#### Field Value

 [MagnitudeDefinition](Jbltx.Ugas.Definitions.MagnitudeDefinition.md)

### <a id="Jbltx_Ugas_Definitions_AreaDefinition_RequireTags"></a> RequireTags

```csharp
[Tooltip("Target must own ALL of these tags (§7 hierarchical). Empty = no requirement.")]
public List<string> RequireTags
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_AreaDefinition_Shape"></a> Shape

```csharp
[Tooltip("Sphere (radius) or Cone (radius + half-angle). Cone requires provider OverlapCone support.")]
public AreaShape Shape
```

#### Field Value

 [AreaShape](Jbltx.Ugas.Definitions.AreaShape.md)
