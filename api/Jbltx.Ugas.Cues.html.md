# <a id="Jbltx_Ugas_Cues"></a> Namespace Jbltx.Ugas.Cues

### Classes

 [UgasCueManager](Jbltx.Ugas.Cues.UgasCueManager.md)

The client-side cue dispatcher (SPEC §12.4): matches <code>GameplayCue.*</code> tags to registered
handlers and routes Execute / Add / Remove notifications to them. Attach it to a controller's
[OnGameplayCue](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_OnGameplayCue) stream; a headless server (§12.5) simply never
creates one, so no presentation assets are touched while the cue tags still flow for replication.

### Structs

 [GameplayCueEvent](Jbltx.Ugas.Cues.GameplayCueEvent.md)

A gameplay cue notification (SPEC §12): a <code>GameplayCue.*</code> tag on an effect, communicated to
presentation when the effect executes / is added / is removed. Carries only mechanical context
(tag, kind, target, effect handle) — never visual/audio resources — so a headless server can
raise cues without loading any presentation assets (§12.5).

### Enums

 [CueNotifyType](Jbltx.Ugas.Cues.CueNotifyType.md)

How a gameplay cue was triggered (SPEC §12.3/§12.4).
