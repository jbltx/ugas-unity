# <a id="Jbltx_Ugas_Prediction"></a> Namespace Jbltx.Ugas.Prediction

### Classes

 [PredictionClient<TState, TPayload\>](Jbltx.Ugas.Prediction.PredictionClient-2.md)

The owning client of one GC in one connection epoch (SPEC §13.4, §13.5, §13.8): allocates and checks
prediction identities, predicts what it can and submits every input to authority exactly once,
journals speculative work per simulated frame, and replays it on each accepted authoritative update.

 [PredictionException](Jbltx.Ugas.Prediction.PredictionException.md)

A rejected prediction operation. The client is left unchanged, except that a rejected update forces resync.

 [PredictionLimits](Jbltx.Ugas.Prediction.PredictionLimits.md)

Limits of one [PredictionClient<TState, TPayload>](Jbltx.Ugas.Prediction.PredictionClient-2.md) (§13.8.1, §13.8.2). All must be positive.

 [PredictionNode<TPayload\>](Jbltx.Ugas.Prediction.PredictionNode-1.md)

One node of a prediction group: the root (Sub 0, no parent) or a same-frame dependent whose parent
has a lower Sub. <code class="typeparamref">TPayload</code> is what [IPredictedState<TState, TPayload>](Jbltx.Ugas.Prediction.IPredictedState-2.md)
applies; it takes part in request identity through `Default`.

 [PredictionRequest<TPayload\>](Jbltx.Ugas.Prediction.PredictionRequest-1.md)

One independent input submitted to authority (§13.4). [Predictable](Jbltx.Ugas.Prediction.PredictionRequest-1.md#Jbltx_Ugas_Prediction_PredictionRequest_1_Predictable) false stands for any
failed eligibility check; [LocalFailure](Jbltx.Ugas.Prediction.PredictionRequest-1.md#Jbltx_Ugas_Prediction_PredictionRequest_1_LocalFailure) and [LateNonPredictable](Jbltx.Ugas.Prediction.PredictionRequest-1.md#Jbltx_Ugas_Prediction_PredictionRequest_1_LateNonPredictable) make prediction
fail after partial work, which is unwound.

 [PredictionUpdate<TState\>](Jbltx.Ugas.Prediction.PredictionUpdate-1.md)

An authoritative update for the owning GC (§13.8.6).

### Structs

 [PredictionEvent](Jbltx.Ugas.Prediction.PredictionEvent.md)

 [PredictionKey](Jbltx.Ugas.Prediction.PredictionKey.md)

A prediction identity (SPEC §13.4): the <code>Base</code> of one independent input and the <code>Sub</code> of one
node in its same-frame group. Keys order numerically by Base, then Sub, so <code>2:0</code> precedes <code>10:0</code>.

 [PredictionOutcome](Jbltx.Ugas.Prediction.PredictionOutcome.md)

The server's complete result for one Base: one flag per node, in Sub order.

 [StreamState](Jbltx.Ugas.Prediction.StreamState.md)

A saved stream (§9.5.1, §14.3.6): the profile name, the generator state, the increment and the number of raw
words drawn. The next word depends on [State](Jbltx.Ugas.Prediction.StreamState.md#Jbltx_Ugas_Prediction_StreamState_State) and [Increment](Jbltx.Ugas.Prediction.StreamState.md#Jbltx_Ugas_Prediction_StreamState_Increment) alone; [Draws](Jbltx.Ugas.Prediction.StreamState.md#Jbltx_Ugas_Prediction_StreamState_Draws)
is a count for checks and reports. A document writes <code>State</code> and <code>Increment</code> as decimal text.

 [UgasRandom](Jbltx.Ugas.Prediction.UgasRandom.md)

The deterministic RNG profile <code>ugas-pcg32-v1</code> (SPEC §9.5.1): PCG XSH-RR 64/32 seeded from a
server group <code>Seed</code> and a stream selector <code>Sub</code>. Predicting peers that share the profile,
seed and cursor draw identical values, and reconciliation replay (§13.5) re-draws them.

### Interfaces

 [IPredictedState<TState, TPayload\>](Jbltx.Ugas.Prediction.IPredictedState-2.md)

The predicted gameplay state of one owning GC, as a [PredictionClient<TState, TPayload>](Jbltx.Ugas.Prediction.PredictionClient-2.md)
sees it: something it can copy, apply nodes to, and advance in simulated time.

### Enums

 [PredictionError](Jbltx.Ugas.Prediction.PredictionError.md)

 [PredictionEventKind](Jbltx.Ugas.Prediction.PredictionEventKind.md)

What a [PredictionClient<TState, TPayload>](Jbltx.Ugas.Prediction.PredictionClient-2.md) did, in order.
