# <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem"></a> Class GameplayEffectsSystem

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

Manages a controller's gameplay effects (SPEC §9). Instant effects mutate base values
immediately; HasDuration / Infinite effects are tracked as pooled
[ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md) records and advanced over time. Re-homes the validated
Instant/periodic/expiry logic onto Unity-native types.

```csharp
public sealed class GameplayEffectsSystem
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GameplayEffectsSystem](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md)

## Remarks

Active-effect records are pooled to avoid per-application allocations. All three execution
policies are wired: [RunInParallel](Jbltx.Ugas.Definitions.ExecutionPolicy.md#Jbltx_Ugas_Definitions_ExecutionPolicy_RunInParallel) (independent instances),
[RunInMerge](Jbltx.Ugas.Definitions.ExecutionPolicy.md#Jbltx_Ugas_Definitions_ExecutionPolicy_RunInMerge) (fold into the existing instance: modifiers once, end at the later end),
and [RunInSequence](Jbltx.Ugas.Definitions.ExecutionPolicy.md#Jbltx_Ugas_Definitions_ExecutionPolicy_RunInSequence) (queue behind the active instance, promoted on
expiry). Custom Executions (calculation classes) remain stubbed (see TODO in Execute).

## Constructors

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem__ctor_Jbltx_Ugas_Runtime_IUgasRuntime_"></a> GameplayEffectsSystem\(IUgasRuntime\)

```csharp
public GameplayEffectsSystem(IUgasRuntime runtime)
```

#### Parameters

`runtime` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

## Properties

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_ActiveEffects"></a> ActiveEffects

```csharp
public IReadOnlyList<ActiveGameplayEffect> ActiveEffects { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md)\>

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_InWaitContinuation"></a> InWaitContinuation

True while a timed wait's continuation runs, on any controller of the world; the current instant
cannot be closed then (§10.7 rule 8).

```csharp
public bool InWaitContinuation { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_LastHandle"></a> LastHandle

The greatest effect handle this system has issued (§9.9, §14.2 <code>LastEffectHandle</code>); 0 before any.

```csharp
public int LastHandle { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_Now"></a> Now

The effects clock: the sum of every [Tick(float)](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_Tick_System_Single_) delta, in tick-time units (§9.2).
Every instance is scheduled on it in absolute time (activation, next execution, expiry).

```csharp
public double Now { get; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

#### Remarks

Executions, expiries and ability-task waits (§10.7) due exactly at [Now](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_Now) are still pending after a Tick ends:
they run at the start of the next Tick, or on [CloseInstant()](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_CloseInstant). This is what lets an
application or removal made at an instant come before that instant's executions and expiries
(§9.3 rules 4 and 6). A read between two ticks can therefore show at most one instant pending.

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_OperationInProgress"></a> OperationInProgress

True while an effects operation (an application, removal, Tick or CloseInstant, including the event
subscribers, cue callbacks and wait continuations it runs before it commits) is in progress. False
during the post-commit event flush.

```csharp
public bool OperationInProgress { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_QueuedEffects"></a> QueuedEffects

RunInSequence instances waiting behind a running one, in queue order (§9.6).

```csharp
public IReadOnlyList<ActiveGameplayEffect> QueuedEffects { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md)\>

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_World"></a> World

The world whose clock this system runs on (§9.3 rule 4). A new system has a world of its own;
[Add(UgasController)](Jbltx.Ugas.Runtime.UgasWorld.md#Jbltx_Ugas_Runtime_UgasWorld_Add_Jbltx_Ugas_Runtime_UgasController_) moves it into a shared one.

```csharp
public UgasWorld World { get; }
```

#### Property Value

 [UgasWorld](Jbltx.Ugas.Runtime.UgasWorld.md)

## Methods

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_ApplyEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_System_Int32_Jbltx_Ugas_Runtime_IUgasRuntime_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__"></a> ApplyEffect\(GameplayEffectDefinition, int, int, IUgasRuntime, IReadOnlyDictionary<string, float\>\)

Applies an effect. Instant effects mutate base values and return null; HasDuration /
Infinite effects are tracked and the live (pooled) record is returned. Returns null when an
[OnEffectEvent](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_OnEffectEvent) subscriber removed the new instance before this call returned.

```csharp
public ActiveGameplayEffect ApplyEffect(GameplayEffectDefinition effect, int level = 1, int instigatorId = -1, IUgasRuntime source = null, IReadOnlyDictionary<string, float> setByCaller = null)
```

#### Parameters

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`instigatorId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`source` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

`setByCaller` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

#### Returns

 [ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md)

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_CaptureTiming_Jbltx_Ugas_Runtime_ActiveGameplayEffect_System_Double__System_Double__"></a> CaptureTiming\(ActiveGameplayEffect, out double, out double\)

The §14.3 timing of an active instance at [Now](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_Now): time left (HasDuration, else -1),
time since the last scheduled execution (periodic, else 0). Call it after
[CloseInstant()](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_CloseInstant), so nothing is due at Now: then 0 &lt; remaining and
0 &lt;= periodElapsed &lt; Period. An expiry in the same instant as one of the instance's
executions is written as exactly that execution's offset, so a restore keeps them together.

```csharp
public void CaptureTiming(ActiveGameplayEffect a, out double remainingDuration, out double periodElapsed)
```

#### Parameters

`a` [ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md)

`remainingDuration` [double](https://learn.microsoft.com/dotnet/api/system.double)

`periodElapsed` [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_ClearForRestore"></a> ClearForRestore\(\)

Clears the effect state a restore replaces (SPEC §14.4): every queued instance and every
active instance that is not runtime-generated (§9.7). Their tags are released and looping cues
stopped; nothing is promoted from a queue. The caller recomputes attributes afterwards.

```csharp
public void ClearForRestore()
```

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_CloseInstant"></a> CloseInstant\(\)

Processes every execution and expiry due at [Now](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_Now) without advancing time. Call it
once every application and removal of the current instant has been made, before reading state
that must include that instant's executions and expiries. The controller's frame update does
not call it; the next Tick does. In a shared [UgasWorld](Jbltx.Ugas.Runtime.UgasWorld.md) it closes the instant of every
controller in it, in the one order of §9.3 rule 4.

```csharp
public void CloseInstant()
```

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_GetActiveCues"></a> GetActiveCues\(\)

The looping cue state of this GC, read without a notification (SPEC §12.4): one (tag, handle) pair for
each cue tag whose count is at least 1, naming the running instance that carries it and became active
first, in the order those instances became active (two tags of one instance in GameplayCues order).
Reading it sends nothing.
A restore sends no cue notification (§14.4): a host brings its looping cues to the restored state from
this list, once it has handled every notification sent before the restore.

```csharp
public List<(string Tag, int Handle)> GetActiveCues()
```

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [Tag](https://learn.microsoft.com/dotnet/api/system.valuetuple-system.string,system.int32-.tag), [int](https://learn.microsoft.com/dotnet/api/system.int32) [Handle](https://learn.microsoft.com/dotnet/api/system.valuetuple-system.string,system.int32-.handle)\)\>

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_NotifyRejected_Jbltx_Ugas_Definitions_GameplayEffectDefinition_"></a> NotifyRejected\(GameplayEffectDefinition\)

Records an application that failed before reaching the system (e.g. a tag gate).

```csharp
public void NotifyRejected(GameplayEffectDefinition effect)
```

#### Parameters

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_PromoteHeadlessQueues"></a> PromoteHeadlessQueues\(\)

Ends the queue staging of a restore (SPEC §14.3.4): a queue whose running instance a callback
removed before its successors were re-queued has no head, so its first waiting instance is
promoted now, as if its predecessor had just ended.

```csharp
public void PromoteHeadlessQueues()
```

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_RemoveEffect_System_Int32_"></a> RemoveEffect\(int\)

Removes an active effect by handle. Returns true if one was removed.

```csharp
public bool RemoveEffect(int handle)
```

#### Parameters

`handle` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_RestoreActive_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_System_Boolean_System_Double_System_Double_System_Int32_System_Int32_Jbltx_Ugas_Runtime_IUgasRuntime_System_Int32_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__System_Single___System_Collections_Generic_IReadOnlyList_Jbltx_Ugas_Runtime_AbilitySpecHandle__System_Int32_System_Nullable_Jbltx_Ugas_Prediction_UgasRandom__System_Single___System_ValueTuple_System_Collections_Generic_Dictionary_System_String_System_Single__System_Collections_Generic_Dictionary_System_String_System_Single___System_Collections_Generic_IReadOnlyDictionary_System_Int32_System_Single__"></a> RestoreActive\(GameplayEffectDefinition, int, bool, double, double, int, int, IUgasRuntime, int, IReadOnlyDictionary<string, float\>, float\[\], IReadOnlyList<AbilitySpecHandle\>, int, UgasRandom?, float\[\], \(Dictionary<string, float\> Source, Dictionary<string, float\> Target\), IReadOnlyDictionary<int, float\>\)

Re-applies a persisted active effect (SPEC §14.4 step 2) on this system's own clock, from the
§14.3 record fields: it expires <code class="paramref">remainingDuration</code> after [Now](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_Now), and
its scheduled execution j (j = 1, 2, …) is due at Now + <code class="paramref">timeToNextExecution</code>
+ (j − 1) × Period, computed from that anchor and never accumulated. Pass Period − PeriodElapsed
as <code class="paramref">timeToNextExecution</code>. <code class="paramref">executionCount</code> is the saved
ExecutionCount, which leaves the execution on application out (§14.3.3). Tags are re-granted, then
attributes recompute. It does NOT fire ExecuteOnApplication or re-execute the current period (§14.3.3 rule 2).

```csharp
public void RestoreActive(GameplayEffectDefinition effect, int level, bool hasDuration, double remainingDuration, double timeToNextExecution, int executionCount, int instanceCount, IUgasRuntime source = null, int instigatorId = -1, IReadOnlyDictionary<string, float> setByCaller = null, float[] captured = null, IReadOnlyList<AbilitySpecHandle> grantHandles = null, int handle = 0, UgasRandom? stream = null, float[] capturedValues = null, (Dictionary<string, float> Source, Dictionary<string, float> Target) applicationCaptures = default, IReadOnlyDictionary<int, float> customMagnitudes = null)
```

#### Parameters

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`hasDuration` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`remainingDuration` [double](https://learn.microsoft.com/dotnet/api/system.double)

`timeToNextExecution` [double](https://learn.microsoft.com/dotnet/api/system.double)

`executionCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`instanceCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`source` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

`instigatorId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`setByCaller` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

`captured` [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

`grantHandles` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)\>

`handle` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`stream` [UgasRandom](Jbltx.Ugas.Prediction.UgasRandom.md)?

`capturedValues` [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

`applicationCaptures` \([Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\> [Source](https://learn.microsoft.com/dotnet/api/system.valuetuple-system.collections.generic.dictionary-system.string,system.single-,system.collections.generic.dictionary-system.string,system.single--.source), [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\> [Target](https://learn.microsoft.com/dotnet/api/system.valuetuple-system.collections.generic.dictionary-system.string,system.single-,system.collections.generic.dictionary-system.string,system.single--.target)\)

`customMagnitudes` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_RestoreQueued_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_System_Double_Jbltx_Ugas_Runtime_IUgasRuntime_System_Int32_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__System_Single___System_Int32_System_Nullable_Jbltx_Ugas_Prediction_UgasRandom__System_Single___System_ValueTuple_System_Collections_Generic_Dictionary_System_String_System_Single__System_Collections_Generic_Dictionary_System_String_System_Single___System_Collections_Generic_IReadOnlyDictionary_System_Int32_System_Single__"></a> RestoreQueued\(GameplayEffectDefinition, int, double, IUgasRuntime, int, IReadOnlyDictionary<string, float\>, float\[\], int, UgasRandom?, float\[\], \(Dictionary<string, float\> Source, Dictionary<string, float\> Target\), IReadOnlyDictionary<int, float\>\)

Re-queues a persisted waiting RunInSequence instance (SPEC §14.3.4) behind the running one. It
has not started: it keeps <code class="paramref">duration</code> in full, holds no period progress, and
grants nothing until it is promoted. Call it in ascending QueueIndex after the running instance.

```csharp
public void RestoreQueued(GameplayEffectDefinition effect, int level, double duration, IUgasRuntime source = null, int instigatorId = -1, IReadOnlyDictionary<string, float> setByCaller = null, float[] captured = null, int handle = 0, UgasRandom? stream = null, float[] capturedValues = null, (Dictionary<string, float> Source, Dictionary<string, float> Target) applicationCaptures = default, IReadOnlyDictionary<int, float> customMagnitudes = null)
```

#### Parameters

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`duration` [double](https://learn.microsoft.com/dotnet/api/system.double)

`source` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

`instigatorId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`setByCaller` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

`captured` [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

`handle` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`stream` [UgasRandom](Jbltx.Ugas.Prediction.UgasRandom.md)?

`capturedValues` [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

`applicationCaptures` \([Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\> [Source](https://learn.microsoft.com/dotnet/api/system.valuetuple-system.collections.generic.dictionary-system.string,system.single-,system.collections.generic.dictionary-system.string,system.single--.source), [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\> [Target](https://learn.microsoft.com/dotnet/api/system.valuetuple-system.collections.generic.dictionary-system.string,system.single-,system.collections.generic.dictionary-system.string,system.single--.target)\)

`customMagnitudes` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_StartRestoredCues"></a> StartRestoredCues\(\)

Ends a restore (SPEC §14.4, §12.4): takes the Snapshot captures a snapshot did not carry (§9.4.2),
against the restored Current Values, then marks the cues of every instance restored since
[ClearForRestore()](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_ClearForRestore) as held. Nothing executes and no cue notification is sent (§14.4).

```csharp
public void StartRestoredCues()
```

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_Tick_System_Single_"></a> Tick\(float\)

Advances the effects clock by <code class="paramref">deltaSeconds</code> (§9.3). First closes the current
instant (anything still due at [Now](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_Now)), then processes every instant due strictly
before the new time, in time order: at each instant, periodic executions in activation order,
then expiries in activation order. Events due exactly at the new time stay pending until the
next Tick or [CloseInstant()](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_CloseInstant), so applications and removals made at that instant come
first. The result does not depend on how time is split into ticks (§9.3 rules 3 and 4).

```csharp
public void Tick(float deltaSeconds)
```

#### Parameters

`deltaSeconds` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Remarks

Reentrancy rule: time advances only from outside the effect system. A positive delta requested
while any effects operation is in progress (an application, removal, Tick or CloseInstant, including
the event subscribers, cue callbacks and wait continuations it runs before it commits) throws
[InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception): advancing there would move the clock under a mutation that
still schedules from the old time (e.g. a RunInSequence successor promoted by a removal). Use Tick(0)
or CloseInstant inside callbacks, or advance time once the outer call returns. Mid-commit calls are
deferred by the controller (see UgasController.DeferWhileCommitting) and run after it settles.
Callbacks run from the post-commit event flush may advance time.

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_OnCue"></a> OnCue

Raised for each distinct <code>GameplayCue.*</code> tag of an effect (SPEC §12.4): Execute on an instant /
periodic execution (handle -1). Add and Remove follow the count of the running instances on this GC that
carry the tag: Add when it goes 0 → 1 (handle = the instance that started), Remove when it goes 1 → 0
(handle = the instance whose end took it to 0). Carries tags only — never presentation assets.

```csharp
public event Action<string, CueNotifyType, int> OnCue
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action-3)<[string](https://learn.microsoft.com/dotnet/api/system.string), [CueNotifyType](Jbltx.Ugas.Cues.CueNotifyType.md), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_OnEffectEvent"></a> OnEffectEvent

Raised for every effect event: applied, executed, expired, removed, merged, queued, rejected.
Each carries its due time on [Now](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_Now)'s clock.

```csharp
public event Action<EffectEvent> OnEffectEvent
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action-1)<[EffectEvent](Jbltx.Ugas.Runtime.EffectEvent.md)\>

### <a id="Jbltx_Ugas_Runtime_GameplayEffectsSystem_OnEffectExecuted"></a> OnEffectExecuted

Raised when an Instant effect executes or a periodic tick fires (effect, level).

```csharp
public event Action<GameplayEffectDefinition, int> OnEffectExecuted
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action-2)<[GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md), [int](https://learn.microsoft.com/dotnet/api/system.int32)\>
