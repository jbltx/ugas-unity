# <a id="Jbltx_Ugas_Runtime_ActivationPhase"></a> Enum ActivationPhase

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

Where an activation attempt is in its §8.8 life.

```csharp
public enum ActivationPhase
```

## Fields

<a id="Jbltx_Ugas_Runtime_ActivationPhase_Pending"></a> `Pending = 0` 

PendingConfirmation: waiting for the validation result; nothing committed.

<a id="Jbltx_Ugas_Runtime_ActivationPhase_Active"></a> `Active = 1` 

Committed; the activation has not ended.

<a id="Jbltx_Ugas_Runtime_ActivationPhase_Ended"></a> `Ended = 2` 

No longer live: rejected, cancelled, or an accepted activation that ended.
