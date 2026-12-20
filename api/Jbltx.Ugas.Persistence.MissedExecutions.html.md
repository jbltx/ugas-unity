# <a id="Jbltx_Ugas_Persistence_MissedExecutions"></a> Class MissedExecutions

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

The scheduled executions of one instance that an offline advance lists and does not perform (SPEC §14.5
<code>MissedExecutions</code>).

```csharp
public sealed class MissedExecutions
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MissedExecutions](Jbltx.Ugas.Persistence.MissedExecutions.md)

## Fields

### <a id="Jbltx_Ugas_Persistence_MissedExecutions_Count"></a> Count

The listed executions: <code>Count</code> executions of the instance's schedule (§9.3 rule 1), the first at
[FirstAt](Jbltx.Ugas.Persistence.MissedExecutions.md#Jbltx_Ugas_Persistence_MissedExecutions_FirstAt), each next one [Period](Jbltx.Ugas.Persistence.MissedExecutions.md#Jbltx_Ugas_Persistence_MissedExecutions_Period) later. At least 1.

```csharp
public long Count
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Persistence_MissedExecutions_FirstAt"></a> FirstAt

Tick time after the capture of the first listed execution (0 &lt; FirstAt &lt;= elapsed).

```csharp
public double FirstAt
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Persistence_MissedExecutions_OnApplication"></a> OnApplication

True: the first listed execution is the execution on application of a record that started in the gap.

```csharp
public bool OnApplication
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Persistence_MissedExecutions_Owner"></a> Owner

The <code>OwnerActorID</code> of the snapshot that holds the instance: a handle is unique in one GC only (§9.9).

```csharp
public string Owner
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Persistence_MissedExecutions_Period"></a> Period

The instance's <code>Period</code>.

```csharp
public double Period
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Persistence_MissedExecutions_Record"></a> Record

The instance, as its record was in the document before the advance.

```csharp
public ActiveEffectRecord Record
```

#### Field Value

 [ActiveEffectRecord](Jbltx.Ugas.Persistence.ActiveEffectRecord.md)
