# <a id="Jbltx_Ugas_Scene_SceneLoader"></a> Class SceneLoader

Namespace: [Jbltx.Ugas.Scene](Jbltx.Ugas.Scene.md)  

Instantiates a [SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md) into a [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md) (SPEC §18.3):
regions first, then placements in declaration order (each applying startup state in the §18.2
order — attribute overrides → tags → effects — and registering spatially when it has a Position), then
spawn points, then one region evaluation.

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

### <a id="Jbltx_Ugas_Scene_SceneLoader_Load_Jbltx_Ugas_Scene_SceneDefinition_Jbltx_Ugas_Spatial_UgasSpatialWorld_Jbltx_Ugas_Input_UgasLocalPlayers_System_Action_Jbltx_Ugas_Scene_ScenePlacement_Jbltx_Ugas_Runtime_UgasController__"></a> Load\(SceneDefinition, UgasSpatialWorld, UgasLocalPlayers, Action<ScenePlacement, UgasController\>\)

As [Load(SceneDefinition, UgasSpatialWorld, UgasLocalPlayers)](Jbltx.Ugas.Scene.SceneLoader.md#Jbltx_Ugas_Scene_SceneLoader_Load_Jbltx_Ugas_Scene_SceneDefinition_Jbltx_Ugas_Spatial_UgasSpatialWorld_Jbltx_Ugas_Input_UgasLocalPlayers_), calling
<code class="paramref">onCreated</code> for each instantiated placement right after its controller is created and
before anything is applied to it (§18.3). A host subscribes there to observe the startup effects' events,
and registers what those effects read (curves, effects by name) before they apply.

```csharp
public static LoadedScene Load(SceneDefinition scene, UgasSpatialWorld world, UgasLocalPlayers players, Action<ScenePlacement, UgasController> onCreated)
```

#### Parameters

`scene` [SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md)

`world` [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md)

`players` [UgasLocalPlayers](Jbltx.Ugas.Input.UgasLocalPlayers.md)

`onCreated` [Action](https://learn.microsoft.com/dotnet/api/system.action-2)<[ScenePlacement](Jbltx.Ugas.Scene.ScenePlacement.md), [UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

#### Returns

 [LoadedScene](Jbltx.Ugas.Scene.LoadedScene.md)

#### Exceptions

 [UgasException](Jbltx.Ugas.Runtime.UgasException.md)

The scene has an authoring error (§17.4, §18.2): an unknown controller,
a duplicate <code>InstanceId</code> or <code>PlayerIndex</code>, an unresolved startup effect, an override on an
unregistered Attribute, or an invalid region. It is found before anything is created, logged, and
nothing of the scene is instantiated.

### <a id="Jbltx_Ugas_Scene_SceneLoader_LoadWorld_Jbltx_Ugas_Persistence_WorldSave_Jbltx_Ugas_Scene_LoadedScene_Jbltx_Ugas_Runtime_UgasWorld_System_Func_System_String_Jbltx_Ugas_Definitions_GameplayControllerConfig__System_Func_System_String_System_Boolean__System_Action_System_String_Jbltx_Ugas_Runtime_UgasController__"></a> LoadWorld\(WorldSave, LoadedScene, UgasWorld, Func<string, GameplayControllerConfig\>, Func<string, bool\>, Action<string, UgasController\>\)

Loads a world save (SPEC §14.6) into the world <code class="paramref">current</code> holds, and returns the scene that
then holds it. The load is accepted or refused as a whole: every check is made, and every instance created
and restored apart from the world, before anything of the world changes.

```csharp
public static LoadedScene LoadWorld(WorldSave save, LoadedScene current, UgasWorld clock, Func<string, GameplayControllerConfig> configurations, Func<string, bool> scenes = null, Action<string, UgasController> onCreated = null)
```

#### Parameters

`save` [WorldSave](Jbltx.Ugas.Persistence.WorldSave.md)

The world save.

`current` [LoadedScene](Jbltx.Ugas.Scene.LoadedScene.md)

The scene the host loaded, which holds the world's instances and regions.

`clock` [UgasWorld](Jbltx.Ugas.Runtime.UgasWorld.md)

The world's clock: the [UgasWorld](Jbltx.Ugas.Runtime.UgasWorld.md) every instance of the world is on.

`configurations` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md)\>

The controller configuration of a <code>Name</code>, or null when the data has none.

`scenes` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

Whether the data has a scene of a <code>Name</code>; null: only the one <code class="paramref">current</code> holds.

`onCreated` [Action](https://learn.microsoft.com/dotnet/api/system.action-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

Called for each instance right after its controller is created, before anything is
applied to it or restored, with its <code>InstanceId</code>: the host registers what its effects read (effects,
curves, calculations) and gives it its Seed. It must not move the controller to another world.

#### Returns

 [LoadedScene](Jbltx.Ugas.Scene.LoadedScene.md)

#### Remarks

<p>The scene itself is the host's to load (§14.6 "Load"): <code class="paramref">current</code> must hold the scene
the save names. A load requested before the host has loaded it is refused with an
[InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception), and changes nothing.</p>
<p>An accepted load ends every GC the world held, with no effect event and no cue notification, sets
the clock to the save's <code>Time</code> (no time passes), creates the instances in the save's order (a placement
from its placement, with its <code>StartupTags</code> and no startup effect; any other entry from its
<code>Controller</code> and <code>Team</code>), gives each the anchor of its entry, restores each from its snapshot
(§14.4), ranks the running instances of every controller by their saved <code>ActivationOrder</code>, and binds
the region memberships. No region is evaluated. Local players then control the placements their
<code>PlayerIndex</code> names (§11.9). Last, [WorldLoaded](Jbltx.Ugas.Runtime.UgasWorld.md#Jbltx_Ugas_Runtime_UgasWorld_WorldLoaded) is raised once.</p>
<p>Not supported yet: a GC the host keeps outside the world on the world's clock (rule 10), streams
(rule 8), and a silent end in Play mode: an ended GC is destroyed, so its OnDestroy still retires its pending
attempts and active abilities with their outcomes. Tags granted with <code>GrantTag</code> are not restored by a world
load: an instance's tags come from its configuration, its placement, its effects and its regions.</p>

#### Exceptions

 [SnapshotRefusedException](Jbltx.Ugas.Runtime.SnapshotRefusedException.md)

The save is refused with a §14.4.1 reason; nothing changed.
