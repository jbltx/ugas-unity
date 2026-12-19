# <a id="Jbltx_Ugas_Runtime_SnapshotRefusedException"></a> Class SnapshotRefusedException

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

Thrown when a load of a snapshot is refused (SPEC §14.4.1). [Reason](Jbltx.Ugas.Runtime.SnapshotRefusedException.md#Jbltx_Ugas_Runtime_SnapshotRefusedException_Reason) is the §14.4.1 reason
(<code>malformed</code>, <code>content-mismatch</code>, ...). A refused load changes nothing.

```csharp
public sealed class SnapshotRefusedException : UgasException, ISerializable
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Exception](https://learn.microsoft.com/dotnet/api/system.exception) ← 
[UgasException](Jbltx.Ugas.Runtime.UgasException.md) ← 
[SnapshotRefusedException](Jbltx.Ugas.Runtime.SnapshotRefusedException.md)

#### Implements

[ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

## Constructors

### <a id="Jbltx_Ugas_Runtime_SnapshotRefusedException__ctor_System_String_System_String_"></a> SnapshotRefusedException\(string, string\)

```csharp
public SnapshotRefusedException(string reason, string message)
```

#### Parameters

`reason` [string](https://learn.microsoft.com/dotnet/api/system.string)

`message` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="Jbltx_Ugas_Runtime_SnapshotRefusedException_Reason"></a> Reason

```csharp
public string Reason { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)
