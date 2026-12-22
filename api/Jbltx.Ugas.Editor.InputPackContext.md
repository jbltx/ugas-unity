# <a id="Jbltx_Ugas_Editor_InputPackContext"></a> Class InputPackContext

Namespace: [Jbltx.Ugas.Editor](Jbltx.Ugas.Editor.md)  

What an input mapping needs from the rest of its pack (§11.5, §11.6): the Input Modifiers its bindings
reference by name, and the value type of each Action, which tells a chord from an axis binding. Built from
the pack's other entity files (e.g. <code>input_modifiers.yaml</code>, <code>input_actions.yaml</code>).

```csharp
public sealed class InputPackContext
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[InputPackContext](Jbltx.Ugas.Editor.InputPackContext.md)

## Fields

### <a id="Jbltx_Ugas_Editor_InputPackContext_Empty"></a> Empty

An empty context: no modifier resolves and no action value type is known.

```csharp
public static readonly InputPackContext Empty
```

#### Field Value

 [InputPackContext](Jbltx.Ugas.Editor.InputPackContext.md)

### <a id="Jbltx_Ugas_Editor_InputPackContext_SourceFiles"></a> SourceFiles

The files the context depends on, for import dependencies. From [FromFiles(IEnumerable<(string path, string text)>)](Jbltx.Ugas.Editor.InputPackContext.md#Jbltx_Ugas_Editor_InputPackContext_FromFiles_System_Collections_Generic_IEnumerable_System_ValueTuple_System_String_System_String___): those that
contributed a modifier or an action, plus those that failed to parse. From [FromDirectory(string, string)](Jbltx.Ugas.Editor.InputPackContext.md#Jbltx_Ugas_Editor_InputPackContext_FromDirectory_System_String_System_String_):
every candidate file of the folder, since any of them (even an empty one) may gain a modifier or action.

```csharp
public readonly List<string> SourceFiles
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Editor_InputPackContext_UnreadableFiles"></a> UnreadableFiles

The pack files that failed to parse, with their parse error.

```csharp
public readonly List<(string path, string error)> UnreadableFiles
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [path](https://learn.microsoft.com/dotnet/api/system.valuetuple-system.string,system.string-.path), [string](https://learn.microsoft.com/dotnet/api/system.string) [error](https://learn.microsoft.com/dotnet/api/system.valuetuple-system.string,system.string-.error)\)\>

## Methods

### <a id="Jbltx_Ugas_Editor_InputPackContext_FromDirectory_System_String_System_String_"></a> FromDirectory\(string, string\)

Builds the context from every <code>*.yaml</code> and <code>*.ugasentity</code> file in <code class="paramref">directory</code>.

```csharp
public static InputPackContext FromDirectory(string directory, string exceptPath = null)
```

#### Parameters

`directory` [string](https://learn.microsoft.com/dotnet/api/system.string)

`exceptPath` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [InputPackContext](Jbltx.Ugas.Editor.InputPackContext.md)

### <a id="Jbltx_Ugas_Editor_InputPackContext_FromFiles_System_Collections_Generic_IEnumerable_System_ValueTuple_System_String_System_String___"></a> FromFiles\(IEnumerable<\(string path, string text\)\>\)

Builds the context from (path, text) pairs. Files that do not parse contribute nothing, but stay in
[SourceFiles](Jbltx.Ugas.Editor.InputPackContext.md#Jbltx_Ugas_Editor_InputPackContext_SourceFiles) and [UnreadableFiles](Jbltx.Ugas.Editor.InputPackContext.md#Jbltx_Ugas_Editor_InputPackContext_UnreadableFiles).

```csharp
public static InputPackContext FromFiles(IEnumerable<(string path, string text)> files)
```

#### Parameters

`files` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<\([string](https://learn.microsoft.com/dotnet/api/system.string) [path](https://learn.microsoft.com/dotnet/api/system.valuetuple-system.string,system.string-.path), [string](https://learn.microsoft.com/dotnet/api/system.string) [text](https://learn.microsoft.com/dotnet/api/system.valuetuple-system.string,system.string-.text)\)\>

#### Returns

 [InputPackContext](Jbltx.Ugas.Editor.InputPackContext.md)

### <a id="Jbltx_Ugas_Editor_InputPackContext_IsAction_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> IsAction\(YamlMapping\)

Whether a document is an Input Action (§11.2): its <code>kind</code> says so, or, without one, it has a valueType.

```csharp
public static bool IsAction(YamlMapping m)
```

#### Parameters

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_InputPackContext_IsCandidateFile_System_String_"></a> IsCandidateFile\(string\)

Whether <code class="paramref">path</code> may hold pack entities: a <code>*.yaml</code> or <code>*.ugasentity</code> file.

```csharp
public static bool IsCandidateFile(string path)
```

#### Parameters

`path` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_InputPackContext_IsModifier_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> IsModifier\(YamlMapping\)

Whether a document is an Input Modifier (§11.6): its <code>kind</code> says so, or, without a kind, a type, a
name and only modifier fields.

```csharp
public static bool IsModifier(YamlMapping m)
```

#### Parameters

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_InputPackContext_ParseModifier_Jbltx_Ugas_Editor_Yaml_YamlMapping_Jbltx_Ugas_Input_InputModifierDefinition__"></a> ParseModifier\(YamlMapping, out InputModifierDefinition\)

Maps a modifier document; returns an error when it is invalid. Params the document omits take the
defaults of §11.6 Parameter Defaults (spec main / draft.19): PressThreshold 0.5, MultiplierX/Y the value
of Multiplier, SwizzleOrder XYZ, and otherwise a value that changes nothing.

```csharp
public static string ParseModifier(YamlMapping m, out InputModifierDefinition def)
```

#### Parameters

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

`def` [InputModifierDefinition](Jbltx.Ugas.Input.InputModifierDefinition.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Editor_InputPackContext_TryGetActionValueType_System_String_Jbltx_Ugas_Definitions_InputValueType__"></a> TryGetActionValueType\(string, out InputValueType\)

The value type of <code class="paramref">action</code>, if an action file of the pack declares it.

```csharp
public bool TryGetActionValueType(string action, out InputValueType valueType)
```

#### Parameters

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

`valueType` [InputValueType](Jbltx.Ugas.Definitions.InputValueType.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_InputPackContext_TryGetModifier_System_String_Jbltx_Ugas_Input_InputModifierDefinition__System_String__"></a> TryGetModifier\(string, out InputModifierDefinition, out string\)

Resolves a modifier by name; on failure <code class="paramref">error</code> says why.

```csharp
public bool TryGetModifier(string name, out InputModifierDefinition modifier, out string error)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`modifier` [InputModifierDefinition](Jbltx.Ugas.Input.InputModifierDefinition.md)

`error` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
