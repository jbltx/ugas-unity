# <a id="Jbltx_Ugas_Scene"></a> Namespace Jbltx.Ugas.Scene

### Classes

 [AttributeOverride](Jbltx.Ugas.Scene.AttributeOverride.md)

A base-value override applied to a placed instance after its config defaults (§18.2).

 [LoadedScene](Jbltx.Ugas.Scene.LoadedScene.md)

A loaded scene instance (SPEC §18): the controllers, regions, and spawn points a
[SceneLoader](Jbltx.Ugas.Scene.SceneLoader.md) produced, with lookups by instance id / spawn-point name and an
[Unload()](Jbltx.Ugas.Scene.LoadedScene.md#Jbltx_Ugas_Scene_LoadedScene_Unload) that reverses the load.

 [SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md)

Authored scene content (SPEC §18): the placements, regions, and spawn points a
[SceneLoader](Jbltx.Ugas.Scene.SceneLoader.md) instantiates into a world. The gameplay overlay —
which controllers exist, where, and in what starting state — not level geometry.

 [SceneLoader](Jbltx.Ugas.Scene.SceneLoader.md)

Instantiates a [SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md) into a [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md) (SPEC §18.3):
regions first, then placements in declaration order (each applying startup state in the §18.2
order — attribute overrides → tags → effects — and registering spatially when it has a Position), then
spawn points, then one region evaluation.

 [ScenePlacement](Jbltx.Ugas.Scene.ScenePlacement.md)

A Gameplay Controller instance placed into a scene (SPEC §18.2): a controller config instanced
at a world pose with startup state.

 [SceneRegionPlacement](Jbltx.Ugas.Scene.SceneRegionPlacement.md)

A §17.4 region placed at a world origin within the scene (§18.3).

 [SceneSpawnPoint](Jbltx.Ugas.Scene.SceneSpawnPoint.md)

A named pose for dynamic spawning at runtime (SPEC §18.4).
