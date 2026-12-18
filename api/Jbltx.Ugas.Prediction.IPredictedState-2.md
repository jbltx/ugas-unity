# <a id="Jbltx_Ugas_Prediction_IPredictedState_2"></a> Interface IPredictedState<TState, TPayload\>

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

The predicted gameplay state of one owning GC, as a [PredictionClient<TState, TPayload>](Jbltx.Ugas.Prediction.PredictionClient-2.md)
sees it: something it can copy, apply nodes to, and advance in simulated time.

```csharp
public interface IPredictedState<TState, in TPayload> where TState : class
```

#### Type Parameters

`TState` 

`TPayload` 

## Methods

### <a id="Jbltx_Ugas_Prediction_IPredictedState_2_Clone"></a> Clone\(\)

An independent copy (checkpoint, unwind, authoritative baseline).

```csharp
TState Clone()
```

#### Returns

 TState

### <a id="Jbltx_Ugas_Prediction_IPredictedState_2_EndActivation_Jbltx_Ugas_Prediction_PredictionKey_"></a> EndActivation\(PredictionKey\)

Ends the activation of the node applied under <code class="paramref">key</code> after a local cancel (§13.4, §8.6):
removes the tag that node owns and keeps its cost and cooldown. No-op when the state holds none.

```csharp
void EndActivation(PredictionKey key)
```

#### Parameters

`key` [PredictionKey](Jbltx.Ugas.Prediction.PredictionKey.md)

### <a id="Jbltx_Ugas_Prediction_IPredictedState_2_HoldsActivation_Jbltx_Ugas_Prediction_PredictionKey_"></a> HoldsActivation\(PredictionKey\)

True while this state still holds the node under <code class="paramref">key</code> active (owns its tag).

```csharp
bool HoldsActivation(PredictionKey key)
```

#### Parameters

`key` [PredictionKey](Jbltx.Ugas.Prediction.PredictionKey.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Prediction_IPredictedState_2_Tick_System_Int64_"></a> Tick\(long\)

Advances simulated time (periodic effects) by <code class="paramref">milliseconds</code>.

```csharp
void Tick(long milliseconds)
```

#### Parameters

`milliseconds` [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_IPredictedState_2_TryApply_Jbltx_Ugas_Prediction_PredictionKey__1_"></a> TryApply\(PredictionKey, TPayload\)

Applies one node under <code class="paramref">key</code> when the state can afford it; returns false and
changes nothing otherwise.

```csharp
bool TryApply(PredictionKey key, TPayload payload)
```

#### Parameters

`key` [PredictionKey](Jbltx.Ugas.Prediction.PredictionKey.md)

`payload` TPayload

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
