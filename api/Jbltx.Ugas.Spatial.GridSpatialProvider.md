# <a id="Jbltx_Ugas_Spatial_GridSpatialProvider"></a> Class GridSpatialProvider

Namespace: [Jbltx.Ugas.Spatial](Jbltx.Ugas.Spatial.md)  

A uniform-grid [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md) (SPEC §17.6): anchors are bucketed by
<code>floor(position / cellSize)</code> at [Rebuild()](Jbltx.Ugas.Spatial.GridSpatialProvider.md#Jbltx_Ugas_Spatial_GridSpatialProvider_Rebuild) time, so radius queries scan only the
cells overlapping the query bounds rather than every anchor — the sub-linear acceleration §17.6
recommends, behind the same §17.2 interface as [SimpleSpatialProvider](Jbltx.Ugas.Spatial.SimpleSpatialProvider.md).

```csharp
public sealed class GridSpatialProvider : ISpatialQueryProvider
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GridSpatialProvider](Jbltx.Ugas.Spatial.GridSpatialProvider.md)

#### Implements

[ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

## Remarks

Results are identical to [SimpleSpatialProvider](Jbltx.Ugas.Spatial.SimpleSpatialProvider.md) for the same inputs — nearest-first
with the same creation-order tie-break (UgasController.CreationOrder) — so the two are interchangeable and parity-testable.
Positions are snapshotted at [Rebuild()](Jbltx.Ugas.Spatial.GridSpatialProvider.md#Jbltx_Ugas_Spatial_GridSpatialProvider_Rebuild) (driven by [Tick()](Jbltx.Ugas.Spatial.UgasSpatialWorld.md#Jbltx_Ugas_Spatial_UgasSpatialWorld_Tick)
on the ambient §10.6 cadence); queries between rebuilds see positions as of the last one (§17.6
bounded staleness). [Nearest(Vector3, int, in SpatialFilter)](Jbltx.Ugas.Spatial.GridSpatialProvider.md#Jbltx_Ugas_Spatial_GridSpatialProvider_Nearest_UnityEngine_Vector3_System_Int32_Jbltx_Ugas_Spatial_SpatialFilter__) is unbounded and scans all anchors — grid ring-expansion
for it is a follow-up. A DOTS/Burst backend is a further, profiling-driven optimization.

## Constructors

### <a id="Jbltx_Ugas_Spatial_GridSpatialProvider__ctor_System_Single_"></a> GridSpatialProvider\(float\)

```csharp
public GridSpatialProvider(float cellSize = 10)
```

#### Parameters

`cellSize` [float](https://learn.microsoft.com/dotnet/api/system.single)

## Properties

### <a id="Jbltx_Ugas_Spatial_GridSpatialProvider_RebuildCount"></a> RebuildCount

How many times [Rebuild()](Jbltx.Ugas.Spatial.GridSpatialProvider.md#Jbltx_Ugas_Spatial_GridSpatialProvider_Rebuild) has re-bucketed the whole index (a diagnostic).

```csharp
public int RebuildCount { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="Jbltx_Ugas_Spatial_GridSpatialProvider_Distance_UnityEngine_Vector3_UnityEngine_Vector3_"></a> Distance\(Vector3, Vector3\)

Straight-line distance between two world points, in engine units.

```csharp
public float Distance(Vector3 a, Vector3 b)
```

#### Parameters

`a` Vector3

`b` Vector3

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Spatial_GridSpatialProvider_Nearest_UnityEngine_Vector3_System_Int32_Jbltx_Ugas_Spatial_SpatialFilter__"></a> Nearest\(Vector3, int, in SpatialFilter\)

The <code class="paramref">count</code> nearest matching controllers to <code class="paramref">center</code>, nearest-first.

```csharp
public IReadOnlyList<UgasController> Nearest(Vector3 center, int count, in SpatialFilter filter)
```

#### Parameters

`center` Vector3

`count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`filter` [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

### <a id="Jbltx_Ugas_Spatial_GridSpatialProvider_OverlapCone_UnityEngine_Vector3_UnityEngine_Vector3_System_Single_System_Single_Jbltx_Ugas_Spatial_SpatialFilter__"></a> OverlapCone\(Vector3, Vector3, float, float, in SpatialFilter\)

Registered controllers within a cone from <code class="paramref">origin</code> along
<code class="paramref">direction</code> — inside <code class="paramref">radius</code> and within
<code class="paramref">halfAngleDeg</code> of the axis — matching <code class="paramref">filter</code>, nearest-first.

```csharp
public IReadOnlyList<UgasController> OverlapCone(Vector3 origin, Vector3 direction, float radius, float halfAngleDeg, in SpatialFilter filter)
```

#### Parameters

`origin` Vector3

`direction` Vector3

`radius` [float](https://learn.microsoft.com/dotnet/api/system.single)

`halfAngleDeg` [float](https://learn.microsoft.com/dotnet/api/system.single)

`filter` [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

### <a id="Jbltx_Ugas_Spatial_GridSpatialProvider_OverlapSphere_UnityEngine_Vector3_System_Single_Jbltx_Ugas_Spatial_SpatialFilter__"></a> OverlapSphere\(Vector3, float, in SpatialFilter\)

Registered controllers whose position lies within <code class="paramref">radius</code> of
<code class="paramref">center</code> and match <code class="paramref">filter</code>, nearest-first.

```csharp
public IReadOnlyList<UgasController> OverlapSphere(Vector3 center, float radius, in SpatialFilter filter)
```

#### Parameters

`center` Vector3

`radius` [float](https://learn.microsoft.com/dotnet/api/system.single)

`filter` [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

### <a id="Jbltx_Ugas_Spatial_GridSpatialProvider_Rebuild"></a> Rebuild\(\)

Re-buckets every anchor from its current position (§17.6); also captures registration order for the tie-break.

```csharp
public void Rebuild()
```

### <a id="Jbltx_Ugas_Spatial_GridSpatialProvider_Register_Jbltx_Ugas_Runtime_UgasController_"></a> Register\(UgasController\)

Registers an anchor and buckets it at its current position, so queries see it before the next [Rebuild()](Jbltx.Ugas.Spatial.GridSpatialProvider.md#Jbltx_Ugas_Spatial_GridSpatialProvider_Rebuild).

```csharp
public void Register(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Spatial_GridSpatialProvider_Unregister_Jbltx_Ugas_Runtime_UgasController_"></a> Unregister\(UgasController\)

Removes a controller from the spatial index.

```csharp
public void Unregister(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)
