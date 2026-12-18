# <a id="Jbltx_Ugas_Prediction_PredictionEventKind"></a> Enum PredictionEventKind

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

What a [PredictionClient<TState, TPayload>](Jbltx.Ugas.Prediction.PredictionClient-2.md) did, in order.

```csharp
public enum PredictionEventKind
```

## Fields

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_Predict"></a> `Predict = 0` 

An input applied speculatively ([Base](Jbltx.Ugas.Prediction.PredictionEvent.md#Jbltx_Ugas_Prediction_PredictionEvent_Base)).

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_Replay"></a> `Replay = 1` 

A journalled input re-applied on an authoritative baseline.

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_Ineligible"></a> `Ineligible = 2` 

A node was skipped: parent not applied or state refused it ([Key](Jbltx.Ugas.Prediction.PredictionEvent.md#Jbltx_Ugas_Prediction_PredictionEvent_Key)).

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_Unwind"></a> `Unwind = 3` 

Prediction failed after partial work and was rolled back.

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_Authority"></a> `Authority = 4` 

The input was not predicted; authority decides alone.

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_Send"></a> `Send = 5` 

The input was handed to transport (exactly once per Base).

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_ReplayStep"></a> `ReplayStep = 6` 

A recorded simulation step replayed ([Value](Jbltx.Ugas.Prediction.PredictionEvent.md#Jbltx_Ugas_Prediction_PredictionEvent_Value) is its frame).

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_Update"></a> `Update = 7` 

An authoritative update was accepted ([Value](Jbltx.Ugas.Prediction.PredictionEvent.md#Jbltx_Ugas_Prediction_PredictionEvent_Value) is its revision).

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_Expired"></a> `Expired = 8` 

The prediction window ran out; speculation was discarded.

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_Resync"></a> `Resync = 9` 

The replay suffix was unavailable; speculation was discarded until the next update.

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_Cancel"></a> `Cancel = 10` 

Local cancellation retired a group's presentation.

<a id="Jbltx_Ugas_Prediction_PredictionEventKind_Reconnect"></a> `Reconnect = 11` 

A new connection epoch freed every identity; speculation was discarded.
