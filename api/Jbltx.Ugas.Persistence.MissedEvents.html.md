# <a id="Jbltx_Ugas_Persistence_MissedEvents"></a> Class MissedEvents

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

What an offline advance lists and does not perform (SPEC §14.5 <code>MissedEvents</code>).

```csharp
public sealed class MissedEvents
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MissedEvents](Jbltx.Ugas.Persistence.MissedEvents.md)

## Fields

### <a id="Jbltx_Ugas_Persistence_MissedEvents_Executions"></a> Executions

The executions of the gap, one entry per instance, in the order the instances became active.

```csharp
public List<MissedExecutions> Executions
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[MissedExecutions](Jbltx.Ugas.Persistence.MissedExecutions.md)\>

### <a id="Jbltx_Ugas_Persistence_MissedEvents_Expirations"></a> Expirations

The expiries of the gap whose effect lists <code>ExpirationEffects</code>, in the order they were processed.

```csharp
public List<MissedExpiration> Expirations
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[MissedExpiration](Jbltx.Ugas.Persistence.MissedExpiration.md)\>
