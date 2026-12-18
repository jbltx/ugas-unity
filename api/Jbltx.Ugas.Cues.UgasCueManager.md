# <a id="Jbltx_Ugas_Cues_UgasCueManager"></a> Class UgasCueManager

Namespace: [Jbltx.Ugas.Cues](Jbltx.Ugas.Cues.md)  

The client-side cue dispatcher (SPEC §12.4): matches <code>GameplayCue.*</code> tags to registered
handlers and routes Execute / Add / Remove notifications to them. Attach it to a controller's
[OnGameplayCue](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_OnGameplayCue) stream; a headless server (§12.5) simply never
creates one, so no presentation assets are touched while the cue tags still flow for replication.

```csharp
public sealed class UgasCueManager
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UgasCueManager](Jbltx.Ugas.Cues.UgasCueManager.md)

## Remarks

This reference manager owns only the tag→handler mapping and dispatch. Concrete cue behaviours
(spawning particles, playing sound, managing looping components keyed by effect handle) live in
the handlers the presentation layer registers — the runtime never references a VFX/SFX type.

## Methods

### <a id="Jbltx_Ugas_Cues_UgasCueManager_Attach_Jbltx_Ugas_Runtime_UgasController_"></a> Attach\(UgasController\)

Subscribes this manager to a controller's cue stream.

```csharp
public void Attach(UgasController controller)
```

#### Parameters

`controller` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Cues_UgasCueManager_Detach_Jbltx_Ugas_Runtime_UgasController_"></a> Detach\(UgasController\)

Unsubscribes from a controller's cue stream.

```csharp
public void Detach(UgasController controller)
```

#### Parameters

`controller` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Cues_UgasCueManager_Handle_Jbltx_Ugas_Cues_GameplayCueEvent_"></a> Handle\(GameplayCueEvent\)

Dispatches a notification to the tag's handler, if one is registered (§12.4 HandleCueNotify).

```csharp
public void Handle(GameplayCueEvent evt)
```

#### Parameters

`evt` [GameplayCueEvent](Jbltx.Ugas.Cues.GameplayCueEvent.md)

### <a id="Jbltx_Ugas_Cues_UgasCueManager_Register_System_String_System_Action_Jbltx_Ugas_Cues_GameplayCueEvent__"></a> Register\(string, Action<GameplayCueEvent\>\)

Registers the handler invoked for a cue tag (§12.4 CueRegistry).

```csharp
public void Register(string cueTag, Action<GameplayCueEvent> handler)
```

#### Parameters

`cueTag` [string](https://learn.microsoft.com/dotnet/api/system.string)

`handler` [Action](https://learn.microsoft.com/dotnet/api/system.action-1)<[GameplayCueEvent](Jbltx.Ugas.Cues.GameplayCueEvent.md)\>

### <a id="Jbltx_Ugas_Cues_UgasCueManager_Unregister_System_String_"></a> Unregister\(string\)

Removes a cue tag's handler.

```csharp
public void Unregister(string cueTag)
```

#### Parameters

`cueTag` [string](https://learn.microsoft.com/dotnet/api/system.string)
