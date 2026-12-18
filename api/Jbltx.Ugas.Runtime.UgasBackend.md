# <a id="Jbltx_Ugas_Runtime_UgasBackend"></a> Class UgasBackend

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

Reports the active aggregation backend. The DOTS path is selected automatically when the
package is compiled with <code>com.unity.entities</code> present (which defines <code>UGAS_DOTS</code>);
otherwise the managed path is used. Both call the same [AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md),
so behaviour is identical — only performance differs.

```csharp
public static class UgasBackend
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UgasBackend](Jbltx.Ugas.Runtime.UgasBackend.md)

## Properties

### <a id="Jbltx_Ugas_Runtime_UgasBackend_Active"></a> Active

The kind of backend in effect.

```csharp
public static UgasBackendKind Active { get; }
```

#### Property Value

 [UgasBackendKind](Jbltx.Ugas.Runtime.UgasBackendKind.md)

### <a id="Jbltx_Ugas_Runtime_UgasBackend_BurstAvailable"></a> BurstAvailable

True when Burst is available for the managed path's hot loops.

```csharp
public static bool BurstAvailable { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_UgasBackend_DotsAvailable"></a> DotsAvailable

True when the DOTS-accelerated backend is compiled in.

```csharp
public static bool DotsAvailable { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
