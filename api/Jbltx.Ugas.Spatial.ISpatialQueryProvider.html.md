# <a id="Jbltx_Ugas_Spatial_ISpatialQueryProvider"></a> Interface ISpatialQueryProvider

Namespace: [Jbltx.Ugas.Spatial](Jbltx.Ugas.Spatial.md)  

The spatial query contract (SPEC §17.2): the engine seam that answers distance / overlap /
nearest queries over the spatially-present controllers registered with it. UGAS defines this
contract; the implementation supplies the index. This package ships a baseline
[SimpleSpatialProvider](Jbltx.Ugas.Spatial.SimpleSpatialProvider.md); a uniform-grid / DOTS-accelerated provider is the optional
follow-up (§17.6), swappable behind this interface.

```csharp
public interface ISpatialQueryProvider
```

## Remarks

A controller is a spatial anchor (§17.1) only while registered; its position is read live from
its transform. Results are ordered nearest-first with a deterministic tie-break (§17.2 rule 3),
so queries are reproducible for predicted spatial gameplay (§17.7).

## Methods

### <a id="Jbltx_Ugas_Spatial_ISpatialQueryProvider_Distance_UnityEngine_Vector3_UnityEngine_Vector3_"></a> Distance\(Vector3, Vector3\)

Straight-line distance between two world points, in engine units.

```csharp
float Distance(Vector3 a, Vector3 b)
```

#### Parameters

`a` Vector3

`b` Vector3

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Spatial_ISpatialQueryProvider_Nearest_UnityEngine_Vector3_System_Int32_Jbltx_Ugas_Spatial_SpatialFilter__"></a> Nearest\(Vector3, int, in SpatialFilter\)

The <code class="paramref">count</code> nearest matching controllers to <code class="paramref">center</code>, nearest-first.

```csharp
IReadOnlyList<UgasController> Nearest(Vector3 center, int count, in SpatialFilter filter)
```

#### Parameters

`center` Vector3

`count` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`filter` [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

### <a id="Jbltx_Ugas_Spatial_ISpatialQueryProvider_OverlapCone_UnityEngine_Vector3_UnityEngine_Vector3_System_Single_System_Single_Jbltx_Ugas_Spatial_SpatialFilter__"></a> OverlapCone\(Vector3, Vector3, float, float, in SpatialFilter\)

Registered controllers within a cone from <code class="paramref">origin</code> along
<code class="paramref">direction</code> — inside <code class="paramref">radius</code> and within
<code class="paramref">halfAngleDeg</code> of the axis — matching <code class="paramref">filter</code>, nearest-first.

```csharp
IReadOnlyList<UgasController> OverlapCone(Vector3 origin, Vector3 direction, float radius, float halfAngleDeg, in SpatialFilter filter)
```

#### Parameters

`origin` Vector3

`direction` Vector3

`radius` [float](https://learn.microsoft.com/dotnet/api/system.single)

`halfAngleDeg` [float](https://learn.microsoft.com/dotnet/api/system.single)

`filter` [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

### <a id="Jbltx_Ugas_Spatial_ISpatialQueryProvider_OverlapSphere_UnityEngine_Vector3_System_Single_Jbltx_Ugas_Spatial_SpatialFilter__"></a> OverlapSphere\(Vector3, float, in SpatialFilter\)

Registered controllers whose position lies within <code class="paramref">radius</code> of
<code class="paramref">center</code> and match <code class="paramref">filter</code>, nearest-first.

```csharp
IReadOnlyList<UgasController> OverlapSphere(Vector3 center, float radius, in SpatialFilter filter)
```

#### Parameters

`center` Vector3

`radius` [float](https://learn.microsoft.com/dotnet/api/system.single)

`filter` [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

### <a id="Jbltx_Ugas_Spatial_ISpatialQueryProvider_Rebuild"></a> Rebuild\(\)

Refreshes the index from anchors' current positions, on the ambient §10.6 cadence (typically
once per [Tick()](Jbltx.Ugas.Spatial.UgasSpatialWorld.md#Jbltx_Ugas_Spatial_UgasSpatialWorld_Tick)). An index-based provider (e.g. a grid) re-buckets
here; a provider that reads positions live at query time no-ops. Queries between refreshes may
see positions as of the last refresh (§17.6 bounded staleness).

```csharp
void Rebuild()
```

### <a id="Jbltx_Ugas_Spatial_ISpatialQueryProvider_Register_Jbltx_Ugas_Runtime_UgasController_"></a> Register\(UgasController\)

Registers a controller as spatially present (an anchor, §17.1).

```csharp
void Register(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Spatial_ISpatialQueryProvider_Unregister_Jbltx_Ugas_Runtime_UgasController_"></a> Unregister\(UgasController\)

Removes a controller from the spatial index.

```csharp
void Unregister(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)
