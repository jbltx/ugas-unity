# <a id="Jbltx_Ugas_Definitions_AttributeSetDefinition"></a> Class AttributeSetDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

A named set of related attributes, authored as a Unity asset (SPEC §6). Serialized to
<code>.asset</code> YAML; imported from a spec <code>attribute_set.yaml</code> by the editor importer.

```csharp
[CreateAssetMenu(menuName = "UGAS/Attribute Set", fileName = "AttributeSetDefinition")]
public sealed class AttributeSetDefinition : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[AttributeSetDefinition](Jbltx.Ugas.Definitions.AttributeSetDefinition.md)

## Properties

### <a id="Jbltx_Ugas_Definitions_AttributeSetDefinition_Attributes"></a> Attributes

The attributes in this set.

```csharp
public IReadOnlyList<AttributeDefinition> Attributes { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[AttributeDefinition](Jbltx.Ugas.Definitions.AttributeDefinition.md)\>

### <a id="Jbltx_Ugas_Definitions_AttributeSetDefinition_Dependencies"></a> Dependencies

Names of attribute sets this set requires to be present.

```csharp
public IReadOnlyList<string> Dependencies { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_AttributeSetDefinition_SetName"></a> SetName

Unique set identifier.

```csharp
public string SetName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Definitions_AttributeSetDefinition_Populate_System_String_System_Collections_Generic_List_System_String__System_Collections_Generic_List_Jbltx_Ugas_Definitions_AttributeDefinition__System_String_System_String_"></a> Populate\(string, List<string\>, List<AttributeDefinition\>, string, string\)

Populates the asset (used by the editor importer).

```csharp
public void Populate(string setName, List<string> dependencies, List<AttributeDefinition> attributes, string displayName = null, string description = null)
```

#### Parameters

`setName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`dependencies` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`attributes` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[AttributeDefinition](Jbltx.Ugas.Definitions.AttributeDefinition.md)\>

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`description` [string](https://learn.microsoft.com/dotnet/api/system.string)
