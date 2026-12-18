# <a id="Jbltx_Ugas_Definitions_PeriodDefinition"></a> Struct PeriodDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

Periodic execution settings for a durational effect (SPEC §9).

```csharp
[Serializable]
public struct PeriodDefinition
```


## Fields

### <a id="Jbltx_Ugas_Definitions_PeriodDefinition_ExecuteOnApplication"></a> ExecuteOnApplication

```csharp
public bool ExecuteOnApplication
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_PeriodDefinition_Period"></a> Period

Seconds between periodic executions; 0 = not periodic. A double, so a period such as 1/60
keeps the precision the schedule needs (60 executions land on a 1 s expiry). Assets saved
with the earlier float field upgrade losslessly.

```csharp
[Tooltip("Seconds between periodic executions. 0 = not periodic.")]
public double Period
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)
