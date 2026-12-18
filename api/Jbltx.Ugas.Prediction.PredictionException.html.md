# <a id="Jbltx_Ugas_Prediction_PredictionException"></a> Class PredictionException

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

A rejected prediction operation. The client is left unchanged, except that a rejected update forces resync.

```csharp
public sealed class PredictionException : Exception, ISerializable
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Exception](https://learn.microsoft.com/dotnet/api/system.exception) ← 
[PredictionException](Jbltx.Ugas.Prediction.PredictionException.md)

#### Implements

[ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

## Constructors

### <a id="Jbltx_Ugas_Prediction_PredictionException__ctor_Jbltx_Ugas_Prediction_PredictionError_"></a> PredictionException\(PredictionError\)

```csharp
public PredictionException(PredictionError error)
```

#### Parameters

`error` [PredictionError](Jbltx.Ugas.Prediction.PredictionError.md)

## Properties

### <a id="Jbltx_Ugas_Prediction_PredictionException_Error"></a> Error

```csharp
public PredictionError Error { get; }
```

#### Property Value

 [PredictionError](Jbltx.Ugas.Prediction.PredictionError.md)
