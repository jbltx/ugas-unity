# <a id="Jbltx_Ugas_Editor_Yaml_YamlParser"></a> Class YamlParser

Namespace: [Jbltx.Ugas.Editor.Yaml](Jbltx.Ugas.Editor.Yaml.md)  

A small, dependency-free parser for the regular YAML subset used by the UGAS genre-pack
entity files. It supports:

<ul><li>block mappings (<code>key: value</code>) with 2-space-style indentation,</li><li>block sequences (<code>- item</code>), including <code>- key: value</code> maps inside sequences,</li><li>scalar values (bare or single/double quoted), <code>#</code> comments, and blank lines,</li><li>flow mappings (<code>{a: 1, b: 2}</code>) and flow sequences (<code>[a, b]</code>), nested, and
spanning several lines,</li><li>several documents separated by <code>---</code> (see [ParseAll(string)](Jbltx.Ugas.Editor.Yaml.YamlParser.md#Jbltx_Ugas_Editor_Yaml_YamlParser_ParseAll_System_String_)).</li></ul>

It rejects anchors, aliases, tags, and block scalars (<code>|</code>/<code>&gt;</code>) with a
[YamlParseException](Jbltx.Ugas.Editor.Yaml.YamlParseException.md) so unsupported input fails loudly rather than silently
mis-parsing. For the authoritative JSON schema variants, use Newtonsoft directly instead.

```csharp
public static class YamlParser
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[YamlParser](Jbltx.Ugas.Editor.Yaml.YamlParser.md)

## Methods

### <a id="Jbltx_Ugas_Editor_Yaml_YamlParser_AsBool_Jbltx_Ugas_Editor_Yaml_YamlNode_System_Boolean_"></a> AsBool\(YamlNode, bool\)

Interprets a scalar node as a bool: the core-schema spellings <code>true True TRUE</code> and
<code>false False FALSE</code>. Anything else returns <code class="paramref">fallback</code>.

```csharp
public static bool AsBool(YamlNode node, bool fallback = false)
```

#### Parameters

`node` [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

`fallback` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlParser_AsDouble_Jbltx_Ugas_Editor_Yaml_YamlNode_System_Double_"></a> AsDouble\(YamlNode, double\)

Interprets a scalar node as a double using invariant culture, without passing through float.

```csharp
public static double AsDouble(YamlNode node, double fallback = 0)
```

#### Parameters

`node` [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

`fallback` [double](https://learn.microsoft.com/dotnet/api/system.double)

#### Returns

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlParser_AsFloat_Jbltx_Ugas_Editor_Yaml_YamlNode_System_Single_"></a> AsFloat\(YamlNode, float\)

Interprets a scalar node as a float using invariant culture.

```csharp
public static float AsFloat(YamlNode node, float fallback = 0)
```

#### Parameters

`node` [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

`fallback` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlParser_AsInt_Jbltx_Ugas_Editor_Yaml_YamlNode_System_Int32_"></a> AsInt\(YamlNode, int\)

Interprets a scalar node as an int using invariant culture.

```csharp
public static int AsInt(YamlNode node, int fallback = 0)
```

#### Parameters

`node` [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

`fallback` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlParser_AsString_Jbltx_Ugas_Editor_Yaml_YamlNode_"></a> AsString\(YamlNode\)

Interprets a scalar node as a string (null/empty for the YAML null sentinels).

```csharp
public static string AsString(YamlNode node)
```

#### Parameters

`node` [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlParser_AsStringList_Jbltx_Ugas_Editor_Yaml_YamlNode_"></a> AsStringList\(YamlNode\)

Reads a sequence-of-scalars node into a string list (empty if absent).

```csharp
public static List<string> AsStringList(YamlNode node)
```

#### Parameters

`node` [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Editor_Yaml_YamlParser_IsAbsent_Jbltx_Ugas_Editor_Yaml_YamlNode_"></a> IsAbsent\(YamlNode\)

Whether a node is absent or the YAML null (an omitted field, which takes its schema default). Unquoted
core-schema nulls count: empty, <code>~</code>, <code>null</code>, <code>Null</code>, <code>NULL</code>. A quoted scalar never does.

```csharp
public static bool IsAbsent(YamlNode node)
```

#### Parameters

`node` [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlParser_Parse_System_String_"></a> Parse\(string\)

Parse a single YAML document into a [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md) tree. A stream holding several
documents (separated by <code>---</code>) is an error here; use [ParseAll(string)](Jbltx.Ugas.Editor.Yaml.YamlParser.md#Jbltx_Ugas_Editor_Yaml_YamlParser_ParseAll_System_String_) for it.

```csharp
public static YamlNode Parse(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlParser_ParseAll_System_String_"></a> ParseAll\(string\)

Parse every document of a YAML stream, in order. Documents are separated by a <code>---</code>
line (a UGAS pack entity file may hold several entities this way); empty documents, such as
one before a leading <code>---</code>, are skipped.

```csharp
public static List<YamlNode> ParseAll(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)\>

### <a id="Jbltx_Ugas_Editor_Yaml_YamlParser_TryParseNumber_Jbltx_Ugas_Editor_Yaml_YamlNode_System_Double__"></a> TryParseNumber\(YamlNode, out double\)

Strictly reads an unquoted numeric scalar, including the YAML core-schema spellings <code>.nan .NaN .NAN</code>
and <code>.inf .Inf .INF</code> with an optional sign. Other spellings (<code>.nAn</code>, <code>NaN</code>, <code>Infinity</code>)
are not numbers. False for a quoted or non-numeric scalar, a mapping or a sequence.

```csharp
public static bool TryParseNumber(YamlNode node, out double value)
```

#### Parameters

`node` [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

`value` [double](https://learn.microsoft.com/dotnet/api/system.double)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
