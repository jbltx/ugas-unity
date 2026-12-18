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

## Methods

### <a id="Jbltx_Ugas_Scene_LoadedScene_Instance_System_String_"></a> Instance\(string\)

The instance placed under <code class="paramref">instanceId</code>, or null.

```csharp
public UgasController Instance(string instanceId)
```

#### Parameters

`instanceId` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Scene_LoadedScene_PlacedFor_System_Int32_"></a> PlacedFor\(int\)

The instance the scene placed for local player <code class="paramref">playerIndex</code> (§18.2), or null.

```csharp
public UgasController PlacedFor(int playerIndex)
```

#### Parameters

`playerIndex` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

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

Unloads the scene (SPEC §18.3): despawns instances (unregistering them from the world) and
drops the scene's regions. Capture per-instance state via §14 before unloading if it must resume.

```csharp
public void Unload()
```
