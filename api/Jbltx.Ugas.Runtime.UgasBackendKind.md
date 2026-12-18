# <a id="Jbltx_Ugas_Runtime_UgasBackendKind"></a> Enum UgasBackendKind

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

Which aggregation backend is compiled into this build.

```csharp
public enum UgasBackendKind
```

## Fields

<a id="Jbltx_Ugas_Runtime_UgasBackendKind_Managed"></a> `Managed = 0` 

The managed MonoBehaviour path (always available).

<a id="Jbltx_Ugas_Runtime_UgasBackendKind_Dots"></a> `Dots = 1` 

The DOTS/Burst-accelerated ECS path (when com.unity.entities is installed).
