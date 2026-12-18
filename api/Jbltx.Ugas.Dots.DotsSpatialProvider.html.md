# <a id="Jbltx_Ugas_Dots_DotsSpatialProvider"></a> Class DotsSpatialProvider

Namespace: [Jbltx.Ugas.Dots](Jbltx.Ugas.Dots.md)  

A Burst-accelerated [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md) (SPEC §17.6): anchor positions are packed
into a native array at [Rebuild()](Jbltx.Ugas.Dots.DotsSpatialProvider.md#Jbltx_Ugas_Dots_DotsSpatialProvider_Rebuild), and each overlap query runs a <code>[BurstCompile]</code>
job that culls them geometrically in tight, GC-free, vectorised code. A managed post-step then
applies the §7 tag filter and orders results — nearest-first with the same registration-order
tie-break as [SimpleSpatialProvider](Jbltx.Ugas.Spatial.SimpleSpatialProvider.md), so the two are interchangeable and parity-tested.

```csharp
public sealed class DotsSpatialProvider : ISpatialQueryProvider, IDisposable
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DotsSpatialProvider](Jbltx.Ugas.Dots.DotsSpatialProvider.md)

#### Implements

[ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md), 
[IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)

## Remarks

The whole assembly compiles only when <code>com.unity.entities</code> is present (asmdef
<code>defineConstraints: ["UGAS_DOTS"]</code>), so the managed grid/simple providers remain the default
with no hard dependency. This provider owns a persistent [NativeArray<T>](https://docs.unity.com/en-us/engine/6000.3/script-reference/unity/collections/nativearray1): dispose it
(it implements [IDisposable](https://learn.microsoft.com/dotnet/api/system.idisposable)) when done. Its win is at large anchor counts; below that
the managed [GridSpatialProvider](Jbltx.Ugas.Spatial.GridSpatialProvider.md) is simpler and comparable.

## Methods

### <a id="Jbltx_Ugas_Dots_DotsSpatialProvider_Dispose"></a> Dispose\(\)

Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.

```csharp
public void Dispose()
```

### <a id="Jbltx_Ugas_Dots_DotsSpatialProvider_Distance_UnityEngine_Vector3_UnityEngine_Vector3_"></a> Distance\(Vector3, Vector3\)

Straight-line distance between two world points, in engine units.

```csharp
public float Distance(Vector3 a, Vector3 b)
```

#### Parameters

`a` Vector3

`b` Vector3

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Dots_DotsSpatialProvider_Nearest_UnityEngine_Vector3_System_Int32_Jbltx_Ugas_Spatial_SpatialFilter__"></a> Nearest\(Vector3, int, in SpatialFilter\)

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

### <a id="Jbltx_Ugas_Dots_DotsSpatialProvider_OverlapCone_UnityEngine_Vector3_UnityEngine_Vector3_System_Single_System_Single_Jbltx_Ugas_Spatial_SpatialFilter__"></a> OverlapCone\(Vector3, Vector3, float, float, in SpatialFilter\)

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

### <a id="Jbltx_Ugas_Dots_DotsSpatialProvider_OverlapSphere_UnityEngine_Vector3_System_Single_Jbltx_Ugas_Spatial_SpatialFilter__"></a> OverlapSphere\(Vector3, float, in SpatialFilter\)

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

### <a id="Jbltx_Ugas_Dots_DotsSpatialProvider_Rebuild"></a> Rebuild\(\)

Packs anchors' current positions into the native array (§17.6 refresh point).

```csharp
public void Rebuild()
```

### <a id="Jbltx_Ugas_Dots_DotsSpatialProvider_Register_Jbltx_Ugas_Runtime_UgasController_"></a> Register\(UgasController\)

Registers a controller as spatially present (an anchor, §17.1).

```csharp
public void Register(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Dots_DotsSpatialProvider_Unregister_Jbltx_Ugas_Runtime_UgasController_"></a> Unregister\(UgasController\)

Removes a controller from the spatial index.

```csharp
public void Unregister(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)
