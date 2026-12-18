# <a id="Jbltx_Ugas_Prediction_PredictionUpdate_1"></a> Class PredictionUpdate<TState\>

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

An authoritative update for the owning GC (§13.8.6).

```csharp
public sealed class PredictionUpdate<TState>
```

#### Type Parameters

`TState` 

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
`PredictionUpdate-1`

## Fields

### <a id="Jbltx_Ugas_Prediction_PredictionUpdate_1_CheckpointFrame"></a> CheckpointFrame

The client frame [State](Jbltx.Ugas.Prediction.PredictionUpdate-1.md#Jbltx_Ugas_Prediction_PredictionUpdate_1_State) represents: recorded steps at or before it are not replayed.

```csharp
public long CheckpointFrame
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionUpdate_1_CompleteHistory"></a> CompleteHistory

False when the replay suffix is unavailable.

```csharp
public bool CompleteHistory
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Prediction_PredictionUpdate_1_Epoch"></a> Epoch

Connection epoch, or <code>null</code> for the current one.

```csharp
public long? Epoch
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="Jbltx_Ugas_Prediction_PredictionUpdate_1_Included"></a> Included

Bases whose execution [State](Jbltx.Ugas.Prediction.PredictionUpdate-1.md#Jbltx_Ugas_Prediction_PredictionUpdate_1_State) already represents.

```csharp
public IReadOnlyCollection<long> Included
```

#### Field Value

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1)<[long](https://learn.microsoft.com/dotnet/api/system.int64)\>

### <a id="Jbltx_Ugas_Prediction_PredictionUpdate_1_Outcomes"></a> Outcomes

```csharp
public IReadOnlyList<PredictionOutcome> Outcomes
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[PredictionOutcome](Jbltx.Ugas.Prediction.PredictionOutcome.md)\>

### <a id="Jbltx_Ugas_Prediction_PredictionUpdate_1_Owner"></a> Owner

Owning GC, or <code>null</code> for the current one.

```csharp
public string Owner
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Prediction_PredictionUpdate_1_ResolvedThrough"></a> ResolvedThrough

The contiguous terminal watermark: every Base at or below it is resolved.

```csharp
public long ResolvedThrough
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionUpdate_1_Revision"></a> Revision

```csharp
public long Revision
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionUpdate_1_State"></a> State

```csharp
public TState State
```

#### Field Value

 TState
