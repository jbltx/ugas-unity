# <a id="Jbltx_Ugas_Definitions_ActionSetDefinition"></a> Class ActionSetDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

A context-based group of input actions that are active together (SPEC §11.3): the tag-driven
contexts that switch input schemes (e.g. <code>OnFoot</code> vs <code>InVehicle</code>). A set is active
only while the owning GC's tags satisfy [RequiredTags](Jbltx.Ugas.Definitions.ActionSetDefinition.md#Jbltx_Ugas_Definitions_ActionSetDefinition_RequiredTags) (all present) and
[BlockedTags](Jbltx.Ugas.Definitions.ActionSetDefinition.md#Jbltx_Ugas_Definitions_ActionSetDefinition_BlockedTags) (none present) — the same rules that gate abilities. Higher
[Priority](Jbltx.Ugas.Definitions.ActionSetDefinition.md#Jbltx_Ugas_Definitions_ActionSetDefinition_Priority) wins when active sets share an action; an [Exclusive](Jbltx.Ugas.Definitions.ActionSetDefinition.md#Jbltx_Ugas_Definitions_ActionSetDefinition_Exclusive) set
suppresses other non-exclusive sets at or below its priority.

```csharp
[CreateAssetMenu(menuName = "UGAS/Action Set", fileName = "ActionSetDefinition")]
public sealed class ActionSetDefinition : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[ActionSetDefinition](Jbltx.Ugas.Definitions.ActionSetDefinition.md)

## Properties

### <a id="Jbltx_Ugas_Definitions_ActionSetDefinition_Actions"></a> Actions

```csharp
public IReadOnlyList<string> Actions { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_ActionSetDefinition_BlockedTags"></a> BlockedTags

```csharp
public IReadOnlyList<string> BlockedTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_ActionSetDefinition_Exclusive"></a> Exclusive

```csharp
public bool Exclusive { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_ActionSetDefinition_Priority"></a> Priority

```csharp
public int Priority { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Definitions_ActionSetDefinition_RequiredTags"></a> RequiredTags

```csharp
public IReadOnlyList<string> RequiredTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_ActionSetDefinition_SetName"></a> SetName

```csharp
public string SetName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Definitions_ActionSetDefinition_Populate_System_String_System_Collections_Generic_List_System_String__System_Int32_System_Collections_Generic_List_System_String__System_Collections_Generic_List_System_String__System_Boolean_"></a> Populate\(string, List<string\>, int, List<string\>, List<string\>, bool\)

Populates the asset (editor importer / authoring / tests).

```csharp
public void Populate(string setName, List<string> actions, int priority, List<string> requiredTags, List<string> blockedTags, bool exclusive = false)
```

#### Parameters

`setName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`actions` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`requiredTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`blockedTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`exclusive` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
