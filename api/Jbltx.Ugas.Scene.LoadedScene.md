# <a id="Jbltx_Ugas_Scene_LoadedScene"></a> Class LoadedScene

Namespace: [Jbltx.Ugas.Scene](Jbltx.Ugas.Scene.md)  

A loaded scene instance (SPEC §18): the controllers, regions, and spawn points a
[SceneLoader](Jbltx.Ugas.Scene.SceneLoader.md) produced, with lookups by instance id / spawn-point name and an
[Unload()](Jbltx.Ugas.Scene.LoadedScene.md#Jbltx_Ugas_Scene_LoadedScene_Unload) that reverses the load.

```csharp
public sealed class LoadedScene
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[LoadedScene](Jbltx.Ugas.Scene.LoadedScene.md)

## Constructors

### <a id="Jbltx_Ugas_Scene_LoadedScene__ctor_Jbltx_Ugas_Spatial_UgasSpatialWorld_"></a> LoadedScene\(UgasSpatialWorld\)

```csharp
public LoadedScene(UgasSpatialWorld world)
```

#### Parameters

`world` [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md)

### <a id="Jbltx_Ugas_Scene_LoadedScene__ctor_Jbltx_Ugas_Spatial_UgasSpatialWorld_Jbltx_Ugas_Input_UgasLocalPlayers_"></a> LoadedScene\(UgasSpatialWorld, UgasLocalPlayers\)

A scene whose [Unload()](Jbltx.Ugas.Scene.LoadedScene.md#Jbltx_Ugas_Scene_LoadedScene_Unload) releases, in <code class="paramref">localPlayers</code>, every
player controlling one of its instances, whether the scene or title code assigned it (§11.9).

```csharp
public LoadedScene(UgasSpatialWorld world, UgasLocalPlayers localPlayers)
```

#### Parameters

`world` [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md)

`localPlayers` [UgasLocalPlayers](Jbltx.Ugas.Input.UgasLocalPlayers.md)

## Properties

### <a id="Jbltx_Ugas_Scene_LoadedScene_Definition"></a> Definition

The scene definition this world was loaded from (§18.3), or null.

```csharp
public SceneDefinition Definition { get; }
```

#### Property Value

 [SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md)

### <a id="Jbltx_Ugas_Scene_LoadedScene_Instances"></a> Instances

Every spawned instance, in placement order.

```csharp
public IReadOnlyList<UgasController> Instances { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

### <a id="Jbltx_Ugas_Scene_LoadedScene_Regions"></a> Regions

The regions this scene added to the world.

```csharp
public IReadOnlyList<SpatialRegion> Regions { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[SpatialRegion](Jbltx.Ugas.Spatial.SpatialRegion.md)\>

### <a id="Jbltx_Ugas_Scene_LoadedScene_World"></a> World

The spatial world this scene's instances and regions are in.

```csharp
public UgasSpatialWorld World { get; }
```

#### Property Value

 [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md)

## Methods

### <a id="Jbltx_Ugas_Scene_LoadedScene_AddSpawned_System_String_Jbltx_Ugas_Runtime_UgasController_System_String_System_Boolean_"></a> AddSpawned\(string, UgasController, string, bool\)

Adds an instance the title spawned to this world (§14.6), after every instance already in it, so a world
capture writes it with <code class="paramref">controller</code> (its configuration's <code>Name</code>) and its team, and a
world load creates it again from them. <code class="paramref">anchored</code> says whether it is a spatial anchor
(§17.1): its anchor is then its transform. Unloading the scene does not destroy it (§18.3).

```csharp
public void AddSpawned(string instanceId, UgasController gc, string controller, bool anchored)
```

#### Parameters

`instanceId` [string](https://learn.microsoft.com/dotnet/api/system.string)

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`controller` [string](https://learn.microsoft.com/dotnet/api/system.string)

`anchored` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Scene_LoadedScene_CaptureWorld_System_Nullable_System_Double__"></a> CaptureWorld\(double?\)

Captures the world as a world save (SPEC §14.6): closes the instant once, for the whole world, then captures
every GC of this scene, in creation order, with the anchor it has. The save's <code>Time</code> is the world's
clock. Every running record carries its <code>ActivationOrder</code>, one order across every controller.

```csharp
public WorldSave CaptureWorld(double? captureTimestamp = null)
```

#### Parameters

`captureTimestamp` [double](https://learn.microsoft.com/dotnet/api/system.double)?

A title-defined clock reading (§14.5), written on the save and every snapshot; null for none.

#### Returns

 [WorldSave](Jbltx.Ugas.Persistence.WorldSave.md)

#### Remarks

The save holds the state as if every active attempt of the world had been cancelled at once (§14.2,
§14.6 rule 1), and every <code>CurrentValue</code> and <code>SourceLastValues</code> is of that state. Nothing is
cancelled: the captured world goes on with its abilities active.

#### Exceptions

 [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception)

The instances are not on one clock, or an effects operation is in progress.

### <a id="Jbltx_Ugas_Scene_LoadedScene_Instance_System_String_"></a> Instance\(string\)

The instance placed under <code class="paramref">instanceId</code>, or null.

```csharp
public UgasController Instance(string instanceId)
```

#### Parameters

`instanceId` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Scene_LoadedScene_InstanceIdOf_Jbltx_Ugas_Runtime_UgasController_"></a> InstanceIdOf\(UgasController\)

The identity of <code class="paramref">gc</code> in this world (§14.6 <code>InstanceId</code>), or null.

```csharp
public string InstanceIdOf(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Scene_LoadedScene_PlacedFor_System_Int32_"></a> PlacedFor\(int\)

The instance the scene placed for local player <code class="paramref">playerIndex</code> (§18.2), or null.

```csharp
public UgasController PlacedFor(int playerIndex)
```

#### Parameters

`playerIndex` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Scene_LoadedScene_SetAnchor_Jbltx_Ugas_Runtime_UgasController_UnityEngine_Vector3_"></a> SetAnchor\(UgasController, Vector3\)

The host reports the anchor of an instance of this world (§17.1): its transform takes
<code class="paramref">position</code>, and an instance that had no anchor becomes a spatial anchor. The next region
evaluation reads it, and a world capture writes it.

```csharp
public void SetAnchor(UgasController gc, Vector3 position)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`position` Vector3

### <a id="Jbltx_Ugas_Scene_LoadedScene_SpawnPoint_System_String_"></a> SpawnPoint\(string\)

The spawn point named <code class="paramref">name</code>, or null.

```csharp
public SceneSpawnPoint SpawnPoint(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [SceneSpawnPoint](Jbltx.Ugas.Scene.SceneSpawnPoint.md)

### <a id="Jbltx_Ugas_Scene_LoadedScene_Unload"></a> Unload\(\)

Unloads the scene (SPEC §18.3): destroys the instances of its placements (§4.3, unregistering them from
the world), keeps the instances the title spawned, and drops the scene's regions. Capture per-instance state via §14 before unloading if it must resume.

```csharp
public void Unload()
```
