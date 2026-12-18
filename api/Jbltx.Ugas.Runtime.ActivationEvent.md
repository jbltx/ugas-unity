# <a id="Jbltx_Ugas_Runtime_ActivationEvent"></a> Enum ActivationEvent

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

What [OnActivationAttempt](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_OnActivationAttempt) reports.

```csharp
public enum ActivationEvent
```

## Fields

<a id="Jbltx_Ugas_Runtime_ActivationEvent_Pending"></a> `Pending = 0` 

Entered PendingConfirmation.

<a id="Jbltx_Ugas_Runtime_ActivationEvent_Rejected"></a> `Rejected = 1` 

Failed at start, by result, by recheck, by commit failure, or by deadline.

<a id="Jbltx_Ugas_Runtime_ActivationEvent_Accepted"></a> `Accepted = 2` 

Committed.

<a id="Jbltx_Ugas_Runtime_ActivationEvent_Cancelled"></a> `Cancelled = 3` 

Cancelled or retired while pending.

<a id="Jbltx_Ugas_Runtime_ActivationEvent_Ended"></a> `Ended = 4` 

An accepted activation ended (cancellation, ungrant, or its tasks completed).
