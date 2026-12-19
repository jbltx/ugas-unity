# <a id="Jbltx_Ugas_Runtime_ActivationAttempt"></a> Class ActivationAttempt

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

One activation request under an immutable attempt ID (§8.8.1), distinct from the ability's grant.
The controller owns it; callers only read it.

```csharp
public sealed class ActivationAttempt
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ActivationAttempt](Jbltx.Ugas.Runtime.ActivationAttempt.md)

## Properties

### <a id="Jbltx_Ugas_Runtime_ActivationAttempt_AbilityName"></a> AbilityName

The ability the request named, or the name of the grant it named by handle (null if unknown).

```csharp
public string AbilityName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_ActivationAttempt_Deadline"></a> Deadline

Monotonic milliseconds at which the attempt fails if still pending.

```csharp
public double Deadline { get; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_ActivationAttempt_Handle"></a> Handle

The grant this attempt is for (§8.8.1: a request names the grant by its handle). For a request by ability
name, the grant that admitted it; invalid when none did.

```csharp
public AbilitySpecHandle Handle { get; }
```

#### Property Value

 [AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)

### <a id="Jbltx_Ugas_Runtime_ActivationAttempt_Id"></a> Id

```csharp
public string Id { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_ActivationAttempt_Outcome"></a> Outcome

Null while pending.

```csharp
public ActivationOutcome? Outcome { get; }
```

#### Property Value

 [ActivationOutcome](Jbltx.Ugas.Runtime.ActivationOutcome.md)?

### <a id="Jbltx_Ugas_Runtime_ActivationAttempt_Phase"></a> Phase

```csharp
public ActivationPhase Phase { get; }
```

#### Property Value

 [ActivationPhase](Jbltx.Ugas.Runtime.ActivationPhase.md)

### <a id="Jbltx_Ugas_Runtime_ActivationAttempt_RequestedByHandle"></a> RequestedByHandle

True when the request named a grant handle rather than an ability name.

```csharp
public bool RequestedByHandle { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_ActivationAttempt_SetByCaller"></a> SetByCaller

The SetByCaller values the request carries (null when none).

```csharp
public IReadOnlyDictionary<string, float> SetByCaller { get; }
```

#### Property Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Runtime_ActivationAttempt_StartOrder"></a> StartOrder

Position among the controller's known attempts.

```csharp
public int StartOrder { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_ActivationAttempt_TimeoutMs"></a> TimeoutMs

The resolved timeout (default applied); part of the payload.

```csharp
public double TimeoutMs { get; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)
