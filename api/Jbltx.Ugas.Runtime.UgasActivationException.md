# <a id="Jbltx_Ugas_Runtime_UgasActivationException"></a> Class UgasActivationException

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

Thrown by [BeginActivation(string, AbilitySpecHandle, double?, IReadOnlyDictionary<string, float>)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_BeginActivation_System_String_Jbltx_Ugas_Runtime_AbilitySpecHandle_System_Nullable_System_Double__System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__); the controller is left unchanged.

```csharp
public sealed class UgasActivationException : UgasException, ISerializable
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Exception](https://learn.microsoft.com/dotnet/api/system.exception) ← 
[UgasException](Jbltx.Ugas.Runtime.UgasException.md) ← 
[UgasActivationException](Jbltx.Ugas.Runtime.UgasActivationException.md)

#### Implements

[ISerializable](https://learn.microsoft.com/dotnet/api/system.runtime.serialization.iserializable)

## Constructors

### <a id="Jbltx_Ugas_Runtime_UgasActivationException__ctor_Jbltx_Ugas_Runtime_ActivationError_"></a> UgasActivationException\(ActivationError\)

```csharp
public UgasActivationException(ActivationError error)
```

#### Parameters

`error` [ActivationError](Jbltx.Ugas.Runtime.ActivationError.md)

## Properties

### <a id="Jbltx_Ugas_Runtime_UgasActivationException_Error"></a> Error

```csharp
public ActivationError Error { get; }
```

#### Property Value

 [ActivationError](Jbltx.Ugas.Runtime.ActivationError.md)
