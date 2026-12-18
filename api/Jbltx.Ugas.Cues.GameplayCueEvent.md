# <a id="Jbltx_Ugas_Cues_GameplayCueEvent"></a> Struct GameplayCueEvent

Namespace: [Jbltx.Ugas.Cues](Jbltx.Ugas.Cues.md)  

A gameplay cue notification (SPEC §12): a <code>GameplayCue.*</code> tag on an effect, communicated to
presentation when the effect executes / is added / is removed. Carries only mechanical context
(tag, kind, target, effect handle) — never visual/audio resources — so a headless server can
raise cues without loading any presentation assets (§12.5).

```csharp
public readonly struct GameplayCueEvent
```


## Constructors

### <a id="Jbltx_Ugas_Cues_GameplayCueEvent__ctor_System_String_Jbltx_Ugas_Cues_CueNotifyType_Jbltx_Ugas_Runtime_UgasController_System_Int32_"></a> GameplayCueEvent\(string, CueNotifyType, UgasController, int\)

```csharp
public GameplayCueEvent(string cueTag, CueNotifyType type, UgasController target, int effectHandle)
```

#### Parameters

`cueTag` [string](https://learn.microsoft.com/dotnet/api/system.string)

`type` [CueNotifyType](Jbltx.Ugas.Cues.CueNotifyType.md)

`target` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`effectHandle` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Fields

### <a id="Jbltx_Ugas_Cues_GameplayCueEvent_CueTag"></a> CueTag

```csharp
public readonly string CueTag
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Cues_GameplayCueEvent_EffectHandle"></a> EffectHandle

The active-effect handle for Add/Remove looping cues; -1 for Execute bursts.

```csharp
public readonly int EffectHandle
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Cues_GameplayCueEvent_Target"></a> Target

The controller the cue plays on (the effect's owner).

```csharp
public readonly UgasController Target
```

#### Field Value

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Cues_GameplayCueEvent_Type"></a> Type

```csharp
public readonly CueNotifyType Type
```

#### Field Value

 [CueNotifyType](Jbltx.Ugas.Cues.CueNotifyType.md)
