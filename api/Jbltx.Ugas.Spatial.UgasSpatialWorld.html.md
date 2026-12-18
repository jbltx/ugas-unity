# <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld"></a> Class UgasSpatialWorld

Namespace: [Jbltx.Ugas.Spatial](Jbltx.Ugas.Spatial.md)  

The engine binding for the World &amp; Spatial pillar (SPEC §17): a single turnkey object that
owns a query provider, tracks the spatially-present controllers, and drives the standing spatial
systems (zones §17.4 and perception §17.5). Register controllers as they spawn, add regions and
observers as authored, then call [Tick()](Jbltx.Ugas.Spatial.UgasSpatialWorld.md#Jbltx_Ugas_Spatial_UgasSpatialWorld_Tick) on the ambient §10.6 cadence to reconcile
occupancy and awareness; query the [Provider](Jbltx.Ugas.Spatial.UgasSpatialWorld.md#Jbltx_Ugas_Spatial_UgasSpatialWorld_Provider) (or the AoE helper) for point-in-time
spatial gameplay (§17.2/§17.3).

```csharp
public sealed class UgasSpatialWorld
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md)

## Remarks

A plain driver, not a MonoBehaviour, so it is deterministic and testable (an engine binding may
wrap it to tick from <code>Update</code>). The default provider is the managed
[SimpleSpatialProvider](Jbltx.Ugas.Spatial.SimpleSpatialProvider.md); pass a grid/DOTS-accelerated provider to the constructor to
swap it behind the §17.2 interface without touching regions, perception, or gameplay code.

## Constructors

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld__ctor_Jbltx_Ugas_Spatial_ISpatialQueryProvider_"></a> UgasSpatialWorld\(ISpatialQueryProvider\)

```csharp
public UgasSpatialWorld(ISpatialQueryProvider provider = null)
```

#### Parameters

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

## Properties

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld_Perceptions"></a> Perceptions

The observers this world evaluates each [Tick()](Jbltx.Ugas.Spatial.UgasSpatialWorld.md#Jbltx_Ugas_Spatial_UgasSpatialWorld_Tick).

```csharp
public IReadOnlyList<Perception> Perceptions { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[Perception](Jbltx.Ugas.Spatial.Perception.md)\>

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld_Provider"></a> Provider

The query index backing this world (§17.2).

```csharp
public ISpatialQueryProvider Provider { get; }
```

#### Property Value

 [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld_Regions"></a> Regions

The regions this world evaluates each [Tick()](Jbltx.Ugas.Spatial.UgasSpatialWorld.md#Jbltx_Ugas_Spatial_UgasSpatialWorld_Tick).

```csharp
public IReadOnlyList<SpatialRegion> Regions { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[SpatialRegion](Jbltx.Ugas.Spatial.SpatialRegion.md)\>

## Methods

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld_AddObserver_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Definitions_PerceptionDefinition_"></a> AddObserver\(UgasController, PerceptionDefinition\)

Registers an observer with a perception definition and starts evaluating it.

```csharp
public Perception AddObserver(UgasController observer, PerceptionDefinition definition)
```

#### Parameters

`observer` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`definition` [PerceptionDefinition](Jbltx.Ugas.Definitions.PerceptionDefinition.md)

#### Returns

 [Perception](Jbltx.Ugas.Spatial.Perception.md)

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld_AddRegion_Jbltx_Ugas_Definitions_RegionDefinition_UnityEngine_Vector3_"></a> AddRegion\(RegionDefinition, Vector3\)

Places a region from a definition at <code class="paramref">origin</code> and starts evaluating it.

```csharp
public SpatialRegion AddRegion(RegionDefinition definition, Vector3 origin)
```

#### Parameters

`definition` [RegionDefinition](Jbltx.Ugas.Definitions.RegionDefinition.md)

`origin` Vector3

#### Returns

 [SpatialRegion](Jbltx.Ugas.Spatial.SpatialRegion.md)

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld_ApplyAreaEffect_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Definitions_GameplayEffectDefinition_UnityEngine_Vector3_System_Int32_"></a> ApplyAreaEffect\(UgasController, GameplayEffectDefinition, Vector3, int\)

Convenience for §17.3 area application through this world's provider: applies
<code class="paramref">effect</code> around <code class="paramref">origin</code> to the matching anchors.

```csharp
public IReadOnlyList<UgasController> ApplyAreaEffect(UgasController instigator, GameplayEffectDefinition effect, Vector3 origin, int level = 1)
```

#### Parameters

`instigator` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`origin` Vector3

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld_Register_Jbltx_Ugas_Runtime_UgasController_"></a> Register\(UgasController\)

Marks a controller as spatially present (a §17.1 anchor).

```csharp
public void Register(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld_RemoveObserver_Jbltx_Ugas_Spatial_Perception_"></a> RemoveObserver\(Perception\)

Stops evaluating an observer's perception.

```csharp
public bool RemoveObserver(Perception perception)
```

#### Parameters

`perception` [Perception](Jbltx.Ugas.Spatial.Perception.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld_RemoveRegion_Jbltx_Ugas_Spatial_SpatialRegion_"></a> RemoveRegion\(SpatialRegion\)

Stops evaluating a region and removes the effects (and generated tag effect) it applied from
every GC still inside it (§17.4).

```csharp
public bool RemoveRegion(SpatialRegion region)
```

#### Parameters

`region` [SpatialRegion](Jbltx.Ugas.Spatial.SpatialRegion.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld_Tick"></a> Tick\(\)

Re-evaluates every region (occupancy → effect applications) and every observer's perception
(awareness) against the current world state. Call on the ambient §10.6 spatial cadence.

```csharp
public void Tick()
```

#### Remarks

§17.4: every region entry is processed before any exit. Entries go region by region in the
order regions were added (scene declaration order), and within a region GC by GC in creation
order; exits follow in the same order. A region's filter therefore sees tags another region
granted earlier in this tick, and a GC stepping between two regions that grant the same tag
keeps it throughout.

<p>
Reentrancy: a [Tick()](Jbltx.Ugas.Spatial.UgasSpatialWorld.md#Jbltx_Ugas_Spatial_UgasSpatialWorld_Tick) called while one is in progress (from an effect-event or tag
handler, or a <code>SceneLoader</code> load run from one) does not evaluate
inline. It is coalesced: the outer tick finishes its pass, then runs one more full pass (entries
before exits again), repeating while nested calls keep arriving. So a nested call can never run
exits in the middle of the outer pass's entries.
</p>
<p>
If a pass throws, queued passes still run (at most a few more, in case every pass throws and
re-queues), then the first exception is rethrown.
</p>

### <a id="Jbltx_Ugas_Spatial_UgasSpatialWorld_Unregister_Jbltx_Ugas_Runtime_UgasController_"></a> Unregister\(UgasController\)

Removes a controller from the spatial index.

```csharp
public void Unregister(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)
