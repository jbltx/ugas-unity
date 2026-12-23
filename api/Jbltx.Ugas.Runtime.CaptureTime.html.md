# <a id="Jbltx_Ugas_Runtime_CaptureTime"></a> Enum CaptureTime

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

§9.5 <code>CaptureTime</code>: when a capture reads its attribute.

```csharp
public enum CaptureTime
```

## Fields

<a id="Jbltx_Ugas_Runtime_CaptureTime_OnApplication"></a> `OnApplication = 0` 

Read once, when the effect is applied (again on a <code>RunInMerge</code> merge), and kept with the instance.

<a id="Jbltx_Ugas_Runtime_CaptureTime_OnExecution"></a> `OnExecution = 1` 

Read each time the effect executes.
