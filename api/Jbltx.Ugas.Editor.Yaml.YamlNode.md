# <a id="Jbltx_Ugas_Editor_Yaml_YamlNode"></a> Class YamlNode

Namespace: [Jbltx.Ugas.Editor.Yaml](Jbltx.Ugas.Editor.Yaml.md)  

A minimal parsed YAML value: either a scalar (string), a mapping (ordered key/value), or a
sequence (list). The UGAS genre-pack entity files use a regular YAML subset, so this small
model is sufficient and keeps the package dependency-free for entity loading.

```csharp
public abstract class YamlNode
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

#### Derived

[YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md), 
[YamlScalar](Jbltx.Ugas.Editor.Yaml.YamlScalar.md), 
[YamlSequence](Jbltx.Ugas.Editor.Yaml.YamlSequence.md)

## Properties

### <a id="Jbltx_Ugas_Editor_Yaml_YamlNode_AsMapping"></a> AsMapping

Convenience: this node as a mapping, or null.

```csharp
public YamlMapping AsMapping { get; }
```

#### Property Value

 [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlNode_AsScalar"></a> AsScalar

Convenience: this node as a scalar, or null.

```csharp
public YamlScalar AsScalar { get; }
```

#### Property Value

 [YamlScalar](Jbltx.Ugas.Editor.Yaml.YamlScalar.md)

### <a id="Jbltx_Ugas_Editor_Yaml_YamlNode_AsSequence"></a> AsSequence

Convenience: this node as a sequence, or null.

```csharp
public YamlSequence AsSequence { get; }
```

#### Property Value

 [YamlSequence](Jbltx.Ugas.Editor.Yaml.YamlSequence.md)
