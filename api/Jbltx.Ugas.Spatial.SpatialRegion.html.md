# <a id="Jbltx_Ugas_Spatial_SpatialRegion"></a> Class SpatialRegion

Namespace: [Jbltx.Ugas.Spatial](Jbltx.Ugas.Spatial.md)  

A placed region (SPEC §17.4): binds a [RegionDefinition](Jbltx.Ugas.Definitions.RegionDefinition.md) to a world origin and
tracks occupancy. Each [Evaluate(ISpatialQueryProvider)](Jbltx.Ugas.Spatial.SpatialRegion.md#Jbltx_Ugas_Spatial_SpatialRegion_Evaluate_Jbltx_Ugas_Spatial_ISpatialQueryProvider_) is a standing §17.2 query — a GC that entered the
volume is granted the region's tags; a GC that left has them removed. Grants go through the §7.2
reference-counted container, so a GC inside two overlapping regions granting the same tag holds
it once per region and keeps it until it leaves both.

```csharp
public sealed class SpatialRegion
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpatialRegion](Jbltx.Ugas.Spatial.SpatialRegion.md)

## Remarks

Re-evaluate on the ambient §10.6 spatial cadence (50–100 ms is enough for entry/exit); an engine
binding MAY instead drive it from trigger-volume callbacks provided the grant/remove semantics
match. Region-granted tags are derived from occupancy and MUST NOT be persisted (§14) — on load,
re-evaluate and the correct tags are re-granted. Current limitations (follow-ups): the region
acts on every spatial GC in range (a §17.2 filter to restrict membership by tag shares the
shared-registry story with area filters); Box/Capsule shapes resolve as a bounding sphere until
the provider gains those overlaps.

## Constructors

### <a id="Jbltx_Ugas_Spatial_SpatialRegion__ctor_Jbltx_Ugas_Definitions_RegionDefinition_UnityEngine_Vector3_"></a> SpatialRegion\(RegionDefinition, Vector3\)

```csharp
public SpatialRegion(RegionDefinition definition, Vector3 origin)
```

#### Parameters

`definition` [RegionDefinition](Jbltx.Ugas.Definitions.RegionDefinition.md)

`origin` Vector3

## Properties

### <a id="Jbltx_Ugas_Spatial_SpatialRegion_Definition"></a> Definition

The definition this region was placed from.

```csharp
public RegionDefinition Definition { get; }
```

#### Property Value

 [RegionDefinition](Jbltx.Ugas.Definitions.RegionDefinition.md)

### <a id="Jbltx_Ugas_Spatial_SpatialRegion_Occupants"></a> Occupants

The GCs currently inside the region, as of the last [Evaluate(ISpatialQueryProvider)](Jbltx.Ugas.Spatial.SpatialRegion.md#Jbltx_Ugas_Spatial_SpatialRegion_Evaluate_Jbltx_Ugas_Spatial_ISpatialQueryProvider_).

```csharp
public IReadOnlyCollection<UgasController> Occupants { get; }
```

#### Property Value

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

### <a id="Jbltx_Ugas_Spatial_SpatialRegion_Origin"></a> Origin

The region's world placement (its shape's centre); may be moved between evaluations.

```csharp
public Vector3 Origin { get; set; }
```

#### Property Value

 Vector3

## Methods

### <a id="Jbltx_Ugas_Spatial_SpatialRegion_Evaluate_Jbltx_Ugas_Spatial_ISpatialQueryProvider_"></a> Evaluate\(ISpatialQueryProvider\)

Re-computes occupancy against <code class="paramref">provider</code> and reconciles tag grants: grants
the region's tags to GCs that just entered and removes them from GCs that just left.

```csharp
public void Evaluate(ISpatialQueryProvider provider)
```

#### Parameters

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)
