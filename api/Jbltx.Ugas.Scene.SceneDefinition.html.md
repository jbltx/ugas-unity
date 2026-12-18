# <a id="Jbltx_Ugas_Scene_SceneDefinition"></a> Class SceneDefinition

Namespace: [Jbltx.Ugas.Scene](Jbltx.Ugas.Scene.md)  

Authored scene content (SPEC §18): the placements, regions, and spawn points a
[SceneLoader](Jbltx.Ugas.Scene.SceneLoader.md) instantiates into a world. The gameplay overlay —
which controllers exist, where, and in what starting state — not level geometry.

```csharp
[CreateAssetMenu(menuName = "UGAS/Scene", fileName = "SceneDefinition")]
public sealed class SceneDefinition : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md)

## Properties

### <a id="Jbltx_Ugas_Scene_SceneDefinition_Placements"></a> Placements

```csharp
public IReadOnlyList<ScenePlacement> Placements { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[ScenePlacement](Jbltx.Ugas.Scene.ScenePlacement.md)\>

### <a id="Jbltx_Ugas_Scene_SceneDefinition_Regions"></a> Regions

```csharp
public IReadOnlyList<SceneRegionPlacement> Regions { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[SceneRegionPlacement](Jbltx.Ugas.Scene.SceneRegionPlacement.md)\>

### <a id="Jbltx_Ugas_Scene_SceneDefinition_SceneName"></a> SceneName

```csharp
public string SceneName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Scene_SceneDefinition_SpawnPoints"></a> SpawnPoints

```csharp
public IReadOnlyList<SceneSpawnPoint> SpawnPoints { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[SceneSpawnPoint](Jbltx.Ugas.Scene.SceneSpawnPoint.md)\>

## Methods

### <a id="Jbltx_Ugas_Scene_SceneDefinition_Populate_System_String_System_Collections_Generic_List_Jbltx_Ugas_Scene_ScenePlacement__System_Collections_Generic_List_Jbltx_Ugas_Scene_SceneRegionPlacement__System_Collections_Generic_List_Jbltx_Ugas_Scene_SceneSpawnPoint__"></a> Populate\(string, List<ScenePlacement\>, List<SceneRegionPlacement\>, List<SceneSpawnPoint\>\)

Populates the asset (editor importer / authoring / tests).

```csharp
public void Populate(string sceneName, List<ScenePlacement> placements, List<SceneRegionPlacement> regions, List<SceneSpawnPoint> spawnPoints)
```

#### Parameters

`sceneName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`placements` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[ScenePlacement](Jbltx.Ugas.Scene.ScenePlacement.md)\>

`regions` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[SceneRegionPlacement](Jbltx.Ugas.Scene.SceneRegionPlacement.md)\>

`spawnPoints` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[SceneSpawnPoint](Jbltx.Ugas.Scene.SceneSpawnPoint.md)\>
