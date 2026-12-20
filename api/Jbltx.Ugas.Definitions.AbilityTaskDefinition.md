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

## Methods

### <a id="Jbltx_Ugas_Definitions_AbilityTaskDefinition_DecodeTasks_System_String_"></a> DecodeTasks\(string\)

Decodes a value written by [EncodeTasks(IEnumerable<AbilityTaskDefinition>)](Jbltx.Ugas.Definitions.AbilityTaskDefinition.md#Jbltx_Ugas_Definitions_AbilityTaskDefinition_EncodeTasks_System_Collections_Generic_IEnumerable_Jbltx_Ugas_Definitions_AbilityTaskDefinition__); an empty or absent value is no task.

```csharp
public static List<AbilityTaskDefinition> DecodeTasks(string value)
```

#### Parameters

`value` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[AbilityTaskDefinition](Jbltx.Ugas.Definitions.AbilityTaskDefinition.md)\>

### <a id="Jbltx_Ugas_Definitions_AbilityTaskDefinition_EncodeTasks_System_Collections_Generic_IEnumerable_Jbltx_Ugas_Definitions_AbilityTaskDefinition__"></a> EncodeTasks\(IEnumerable<AbilityTaskDefinition\>\)

Encodes task definitions as one param value: the <code>Tasks</code> param of a <code>WaitAny</code> (§10.8), whose
children are task definitions. A child's own <code>Tasks</code> param nests the same way.

```csharp
public static string EncodeTasks(IEnumerable<AbilityTaskDefinition> tasks)
```

#### Parameters

`tasks` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[AbilityTaskDefinition](Jbltx.Ugas.Definitions.AbilityTaskDefinition.md)\>

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)
