# <a id="Jbltx_Ugas_Definitions_OverflowPolicy"></a> Enum OverflowPolicy

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

What an application at an effect's MaxInstances does (SPEC §9.6).

```csharp
public enum OverflowPolicy
```

## Fields

<a id="Jbltx_Ugas_Definitions_OverflowPolicy_Reject"></a> `Reject = 0` 

The application fails and changes nothing (§9.1 test 5).

<a id="Jbltx_Ugas_Definitions_OverflowPolicy_RefreshDuration"></a> `RefreshDuration = 1` 

No instance is made; every running instance ends at the later of its end and now + Duration.

<a id="Jbltx_Ugas_Definitions_OverflowPolicy_ReplaceOldest"></a> `ReplaceOldest = 2` 

The new instance is made, then the oldest instance is removed.
