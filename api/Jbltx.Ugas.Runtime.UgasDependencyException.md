# <a id="Jbltx_Ugas_Runtime_UgasDependencyException"></a> Class UgasDependencyException

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

Thrown when an attribute set's declared dependencies are not satisfied (SPEC §6).

```csharp
public sealed class UgasDependencyException : UgasException, ISerializable
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Exception](https://learn.microsoft.com/dotnet/api/system.exception) ← 
[UgasException](Jbltx.Ugas.Runtime.UgasException.md) ← 
[UgasDependencyException](Jbltx.Ugas.Runtime.UgasDependencyException.md)

#### Implements

[ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

## Constructors

### <a id="Jbltx_Ugas_Runtime_UgasDependencyException__ctor_System_String_"></a> UgasDependencyException\(string\)

```csharp
public UgasDependencyException(string message)
```

#### Parameters

`message` [string](https://learn.microsoft.com/dotnet/api/system.string)
