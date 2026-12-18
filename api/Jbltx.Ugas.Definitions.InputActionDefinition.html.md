# <a id="Jbltx_Ugas_Definitions_InputActionDefinition"></a> Class InputActionDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

A named, semantic input intent (SPEC §11.2) — the logical "what" (e.g. <code>Fire</code>), decoupled
from any device's "how". The [Name](Jbltx.Ugas.Definitions.InputActionDefinition.md#Jbltx_Ugas_Definitions_InputActionDefinition_Name) is what an ability's InputID resolves to (exact
string match, §11.2), so gameplay binds to actions, never to hardware.

```csharp
[CreateAssetMenu(menuName = "UGAS/Input Action", fileName = "InputActionDefinition")]
public sealed class InputActionDefinition : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[InputActionDefinition](Jbltx.Ugas.Definitions.InputActionDefinition.md)

## Properties

### <a id="Jbltx_Ugas_Definitions_InputActionDefinition_ActionTags"></a> ActionTags

```csharp
public IReadOnlyList<string> ActionTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_InputActionDefinition_ConsumeInput"></a> ConsumeInput

```csharp
public bool ConsumeInput { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_InputActionDefinition_Name"></a> Name

```csharp
public string Name { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_InputActionDefinition_TriggerBehavior"></a> TriggerBehavior

```csharp
public InputTriggerBehavior TriggerBehavior { get; }
```

#### Property Value

 [InputTriggerBehavior](Jbltx.Ugas.Definitions.InputTriggerBehavior.md)

### <a id="Jbltx_Ugas_Definitions_InputActionDefinition_ValueType"></a> ValueType

```csharp
public InputValueType ValueType { get; }
```

#### Property Value

 [InputValueType](Jbltx.Ugas.Definitions.InputValueType.md)

## Methods

### <a id="Jbltx_Ugas_Definitions_InputActionDefinition_Populate_System_String_Jbltx_Ugas_Definitions_InputValueType_Jbltx_Ugas_Definitions_InputTriggerBehavior_System_Boolean_System_Collections_Generic_List_System_String__"></a> Populate\(string, InputValueType, InputTriggerBehavior, bool, List<string\>\)

Populates the asset (editor importer / authoring / tests).

```csharp
public void Populate(string actionName, InputValueType valueType, InputTriggerBehavior triggerBehavior, bool consumeInput = true, List<string> actionTags = null)
```

#### Parameters

`actionName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`valueType` [InputValueType](Jbltx.Ugas.Definitions.InputValueType.md)

`triggerBehavior` [InputTriggerBehavior](Jbltx.Ugas.Definitions.InputTriggerBehavior.md)

`consumeInput` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`actionTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>
