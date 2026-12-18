# <a id="Jbltx_Ugas_Definitions_AttributeBound"></a> Struct AttributeBound

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

A clamp bound: either a literal value or a reference to another attribute by name.

```csharp
[Serializable]
public struct AttributeBound
```


## Fields

### <a id="Jbltx_Ugas_Definitions_AttributeBound_AttributeReference"></a> AttributeReference

```csharp
public string AttributeReference
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_AttributeBound_Enabled"></a> Enabled

```csharp
[Tooltip("If true, use Literal; otherwise clamp to the named attribute's current value.")]
public bool Enabled
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_AttributeBound_IsReference"></a> IsReference

```csharp
public bool IsReference
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_AttributeBound_Literal"></a> Literal

```csharp
public float Literal
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

## Properties

### <a id="Jbltx_Ugas_Definitions_AttributeBound_Off"></a> Off

```csharp
public static AttributeBound Off { get; }
```

#### Property Value

 [AttributeBound](Jbltx.Ugas.Definitions.AttributeBound.md)

## Methods

### <a id="Jbltx_Ugas_Definitions_AttributeBound_FromLiteral_System_Single_"></a> FromLiteral\(float\)

```csharp
public static AttributeBound FromLiteral(float v)
```

#### Parameters

`v` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [AttributeBound](Jbltx.Ugas.Definitions.AttributeBound.md)

### <a id="Jbltx_Ugas_Definitions_AttributeBound_FromReference_System_String_"></a> FromReference\(string\)

```csharp
public static AttributeBound FromReference(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [AttributeBound](Jbltx.Ugas.Definitions.AttributeBound.md)
