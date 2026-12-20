# <a id="Jbltx_Ugas_Persistence_MissedExpiration"></a> Class MissedExpiration

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

An instance that expired in the gap of an offline advance and whose effect lists <code>ExpirationEffects</code> (SPEC §9.2,
§14.5 <code>MissedExpiration</code>): the applications its expiry would have made, listed and not made.

```csharp
public sealed class MissedExpiration
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MissedExpiration](Jbltx.Ugas.Persistence.MissedExpiration.md)

## Fields

### <a id="Jbltx_Ugas_Persistence_MissedExpiration_At"></a> At

Tick time after the capture of its expiry (0 &lt; At &lt;= elapsed).

```csharp
public double At
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Persistence_MissedExpiration_Effects"></a> Effects

The names its effect's <code>ExpirationEffects</code> lists that the game data has, in listed order.

```csharp
public List<string> Effects
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Persistence_MissedExpiration_Owner"></a> Owner

The <code>OwnerActorID</code> of the snapshot that held the instance.

```csharp
public string Owner
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Persistence_MissedExpiration_Record"></a> Record

The instance, as its record was in the document before the advance.

```csharp
public ActiveEffectRecord Record
```

#### Field Value

 [ActiveEffectRecord](Jbltx.Ugas.Persistence.ActiveEffectRecord.md)
