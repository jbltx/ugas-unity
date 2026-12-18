# <a id="Jbltx_Ugas_Prediction_PredictionOutcome"></a> Struct PredictionOutcome

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

The server's complete result for one Base: one flag per node, in Sub order.

```csharp
public readonly struct PredictionOutcome
```


## Constructors

### <a id="Jbltx_Ugas_Prediction_PredictionOutcome__ctor_System_Int64_System_Collections_Generic_IReadOnlyList_System_Boolean__"></a> PredictionOutcome\(long, IReadOnlyList<bool\>\)

```csharp
public PredictionOutcome(long @base, IReadOnlyList<bool> accepted)
```

#### Parameters

`base` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`accepted` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

## Fields

### <a id="Jbltx_Ugas_Prediction_PredictionOutcome_Accepted"></a> Accepted

```csharp
public readonly IReadOnlyList<bool> Accepted
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

### <a id="Jbltx_Ugas_Prediction_PredictionOutcome_Base"></a> Base

```csharp
public readonly long Base
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)
