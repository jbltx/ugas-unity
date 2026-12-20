# <a id="Jbltx_Ugas_Spatial_SpatialRegion"></a> Class SpatialRegion

Namespace: [Jbltx.Ugas.Spatial](Jbltx.Ugas.Spatial.md)  

A placed region (SPEC §17.4): binds a [RegionDefinition](Jbltx.Ugas.Definitions.RegionDefinition.md) to a world origin and
tracks occupancy. Occupancy is a standing §17.2 query: the anchors inside the shape (surface
included) that match the region's <code>RequireTags</code>/<code>ExcludeTags</code> filter. A GC that entered
gets each of the region's <code>AppliedEffects</code>, in listed order, then the region's own generated
Infinite effect for <code>GrantedTags</code> (§9.7). A GC that left loses exactly the instances this
region applied to it, not other instances of the same effects. Tags follow the §7.2
reference-counted container, so a GC inside two overlapping regions granting the same tag holds
it once per region and keeps it until it leaves both.

```csharp
public sealed class SpatialRegion
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpatialRegion](Jbltx.Ugas.Spatial.SpatialRegion.md)

## Remarks

Shapes: <code>Sphere</code> is <code>OverlapSphere(Origin, Radius)</code>; <code>Box</code> is an oriented box of
<code>HalfExtents</code> centred on <code>Origin</code>; <code>Capsule</code> is the anchors within <code>Radius</code> of the
segment <code>Origin + P0</code> to <code>Origin + P1</code>. A point exactly on the surface is inside.

<p>
[Tick()](Jbltx.Ugas.Spatial.UgasSpatialWorld.md#Jbltx_Ugas_Spatial_UgasSpatialWorld_Tick) evaluates all regions together so that every entry, across all
regions, is processed before any exit (§17.4). [Evaluate(ISpatialQueryProvider)](Jbltx.Ugas.Spatial.SpatialRegion.md#Jbltx_Ugas_Spatial_SpatialRegion_Evaluate_Jbltx_Ugas_Spatial_ISpatialQueryProvider_) runs both phases for this
region alone. A snapshot saves the instances a region applied and the GC's membership (§14.2); a restore
makes the GC a member again with no evaluation (§14.4 step 4).
</p>
<p>
Applications are made at level 1 with no instigator (§17.4). One that fails (§9.1) is not retried
while the GC stays inside. [Release()](Jbltx.Ugas.Spatial.SpatialRegion.md#Jbltx_Ugas_Spatial_SpatialRegion_Release) removes every instance from the GCs inside, for a
region that is removed or unloaded.
</p>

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

### <a id="Jbltx_Ugas_Spatial_SpatialRegion_IsReleased"></a> IsReleased

Re-computes occupancy for this region alone: entries, then exits.

```csharp
public bool IsReleased { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Spatial_SpatialRegion_Occupants"></a> Occupants

The GCs currently inside the region, as of the last evaluation.

```csharp
public IReadOnlyCollection<UgasController> Occupants { get; }
```

#### Property Value

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

### <a id="Jbltx_Ugas_Spatial_SpatialRegion_Origin"></a> Origin

The region's world placement (§17.4 <code>Origin</code>); may be moved between evaluations.

```csharp
public Vector3 Origin { get; set; }
```

#### Property Value

 Vector3

## Methods

### <a id="Jbltx_Ugas_Spatial_SpatialRegion_ContainsPoint_UnityEngine_Vector3_"></a> ContainsPoint\(Vector3\)

Whether a world point is inside the region's shape; a point on the surface is inside (§17.2).

```csharp
public bool ContainsPoint(Vector3 point)
```

#### Parameters

`point` Vector3

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Spatial_SpatialRegion_Evaluate_Jbltx_Ugas_Spatial_ISpatialQueryProvider_"></a> Evaluate\(ISpatialQueryProvider\)

```csharp
public void Evaluate(ISpatialQueryProvider provider)
```

#### Parameters

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

### <a id="Jbltx_Ugas_Spatial_SpatialRegion_Release"></a> Release\(\)

Removes every instance this region applied from the GCs still inside, in GC creation order, and
empties the occupancy. Called when the region is removed from its world or its scene unloads.

```csharp
public void Release()
```
