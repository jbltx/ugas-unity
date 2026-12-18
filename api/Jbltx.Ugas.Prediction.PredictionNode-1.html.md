# <a id="Jbltx_Ugas_Prediction_PredictionNode_1"></a> Class PredictionNode<TPayload\>

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

One node of a prediction group: the root (Sub 0, no parent) or a same-frame dependent whose parent
has a lower Sub. <code class="typeparamref">TPayload</code> is what [IPredictedState<TState, TPayload>](Jbltx.Ugas.Prediction.IPredictedState-2.md)
applies; it takes part in request identity through `Default`.

```csharp
public sealed class PredictionNode<TPayload>
```

#### Type Parameters

`TPayload` 

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
`PredictionNode-1`

## Fields

### <a id="Jbltx_Ugas_Prediction_PredictionNode_1_AuthorityOnly"></a> AuthorityOnly

Suppresses the presentation overlay too.

```csharp
public bool AuthorityOnly
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Prediction_PredictionNode_1_Parent"></a> Parent

The parent's Sub, or <code>null</code> for the root.

```csharp
public int? Parent
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)?

### <a id="Jbltx_Ugas_Prediction_PredictionNode_1_Payload"></a> Payload

Treat as immutable once submitted: the client copies the request and its nodes but keeps the payload
by reference, and replays it after authoritative updates. Use a value type or an immutable class;
mutating a submitted reference payload makes replay diverge from what was predicted and sent.

```csharp
public TPayload Payload
```

#### Field Value

 TPayload

### <a id="Jbltx_Ugas_Prediction_PredictionNode_1_Sub"></a> Sub

```csharp
public int Sub
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Prediction_PredictionNode_1_Target"></a> Target

Another GC this node presents on. Creates a presentation overlay only, never a mutation of it.

```csharp
public string Target
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)
