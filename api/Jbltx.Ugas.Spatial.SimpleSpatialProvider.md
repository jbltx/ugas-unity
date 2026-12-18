# <a id="Jbltx_Ugas_Spatial_SimpleSpatialProvider"></a> Class SimpleSpatialProvider

Namespace: [Jbltx.Ugas.Spatial](Jbltx.Ugas.Spatial.md)  

The baseline [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md) (SPEC §17.2): a correct O(n) linear scan over
registered controllers. Positions are read live from each controller's transform at query time,
so it never holds stale coordinates. Results are ordered nearest-first with a deterministic
tie-break by controller creation order ([CreationOrder](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_CreationOrder)) — reproducible across runs, satisfying §17.7's stability
requirement for predicted target selection.

```csharp
public sealed class SimpleSpatialProvider : ISpatialQueryProvider
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SimpleSpatialProvider](Jbltx.Ugas.Spatial.SimpleSpatialProvider.md)

#### Implements

[ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

## Remarks

This is the reference behaviour, not the fast path: §17.6 permits a full scan for small worlds
and names a uniform grid / spatial hash as the acceleration structure for large ones. A
grid- and DOTS-accelerated provider is the optional follow-up, swappable behind this same
interface (mirroring the managed↔DOTS <code>AttributeKernel</code> split). Query scratch buffers are
reused, so steady-state queries allocate nothing.

## Properties

### <a id="Jbltx_Ugas_Spatial_SimpleSpatialProvider_Anchors"></a> Anchors

Registered anchors, in registration order. Primarily for tests/inspection.

```csharp
public IReadOnlyList<UgasController> Anchors { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

## Methods

### <a id="Jbltx_Ugas_Spatial_SimpleSpatialProvider_Distance_UnityEngine_Vector3_UnityEngine_Vector3_"></a> Distance\(Vector3, Vector3\)

Straight-line distance between two world points, in engine units.

```csharp
public float Distance(Vector3 a, Vector3 b)
```

#### Parameters

`a` Vector3

`b` Vector3

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Spatial_SimpleSpatialProvider_Nearest_UnityEngine_Vector3_System_Int32_Jbltx_Ugas_Spatial_SpatialFilter__"></a> Nearest\(Vector3, int, in SpatialFilter\)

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

### <a id="Jbltx_Ugas_Spatial_SimpleSpatialProvider_OverlapCone_UnityEngine_Vector3_UnityEngine_Vector3_System_Single_System_Single_Jbltx_Ugas_Spatial_SpatialFilter__"></a> OverlapCone\(Vector3, Vector3, float, float, in SpatialFilter\)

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

### <a id="Jbltx_Ugas_Spatial_SimpleSpatialProvider_OverlapSphere_UnityEngine_Vector3_System_Single_Jbltx_Ugas_Spatial_SpatialFilter__"></a> OverlapSphere\(Vector3, float, in SpatialFilter\)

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

### <a id="Jbltx_Ugas_Spatial_SimpleSpatialProvider_Rebuild"></a> Rebuild\(\)

No-op: this provider reads positions live at query time, so there is no index to refresh.

```csharp
public void Rebuild()
```

### <a id="Jbltx_Ugas_Spatial_SimpleSpatialProvider_Register_Jbltx_Ugas_Runtime_UgasController_"></a> Register\(UgasController\)

Registers a controller as spatially present (an anchor, §17.1).

```csharp
public void Register(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Spatial_SimpleSpatialProvider_Unregister_Jbltx_Ugas_Runtime_UgasController_"></a> Unregister\(UgasController\)

Removes a controller from the spatial index.

```csharp
public void Unregister(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)
