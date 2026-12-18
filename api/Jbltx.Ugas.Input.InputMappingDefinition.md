# <a id="Jbltx_Ugas_Input_InputMappingDefinition"></a> Class InputMappingDefinition

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

Authored device→action bindings for one action set + platform (SPEC §11.5). The runtime resolves
them each frame against an [IInputSource](Jbltx.Ugas.Input.IInputSource.md) via [InputMappingResolver](Jbltx.Ugas.Input.InputMappingResolver.md).

```csharp
[CreateAssetMenu(menuName = "UGAS/Input Mapping", fileName = "InputMappingDefinition")]
public sealed class InputMappingDefinition : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[InputMappingDefinition](Jbltx.Ugas.Input.InputMappingDefinition.md)

## Properties

### <a id="Jbltx_Ugas_Input_InputMappingDefinition_ActionSet"></a> ActionSet

```csharp
public string ActionSet { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Input_InputMappingDefinition_Bindings"></a> Bindings

```csharp
public IReadOnlyList<InputBinding> Bindings { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[InputBinding](Jbltx.Ugas.Input.InputBinding.md)\>

### <a id="Jbltx_Ugas_Input_InputMappingDefinition_Platform"></a> Platform

```csharp
public string Platform { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Input_InputMappingDefinition_Populate_System_String_System_String_System_Collections_Generic_List_Jbltx_Ugas_Input_InputBinding__"></a> Populate\(string, string, List<InputBinding\>\)

```csharp
public void Populate(string actionSet, string platform, List<InputBinding> bindings)
```

#### Parameters

`actionSet` [string](https://learn.microsoft.com/dotnet/api/system.string)

`platform` [string](https://learn.microsoft.com/dotnet/api/system.string)

`bindings` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[InputBinding](Jbltx.Ugas.Input.InputBinding.md)\>
