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

Loads <code class="paramref">scene</code> without assigning local players; see the overload.

```csharp
public static LoadedScene Load(SceneDefinition scene, UgasSpatialWorld world)
```

#### Parameters

`scene` [SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md)

`world` [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md)

#### Returns

 [LoadedScene](Jbltx.Ugas.Scene.LoadedScene.md)

### <a id="Jbltx_Ugas_Scene_SceneLoader_Load_Jbltx_Ugas_Scene_SceneDefinition_Jbltx_Ugas_Spatial_UgasSpatialWorld_Jbltx_Ugas_Input_UgasLocalPlayers_"></a> Load\(SceneDefinition, UgasSpatialWorld, UgasLocalPlayers\)

Loads <code class="paramref">scene</code> into <code class="paramref">world</code>. Each enabled placement with a
<code>PlayerIndex</code> becomes the GC that local player controls in <code class="paramref">players</code> (§11.9,
§18.2); placements without one are controlled by nobody and receive no input.

```csharp
public static LoadedScene Load(SceneDefinition scene, UgasSpatialWorld world, UgasLocalPlayers players)
```

#### Parameters

`scene` [SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md)

`world` [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md)

`players` [UgasLocalPlayers](Jbltx.Ugas.Input.UgasLocalPlayers.md)

#### Returns

 [LoadedScene](Jbltx.Ugas.Scene.LoadedScene.md)

#### Remarks

Control is handed over last, once every placement has loaded: that is the commit step. A
[ControlChanged](Jbltx.Ugas.Input.UgasLocalPlayers.md#Jbltx_Ugas_Input_UgasLocalPlayers_ControlChanged) handler that throws does not fail the load: every
mapping is applied, every handler still runs, the exception is logged, and the scene is returned
loaded (its instances registered and its <code>PlayerIndex</code> values held until [Unload()](Jbltx.Ugas.Scene.LoadedScene.md#Jbltx_Ugas_Scene_LoadedScene_Unload)).

#### Exceptions

 [UgasException](Jbltx.Ugas.Runtime.UgasException.md)

The scene is invalid (§18.2): two enabled placements name the same
<code>PlayerIndex</code>, or an override names an unregistered Attribute. The error is logged and nothing
of the scene is left behind.
