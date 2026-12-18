# <a id="Jbltx_Ugas_Definitions_RegionDefinition"></a> Class RegionDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

Authored data for a zone/region (SPEC §17.4): a standing volume that applies Gameplay Effects to
the GCs whose anchor is inside it and removes them on exit. On entry it applies each of its
[AppliedEffects](Jbltx.Ugas.Definitions.RegionDefinition.md#Jbltx_Ugas_Definitions_RegionDefinition_AppliedEffects) in listed order, then one runtime-generated Infinite effect granting
[GrantedTags](Jbltx.Ugas.Definitions.RegionDefinition.md#Jbltx_Ugas_Definitions_RegionDefinition_GrantedTags) (§9.7). A region MUST declare at least one of the two
([IsValid](Jbltx.Ugas.Definitions.RegionDefinition.md#Jbltx_Ugas_Definitions_RegionDefinition_IsValid)). The world placement (origin) is supplied at runtime by
[SpatialRegion](Jbltx.Ugas.Spatial.SpatialRegion.md).

```csharp
[CreateAssetMenu(menuName = "UGAS/Region", fileName = "RegionDefinition")]
public sealed class RegionDefinition : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[RegionDefinition](Jbltx.Ugas.Definitions.RegionDefinition.md)

## Properties

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_AppliedEffects"></a> AppliedEffects

Effects applied to a GC on entry, in listed order, and removed on exit (§17.4).

```csharp
public IReadOnlyList<GameplayEffectDefinition> AppliedEffects { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)\>

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_ExcludeTags"></a> ExcludeTags

```csharp
public IReadOnlyList<string> ExcludeTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_GrantedTags"></a> GrantedTags

```csharp
public IReadOnlyList<string> GrantedTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_HalfExtents"></a> HalfExtents

```csharp
public Vector3 HalfExtents { get; }
```

#### Property Value

 Vector3

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_HasZeroOrientation"></a> HasZeroOrientation

True when the authored orientation is the zero quaternion: an authoring error on a Box (§17.4).

```csharp
public bool HasZeroOrientation { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_IsValid"></a> IsValid

§17.4: a region MUST declare at least one of <code>AppliedEffects</code> and <code>GrantedTags</code>.

```csharp
public bool IsValid { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_Orientation"></a> Orientation

The box orientation, normalised to unit length (§17.4). The zero quaternion reads as identity here;
on a Box it is an authoring error (see [HasZeroOrientation](Jbltx.Ugas.Definitions.RegionDefinition.md#Jbltx_Ugas_Definitions_RegionDefinition_HasZeroOrientation)), refused when the region is placed.

```csharp
public Quaternion Orientation { get; }
```

#### Property Value

 Quaternion

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_P0"></a> P0

```csharp
public Vector3 P0 { get; }
```

#### Property Value

 Vector3

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_P1"></a> P1

```csharp
public Vector3 P1 { get; }
```

#### Property Value

 Vector3

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_Radius"></a> Radius

```csharp
public float Radius { get; }
```

#### Property Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_RegionName"></a> RegionName

```csharp
public string RegionName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_RequireTags"></a> RequireTags

```csharp
public IReadOnlyList<string> RequireTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_Shape"></a> Shape

```csharp
public RegionShape Shape { get; }
```

#### Property Value

 [RegionShape](Jbltx.Ugas.Definitions.RegionShape.md)

## Methods

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_Populate_System_String_Jbltx_Ugas_Definitions_RegionShape_System_Single_System_Collections_Generic_List_System_String__"></a> Populate\(string, RegionShape, float, List<string\>\)

Populates the asset (editor importer / authoring / tests).

```csharp
public void Populate(string regionName, RegionShape shape, float radius, List<string> grantedTags)
```

#### Parameters

`regionName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`shape` [RegionShape](Jbltx.Ugas.Definitions.RegionShape.md)

`radius` [float](https://learn.microsoft.com/dotnet/api/system.single)

`grantedTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_SetAppliedEffects_System_Collections_Generic_List_Jbltx_Ugas_Definitions_GameplayEffectDefinition__"></a> SetAppliedEffects\(List<GameplayEffectDefinition\>\)

Sets the effects applied on entry, in order (§17.4).

```csharp
public void SetAppliedEffects(List<GameplayEffectDefinition> appliedEffects)
```

#### Parameters

`appliedEffects` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)\>

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_SetBox_UnityEngine_Vector3_UnityEngine_Quaternion_"></a> SetBox\(Vector3, Quaternion\)

Sets the Box shape fields (§17.4).

```csharp
public void SetBox(Vector3 halfExtents, Quaternion orientation)
```

#### Parameters

`halfExtents` Vector3

`orientation` Quaternion

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_SetCapsule_UnityEngine_Vector3_UnityEngine_Vector3_"></a> SetCapsule\(Vector3, Vector3\)

Sets the Capsule end points, as offsets from the region's Origin (§17.4).

```csharp
public void SetCapsule(Vector3 p0, Vector3 p1)
```

#### Parameters

`p0` Vector3

`p1` Vector3

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_SetFilter_System_Collections_Generic_List_System_String__System_Collections_Generic_List_System_String__"></a> SetFilter\(List<string\>, List<string\>\)

Sets the region's §17.2 filter; only RequireTags and ExcludeTags apply to a region (§17.4).

```csharp
public void SetFilter(List<string> requireTags, List<string> excludeTags)
```

#### Parameters

`requireTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`excludeTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>
