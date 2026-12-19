# <a id="Jbltx_Ugas_Runtime_UgasException"></a> Class UgasException

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

Base type for exceptions raised by the UGAS runtime.

```csharp
public class UgasException : Exception, ISerializable
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Exception](https://learn.microsoft.com/dotnet/api/system.exception) ← 
[UgasException](Jbltx.Ugas.Runtime.UgasException.md)

#### Derived

[SnapshotRefusedException](Jbltx.Ugas.Runtime.SnapshotRefusedException.md), 
[UgasActivationException](Jbltx.Ugas.Runtime.UgasActivationException.md), 
[UgasDependencyException](Jbltx.Ugas.Runtime.UgasDependencyException.md)

#### Implements

[ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

## Constructors

### <a id="Jbltx_Ugas_Runtime_UgasException__ctor_System_String_"></a> UgasException\(string\)

```csharp
public UgasException(string message)
```

#### Parameters

`message` [string](https://learn.microsoft.com/dotnet/api/system.string)
