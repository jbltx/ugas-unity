# <a id="Jbltx_Ugas_Scene_SceneLoader"></a> Class SceneLoader

Namespace: [Jbltx.Ugas.Scene](Jbltx.Ugas.Scene.md)  

Instantiates a [SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md) into a [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md) (SPEC §18.3):
regions first, then placements in declaration order (each applying startup state in the §18.2
order — attribute overrides → tags → effects — and registering spatially), then spawn points.

```csharp
public static class SceneLoader
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SceneLoader](Jbltx.Ugas.Scene.SceneLoader.md)

## Methods

### <a id="Jbltx_Ugas_Scene_SceneLoader_Load_Jbltx_Ugas_Scene_SceneDefinition_Jbltx_Ugas_Spatial_UgasSpatialWorld_"></a> Load\(SceneDefinition, UgasSpatialWorld\)

```csharp
public static LoadedScene Load(SceneDefinition scene, UgasSpatialWorld world)
```

#### Parameters

`scene` [SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md)

`world` [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md)

#### Returns

 [LoadedScene](Jbltx.Ugas.Scene.LoadedScene.md)
