# <a id="Jbltx_Ugas_Prediction_PredictionClient_2"></a> Class PredictionClient<TState, TPayload\>

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

The owning client of one GC in one connection epoch (SPEC §13.4, §13.5, §13.8): allocates and checks
prediction identities, predicts what it can and submits every input to authority exactly once,
journals speculative work per simulated frame, and replays it on each accepted authoritative update.

```csharp
public sealed class PredictionClient<TState, TPayload> where TState : class, IPredictedState<TState, TPayload>
```

#### Type Parameters

`TState` 

`TPayload` 

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
`PredictionClient-2`

## Remarks

Transport-agnostic and single-threaded: [Sent](Jbltx.Ugas.Prediction.PredictionClient-2.md#Jbltx_Ugas_Prediction_PredictionClient_2_Sent) hands inputs to the caller, and time is
injected through [Advance(long, long, long?)](Jbltx.Ugas.Prediction.PredictionClient-2.md#Jbltx_Ugas_Prediction_PredictionClient_2_Advance_System_Int64_System_Int64_System_Nullable_System_Int64__). Every rejected operation throws
[PredictionException](Jbltx.Ugas.Prediction.PredictionException.md) and leaves the client unchanged, except an invalid authoritative
update, which also forces resynchronisation (§13.8.6).

## Constructors

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2__ctor__0_Jbltx_Ugas_Prediction_PredictionLimits_System_Int64_System_String_"></a> PredictionClient\(TState, PredictionLimits, long, string\)

```csharp
public PredictionClient(TState initial, PredictionLimits limits = null, long epoch = 1, string owner = null)
```

#### Parameters

`initial` TState

`limits` [PredictionLimits](Jbltx.Ugas.Prediction.PredictionLimits.md)

`epoch` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`owner` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Epoch"></a> Epoch

```csharp
public long Epoch { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Frame"></a> Frame

```csharp
public long Frame { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_HistoryFrames"></a> HistoryFrames

Simulated frames held for replay.

```csharp
public int HistoryFrames { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_JournalBases"></a> JournalBases

Bases of journalled speculative inputs, in record order.

```csharp
public IEnumerable<long> JournalBases { get; }
```

#### Property Value

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_NextBase"></a> NextBase

The next Base [Submit(PredictionRequest<TPayload>)](Jbltx.Ugas.Prediction.PredictionClient-2.md#Jbltx_Ugas_Prediction_PredictionClient_2_Submit_Jbltx_Ugas_Prediction_PredictionRequest__1__) accepts.

```csharp
public long NextBase { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Now"></a> Now

```csharp
public long Now { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Overlays"></a> Overlays

Presentation overlays on other GCs, in Base then Sub order.

```csharp
public IEnumerable<PredictionKey> Overlays { get; }
```

#### Property Value

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[PredictionKey](Jbltx.Ugas.Prediction.PredictionKey.md)\>

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Owner"></a> Owner

```csharp
public string Owner { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Pending"></a> Pending

Held identities without a terminal outcome, ascending.

```csharp
public IEnumerable<long> Pending { get; }
```

#### Property Value

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Ready"></a> Ready

False while awaiting authority after a discard: nothing is predicted.

```csharp
public bool Ready { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Revision"></a> Revision

```csharp
public long Revision { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_State"></a> State

The predicted state: the last authoritative baseline plus replayed speculation.

```csharp
public TState State { get; }
```

#### Property Value

 TState

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Watermark"></a> Watermark

Contiguous terminal watermark: Bases at or below it are retired.

```csharp
public long Watermark { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Methods

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Advance_System_Int64_System_Int64_System_Nullable_System_Int64__"></a> Advance\(long, long, long?\)

Advances local monotonic time by <code class="paramref">milliseconds</code> over <code class="paramref">frames</code>
simulated steps that simulate <code class="paramref">simulationMs</code> of game time (defaults to the wall
time). Totals split so step i ends at floor(total * i / frames). With no frames only the clock moves
and expiry is checked; per-frame action capacity is not reset.

```csharp
public void Advance(long milliseconds, long frames = 1, long? simulationMs = null)
```

#### Parameters

`milliseconds` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`frames` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`simulationMs` [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_ApplyUpdate_Jbltx_Ugas_Prediction_PredictionUpdate__0__"></a> ApplyUpdate\(PredictionUpdate<TState\>\)

Applies an authoritative update (§13.8.6): ignored, unvalidated, when the epoch or owner differs or the
revision is not newer. An invalid update discards speculation (resync) and throws. Otherwise the state becomes the new baseline, outcomes are recorded, identities at or below
the watermark retire, and the journal suffix after the checkpoint replays on top, minus inputs the state
already incorporates.

```csharp
public void ApplyUpdate(PredictionUpdate<TState> update)
```

#### Parameters

`update` [PredictionUpdate](Jbltx.Ugas.Prediction.PredictionUpdate-1.md)<TState\>

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Cancel_System_Int64_"></a> Cancel\(long\)

Local cancellation (§13.4): ends the group's local activation. Its nodes lose their owned tags and
presentation now, on every replay, and in later authoritative states, until the request is past the
watermark and a state no longer holds it active. Cost and cooldown stay; authority still decides the outcome.

```csharp
public void Cancel(long @base)
```

#### Parameters

`base` [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Receipt_System_Int64_"></a> Receipt\(long\)

Authority received <code class="paramref">base</code>. Resolves nothing and frees nothing.

```csharp
public void Receipt(long @base)
```

#### Parameters

`base` [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Reconnect_System_Int64_System_String_"></a> Reconnect\(long, string\)

Starts connection epoch <code class="paramref">epoch</code> (§13.8.4): every held identity, outcome and
presentation retirement is freed, revision, watermark and Base allocation restart, and speculation is
discarded until the first update of the new epoch. The owner is kept unless <code class="paramref">owner</code> is given.

```csharp
public void Reconnect(long epoch, string owner = null)
```

#### Parameters

`epoch` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`owner` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Submit_Jbltx_Ugas_Prediction_PredictionRequest__1__"></a> Submit\(PredictionRequest<TPayload\>\)

Submits one independent input (§13.4). A Base at or below the watermark is retired and ignored;
a known Base with the same identity is a retransmission and changes nothing. Otherwise the Base
must be [NextBase](Jbltx.Ugas.Prediction.PredictionClient-2.md#Jbltx_Ugas_Prediction_PredictionClient_2_NextBase), the request budget must have room, and the group must be shaped as
a root at Sub 0 followed by dependents in increasing Sub order whose parents come before them.

```csharp
public void Submit(PredictionRequest<TPayload> request)
```

#### Parameters

`request` [PredictionRequest](Jbltx.Ugas.Prediction.PredictionRequest-1.md)<TPayload\>

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Event"></a> Event

Every client step in order: predictions, replays, sends, updates, discards.

```csharp
public event Action<PredictionEvent> Event
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action-1)<[PredictionEvent](Jbltx.Ugas.Prediction.PredictionEvent.md)\>

### <a id="Jbltx_Ugas_Prediction_PredictionClient_2_Sent"></a> Sent

Raised once per newly allocated input, after any prediction. Retransmissions are the caller's.

```csharp
public event Action<PredictionRequest<TPayload>> Sent
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action-1)<[PredictionRequest](Jbltx.Ugas.Prediction.PredictionRequest-1.md)<TPayload\>\>
