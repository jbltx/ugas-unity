# <a id="Jbltx_Ugas_Definitions_RegionDefinition"></a> Class RegionDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

Authored data for a zone/region (SPEC §17.4): a standing volume that grants Gameplay Tags to the
GCs whose anchor is inside it and removes them on exit. This asset holds the shape + the tags to
grant; the world placement (origin) is supplied at runtime by
[SpatialRegion](Jbltx.Ugas.Spatial.SpatialRegion.md). Gameplay reacts to the granted tags — a
<code>Zone.Hazard.Fire</code> tag gates a burning effect, a <code>Biome.Snow</code> tag gates cold exposure
(§16.2) — never to the region directly (§3.1: state flows through tags and effects).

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

### <a id="Jbltx_Ugas_Definitions_RegionDefinition_GrantedTags"></a> GrantedTags

```csharp
public IReadOnlyList<string> GrantedTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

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
