# <a id="Jbltx_Ugas_Editor_Yaml_YamlScalar"></a> Class YamlScalar

Namespace: [Jbltx.Ugas.Editor.Yaml](Jbltx.Ugas.Editor.Yaml.md)  

A leaf scalar value, retained as raw text plus a quoted flag for typing decisions.

```csharp
public sealed class YamlScalar : YamlNode
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md) ← 
[YamlScalar](Jbltx.Ugas.Editor.Yaml.YamlScalar.md)

## Constructors

### <a id="Jbltx_Ugas_Editor_Yaml_YamlScalar__ctor_System_String_System_Boolean_"></a> YamlScalar\(string, bool\)

```csharp
public YamlScalar(string raw, bool wasQuoted)
```

#### Parameters

`raw` [string](https://learn.microsoft.com/dotnet/api/system.string)

`wasQuoted` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Fields

### <a id="Jbltx_Ugas_Editor_Yaml_YamlScalar_Raw"></a> Raw

```csharp
public string Raw
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlScalar_WasQuoted"></a> WasQuoted

```csharp
public bool WasQuoted
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="Jbltx_Ugas_Editor_Yaml_YamlScalar_ToString"></a> ToString\(\)

Returns a string that represents the current object.

```csharp
public override string ToString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

A string that represents the current object.
