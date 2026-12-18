# <a id="Jbltx_Ugas_Definitions_AttributeDefinition"></a> Struct AttributeDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

An attribute declaration (SPEC §5). Serialized inline inside an attribute set asset.

```csharp
[Serializable]
public struct AttributeDefinition
```


## Fields

### <a id="Jbltx_Ugas_Definitions_AttributeDefinition_Category"></a> Category

```csharp
public AttributeCategory Category
```

#### Field Value

 [AttributeCategory](Jbltx.Ugas.Definitions.AttributeCategory.md)

### <a id="Jbltx_Ugas_Definitions_AttributeDefinition_DefaultBaseValue"></a> DefaultBaseValue

```csharp
[Tooltip("Initial base value.")]
public float DefaultBaseValue
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Definitions_AttributeDefinition_Description"></a> Description

```csharp
[TextArea]
public string Description
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_AttributeDefinition_DisplayName"></a> DisplayName

```csharp
[Header("Metadata")]
public string DisplayName
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_AttributeDefinition_Max"></a> Max

```csharp
public AttributeBound Max
```

#### Field Value

 [AttributeBound](Jbltx.Ugas.Definitions.AttributeBound.md)

### <a id="Jbltx_Ugas_Definitions_AttributeDefinition_Min"></a> Min

```csharp
public AttributeBound Min
```

#### Field Value

 [AttributeBound](Jbltx.Ugas.Definitions.AttributeBound.md)

### <a id="Jbltx_Ugas_Definitions_AttributeDefinition_Name"></a> Name

```csharp
[Tooltip("Unique identifier for this attribute.")]
public string Name
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_AttributeDefinition_Replication"></a> Replication

```csharp
public AttributeReplication Replication
```

#### Field Value

 [AttributeReplication](Jbltx.Ugas.Definitions.AttributeReplication.md)

### <a id="Jbltx_Ugas_Definitions_AttributeDefinition_UICategory"></a> UICategory

```csharp
public string UICategory
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)
