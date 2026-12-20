# <a id="Jbltx_Ugas_Runtime_EffectEventKind"></a> Enum EffectEventKind

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

What happened to a gameplay effect (SPEC §9.1, §9.3, §9.6).

```csharp
public enum EffectEventKind
```

## Fields

<a id="Jbltx_Ugas_Runtime_EffectEventKind_Applied"></a> `Applied = 0` 

An instance became active, or an Instant effect was applied. A queued instance that starts running is Applied then.

<a id="Jbltx_Ugas_Runtime_EffectEventKind_Executed"></a> `Executed = 1` 

A periodic execution, including the one from ExecuteOnApplication. Never raised for an Instant application.

<a id="Jbltx_Ugas_Runtime_EffectEventKind_Expired"></a> `Expired = 2` 

A HasDuration instance reached its end.

<a id="Jbltx_Ugas_Runtime_EffectEventKind_Removed"></a> `Removed = 3` 

An instance, or a queued entry, was removed explicitly.

<a id="Jbltx_Ugas_Runtime_EffectEventKind_Merged"></a> `Merged = 4` 

A RunInMerge application folded into the existing instance.

<a id="Jbltx_Ugas_Runtime_EffectEventKind_Queued"></a> `Queued = 5` 

A RunInSequence application waits behind the running instance.

<a id="Jbltx_Ugas_Runtime_EffectEventKind_Rejected"></a> `Rejected = 6` 

The application failed and changed nothing (§9.1).

<a id="Jbltx_Ugas_Runtime_EffectEventKind_Refreshed"></a> `Refreshed = 7` 

An application at MaxInstances under RefreshDuration: no instance was made, the running ones were extended (§9.6).
