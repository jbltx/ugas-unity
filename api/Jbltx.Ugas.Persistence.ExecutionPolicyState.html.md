# <a id="Jbltx_Ugas_Persistence_ExecutionPolicyState"></a> Struct ExecutionPolicyState

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

A RunInSequence record's place in its queue (SPEC §14.3.4).

```csharp
public struct ExecutionPolicyState
```


## Fields

### <a id="Jbltx_Ugas_Persistence_ExecutionPolicyState_QueueIndex"></a> QueueIndex

0-based position in the queue of its effect: 0 is running, higher values wait, in order.

```csharp
public int QueueIndex
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)
