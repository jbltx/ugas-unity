# <a id="Jbltx_Ugas_Editor_Yaml_YamlMapping"></a> Class YamlMapping

Namespace: [Jbltx.Ugas.Editor.Yaml](Jbltx.Ugas.Editor.Yaml.md)  

An ordered mapping of string keys to child nodes.

```csharp
public sealed class YamlMapping : YamlNode
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md) ← 
[YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

## Fields

### <a id="Jbltx_Ugas_Editor_Yaml_YamlMapping_Children"></a> Children

```csharp
public readonly Dictionary<string, YamlNode> Children
```

#### Field Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)\>

### <a id="Jbltx_Ugas_Editor_Yaml_YamlMapping_Keys"></a> Keys

```csharp
public readonly List<string> Keys
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="Jbltx_Ugas_Editor_Yaml_YamlMapping_Add_System_String_Jbltx_Ugas_Editor_Yaml_YamlNode_"></a> Add\(string, YamlNode\)

```csharp
public void Add(string key, YamlNode value)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`value` [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlMapping_Get_System_String_"></a> Get\(string\)

```csharp
public YamlNode Get(string key)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlMapping_Has_System_String_"></a> Has\(string\)

```csharp
public bool Has(string key)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlMapping_TryGet_System_String_Jbltx_Ugas_Editor_Yaml_YamlNode__"></a> TryGet\(string, out YamlNode\)

```csharp
public bool TryGet(string key, out YamlNode value)
```

#### Parameters

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

`value` [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
