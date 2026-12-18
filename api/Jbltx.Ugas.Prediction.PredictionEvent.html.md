# <a id="Jbltx_Ugas_Prediction_PredictionEvent"></a> Struct PredictionEvent

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

```csharp
public readonly struct PredictionEvent
```


## Constructors

### <a id="Jbltx_Ugas_Prediction_PredictionEvent__ctor_Jbltx_Ugas_Prediction_PredictionEventKind_System_Int64_Jbltx_Ugas_Prediction_PredictionKey_"></a> PredictionEvent\(PredictionEventKind, long, PredictionKey\)

```csharp
public PredictionEvent(PredictionEventKind kind, long value, PredictionKey key = default)
```

#### Parameters

`kind` [PredictionEventKind](Jbltx.Ugas.Prediction.PredictionEventKind.md)

`value` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`key` [PredictionKey](Jbltx.Ugas.Prediction.PredictionKey.md)

## Fields

### <a id="Jbltx_Ugas_Prediction_PredictionEvent_Key"></a> Key

```csharp
public readonly PredictionKey Key
```

#### Field Value

 [PredictionKey](Jbltx.Ugas.Prediction.PredictionKey.md)

### <a id="Jbltx_Ugas_Prediction_PredictionEvent_Kind"></a> Kind

```csharp
public readonly PredictionEventKind Kind
```

#### Field Value

 [PredictionEventKind](Jbltx.Ugas.Prediction.PredictionEventKind.md)

### <a id="Jbltx_Ugas_Prediction_PredictionEvent_Value"></a> Value

Base, frame or revision, depending on [Kind](Jbltx.Ugas.Prediction.PredictionEvent.md#Jbltx_Ugas_Prediction_PredictionEvent_Kind).

```csharp
public readonly long Value
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Properties

### <a id="Jbltx_Ugas_Prediction_PredictionEvent_Base"></a> Base

```csharp
public long Base { get; }
```

#### Property Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)
