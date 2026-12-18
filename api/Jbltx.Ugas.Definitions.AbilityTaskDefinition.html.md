# <a id="Jbltx_Ugas_Definitions_AbilityTaskDefinition"></a> Struct AbilityTaskDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

A single ability-task entry (SPEC §10).

```csharp
[Serializable]
public struct AbilityTaskDefinition
```


## Fields

### <a id="Jbltx_Ugas_Definitions_AbilityTaskDefinition_Params"></a> Params

```csharp
public List<TaskParam> Params
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[TaskParam](Jbltx.Ugas.Definitions.TaskParam.md)\>

### <a id="Jbltx_Ugas_Definitions_AbilityTaskDefinition_Priority"></a> Priority

```csharp
[Tooltip("Tick scheduling priority when the per-frame budget is exhausted; higher ticks first.")]
public int Priority
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Definitions_AbilityTaskDefinition_TickInterval"></a> TickInterval

```csharp
[Tooltip("Seconds between ticks; 0 = every frame. Only meaningful for ticking tasks.")]
public float TickInterval
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Definitions_AbilityTaskDefinition_Type"></a> Type

```csharp
[Tooltip("Task type identifier, e.g. PlayMontage, WaitGameplayEvent.")]
public string Type
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)
