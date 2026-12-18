# <a id="Jbltx_Ugas_Prediction_PredictionRequest_1"></a> Class PredictionRequest<TPayload\>

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

One independent input submitted to authority (§13.4). [Predictable](Jbltx.Ugas.Prediction.PredictionRequest-1.md#Jbltx_Ugas_Prediction_PredictionRequest_1_Predictable) false stands for any
failed eligibility check; [LocalFailure](Jbltx.Ugas.Prediction.PredictionRequest-1.md#Jbltx_Ugas_Prediction_PredictionRequest_1_LocalFailure) and [LateNonPredictable](Jbltx.Ugas.Prediction.PredictionRequest-1.md#Jbltx_Ugas_Prediction_PredictionRequest_1_LateNonPredictable) make prediction
fail after partial work, which is unwound.

```csharp
public sealed class PredictionRequest<TPayload>
```

#### Type Parameters

`TPayload` 

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
`PredictionRequest-1`

## Fields

### <a id="Jbltx_Ugas_Prediction_PredictionRequest_1_Base"></a> Base

```csharp
public long Base
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionRequest_1_LateNonPredictable"></a> LateNonPredictable

```csharp
public bool LateNonPredictable
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Prediction_PredictionRequest_1_LocalFailure"></a> LocalFailure

```csharp
public bool LocalFailure
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Prediction_PredictionRequest_1_Nodes"></a> Nodes

```csharp
public IReadOnlyList<PredictionNode<TPayload>> Nodes
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[PredictionNode](Jbltx.Ugas.Prediction.PredictionNode-1.md)<TPayload\>\>

### <a id="Jbltx_Ugas_Prediction_PredictionRequest_1_Predictable"></a> Predictable

```csharp
public bool Predictable
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="Jbltx_Ugas_Prediction_PredictionRequest_1_SameIdentity_Jbltx_Ugas_Prediction_PredictionRequest__0__"></a> SameIdentity\(PredictionRequest<TPayload\>\)

Retransmission test: same payload after defaults (an absent field equals its default).

```csharp
public bool SameIdentity(PredictionRequest<TPayload> other)
```

#### Parameters

`other` [PredictionRequest](Jbltx.Ugas.Prediction.PredictionRequest-1.md)<TPayload\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
