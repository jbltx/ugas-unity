# <a id="Jbltx_Ugas_Persistence_OfflineAdvance"></a> Class OfflineAdvance

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

Offline duration advancement (SPEC §14.5): advances a saved document by the time that passed between the save and
the load, before the load. The advanced document is what a capture would write of a world loaded from the document
and run for <code>elapsed</code> with no call from the host, except that no periodic execution is performed: each is
listed instead, and no expiration effect (§9.2) is applied: each is listed too. Base Values, <code>ExecutionCount</code> and every <code>Stream</code> stay as saved, and no event is emitted.

```csharp
public static class OfflineAdvance
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[OfflineAdvance](Jbltx.Ugas.Persistence.OfflineAdvance.md)

## Remarks

This runtime performs none of the listed executions: what to do with the list is the title's decision (a reward of
its own, nothing, or performing the executions after the load, §14.5). An advance changes no GC and may be made at
any time; the document it is given is not changed.

## Methods

### <a id="Jbltx_Ugas_Persistence_OfflineAdvance_Advance_Jbltx_Ugas_Persistence_GCSnapshot_System_Double_System_Nullable_System_Double__Jbltx_Ugas_Persistence_MissedEvents__System_Func_System_String_System_Boolean__"></a> Advance\(GCSnapshot, double, double?, out MissedEvents, Func<string, bool\>\)

Advances a lone snapshot by <code class="paramref">elapsed</code> tick-time units (§14.5 <code>AdvanceOfflineTime</code>).

```csharp
public static GCSnapshot Advance(GCSnapshot snapshot, double elapsed, double? timestamp, out MissedEvents missed, Func<string, bool> knownEffect)
```

#### Parameters

`snapshot` [GCSnapshot](Jbltx.Ugas.Persistence.GCSnapshot.md)

The document; it is not changed.

`elapsed` [double](https://learn.microsoft.com/dotnet/api/system.double)

The gap since the capture, already converted to tick time by the title: finite, not negative.

`timestamp` [double](https://learn.microsoft.com/dotnet/api/system.double)?

The title's clock reading for the advanced document, written as its
<code>CaptureTimestamp</code>; null removes it. An advance by 0 leaves it as saved.

`missed` [MissedEvents](Jbltx.Ugas.Persistence.MissedEvents.md)

The executions of the gap, one entry per instance, in the order the instances became active, and
the expiries whose <code>ExpirationEffects</code> were not applied, in the order they were processed.

`knownEffect` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

Whether the game data has an effect of a name, for the <code>Effects</code> of each
[MissedExpiration](Jbltx.Ugas.Persistence.MissedExpiration.md) (§14.5): the game data's lookup, the one that gives each record its effect. A listed
name it does not have is left out, and a record whose names are all unknown is not listed. Required.

#### Returns

 [GCSnapshot](Jbltx.Ugas.Persistence.GCSnapshot.md)

The advanced document.

#### Exceptions

 [ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception)

<code class="paramref">elapsed</code> is negative or not finite: refused, with
no reason of §14.4.1.

 [SnapshotRefusedException](Jbltx.Ugas.Runtime.SnapshotRefusedException.md)

The document fails the check of §14.4.1 (except
<code>value-mismatch</code> and <code>dependency-cycle</code>). A lone snapshot does not say which GC it is for, so its
owner, the attributes that GC registers and the regions of its world are not checked: the load checks them.

### <a id="Jbltx_Ugas_Persistence_OfflineAdvance_Advance_Jbltx_Ugas_Persistence_WorldSave_System_Double_System_Nullable_System_Double__Jbltx_Ugas_Scene_SceneDefinition_System_Func_System_String_Jbltx_Ugas_Definitions_GameplayControllerConfig__Jbltx_Ugas_Persistence_MissedEvents__System_Func_System_String_System_Boolean__"></a> Advance\(WorldSave, double, double?, SceneDefinition, Func<string, GameplayControllerConfig\>, out MissedEvents, Func<string, bool\>\)

Advances a world save by <code class="paramref">elapsed</code> tick-time units, as one document (§14.5, §14.6 rule 4): the
records that start in the gap rank across every controller as they would have live, and the list is one list.

```csharp
public static WorldSave Advance(WorldSave save, double elapsed, double? timestamp, SceneDefinition scene, Func<string, GameplayControllerConfig> configurations, out MissedEvents missed, Func<string, bool> knownEffect)
```

#### Parameters

`save` [WorldSave](Jbltx.Ugas.Persistence.WorldSave.md)

The world save; it is not changed.

`elapsed` [double](https://learn.microsoft.com/dotnet/api/system.double)

The gap since the capture, in tick time: finite, not negative.

`timestamp` [double](https://learn.microsoft.com/dotnet/api/system.double)?

The clock reading written on the save and each of its snapshots; null removes it.

`scene` [SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md)

The scene definition of the data named [Scene](Jbltx.Ugas.Persistence.WorldSave.md#Jbltx_Ugas_Persistence_WorldSave_Scene), or null when the data has none.

`configurations` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md)\>

The controller configuration of a <code>Name</code>, or null when the data has none.

`missed` [MissedEvents](Jbltx.Ugas.Persistence.MissedEvents.md)

The executions and the expirations of the gap, each one list for the save.

`knownEffect` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

Whether the game data has an effect of a name: the lookup that gives each record its
effect. A listed name it does not have is left out (§14.5).

#### Returns

 [WorldSave](Jbltx.Ugas.Persistence.WorldSave.md)

The advanced world save, its <code>Time</code> increased by <code class="paramref">elapsed</code>.

#### Exceptions

 [ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception)

<code class="paramref">elapsed</code> is negative or not finite.

 [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

<code class="paramref">scene</code> is a scene other than the one the save names: a
caller error, with no reason of §14.4.1.

 [SnapshotRefusedException](Jbltx.Ugas.Runtime.SnapshotRefusedException.md)

The save fails the check a world load makes (§14.4.1), except
<code>value-mismatch</code> and <code>dependency-cycle</code>; each instance is checked against its configuration.

### <a id="Jbltx_Ugas_Persistence_OfflineAdvance_Advance_Jbltx_Ugas_Persistence_WorldSave_System_Double_System_Nullable_System_Double__System_Func_System_String_Jbltx_Ugas_Scene_SceneDefinition__System_Func_System_String_Jbltx_Ugas_Definitions_GameplayControllerConfig__Jbltx_Ugas_Persistence_MissedEvents__System_Func_System_String_System_Boolean__"></a> Advance\(WorldSave, double, double?, Func<string, SceneDefinition\>, Func<string, GameplayControllerConfig\>, out MissedEvents, Func<string, bool\>\)

Advances a world save (§14.5), its scene found by the [Scene](Jbltx.Ugas.Persistence.WorldSave.md#Jbltx_Ugas_Persistence_WorldSave_Scene) it names.

```csharp
public static WorldSave Advance(WorldSave save, double elapsed, double? timestamp, Func<string, SceneDefinition> scenes, Func<string, GameplayControllerConfig> configurations, out MissedEvents missed, Func<string, bool> knownEffect)
```

#### Parameters

`save` [WorldSave](Jbltx.Ugas.Persistence.WorldSave.md)

`elapsed` [double](https://learn.microsoft.com/dotnet/api/system.double)

`timestamp` [double](https://learn.microsoft.com/dotnet/api/system.double)?

`scenes` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [SceneDefinition](Jbltx.Ugas.Scene.SceneDefinition.md)\>

The scene definition of a scene name, or null when the data has none
(refused as <code>unknown-reference</code>).

`configurations` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md)\>

`missed` [MissedEvents](Jbltx.Ugas.Persistence.MissedEvents.md)

`knownEffect` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

#### Returns

 [WorldSave](Jbltx.Ugas.Persistence.WorldSave.md)
