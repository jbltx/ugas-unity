# <a id="Jbltx_Ugas_Prediction_PredictionLimits"></a> Class PredictionLimits

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

Limits of one [PredictionClient<TState, TPayload>](Jbltx.Ugas.Prediction.PredictionClient-2.md) (§13.8.1, §13.8.2). All must be positive.

```csharp
public sealed class PredictionLimits
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[PredictionLimits](Jbltx.Ugas.Prediction.PredictionLimits.md)

## Fields

### <a id="Jbltx_Ugas_Prediction_PredictionLimits_MaxActions"></a> MaxActions

Speculative nodes per simulated frame.

```csharp
public int MaxActions
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Prediction_PredictionLimits_MaxFrames"></a> MaxFrames

Prediction window in simulated frames.

```csharp
public long MaxFrames
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionLimits_MaxMillis"></a> MaxMillis

Prediction window in local monotonic milliseconds.

```csharp
public long MaxMillis
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionLimits_MaxRequests"></a> MaxRequests

Identities held from submit until the watermark passes their Base.

```csharp
public int MaxRequests
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)
