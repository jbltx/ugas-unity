# <a id="Jbltx_Ugas_Cues_CueNotifyType"></a> Enum CueNotifyType

Namespace: [Jbltx.Ugas.Cues](Jbltx.Ugas.Cues.md)  

How a gameplay cue was triggered (SPEC §12.3/§12.4).

```csharp
public enum CueNotifyType
```

## Fields

<a id="Jbltx_Ugas_Cues_CueNotifyType_Execute"></a> `Execute = 0` 

Burst / fire-and-forget: an Instant effect executed or a periodic tick fired.

<a id="Jbltx_Ugas_Cues_CueNotifyType_Add"></a> `Add = 1` 

Looping: a durational effect was applied (start the looping VFX/SFX).

<a id="Jbltx_Ugas_Cues_CueNotifyType_Remove"></a> `Remove = 2` 

Looping ended: the durational effect was removed (stop the loop).
