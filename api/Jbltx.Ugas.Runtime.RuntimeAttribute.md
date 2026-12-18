# <a id="Jbltx_Ugas_Runtime_RuntimeAttribute"></a> Class RuntimeAttribute

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

A live attribute instance implementing the dual-value Base/Current pattern (SPEC §5).
[BaseValue](Jbltx.Ugas.Runtime.RuntimeAttribute.md#Jbltx_Ugas_Runtime_RuntimeAttribute_BaseValue) is permanent (changed by Instant effects, persisted);
[CurrentValue](Jbltx.Ugas.Runtime.RuntimeAttribute.md#Jbltx_Ugas_Runtime_RuntimeAttribute_CurrentValue) is derived by the aggregation kernel from the base value plus all
active modifiers and is not persisted.

```csharp
public sealed class RuntimeAttribute
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RuntimeAttribute](Jbltx.Ugas.Runtime.RuntimeAttribute.md)

## Constructors

### <a id="Jbltx_Ugas_Runtime_RuntimeAttribute__ctor_Jbltx_Ugas_Definitions_AttributeDefinition__"></a> RuntimeAttribute\(in AttributeDefinition\)

```csharp
public RuntimeAttribute(in AttributeDefinition definition)
```

#### Parameters

`definition` [AttributeDefinition](Jbltx.Ugas.Definitions.AttributeDefinition.md)

## Fields

### <a id="Jbltx_Ugas_Runtime_RuntimeAttribute_BaseValue"></a> BaseValue

```csharp
public float BaseValue
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_RuntimeAttribute_CurrentValue"></a> CurrentValue

```csharp
public float CurrentValue
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

## Properties

### <a id="Jbltx_Ugas_Runtime_RuntimeAttribute_Definition"></a> Definition

```csharp
public AttributeDefinition Definition { get; }
```

#### Property Value

 [AttributeDefinition](Jbltx.Ugas.Definitions.AttributeDefinition.md)

### <a id="Jbltx_Ugas_Runtime_RuntimeAttribute_Name"></a> Name

```csharp
public string Name { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Runtime_RuntimeAttribute_ToString"></a> ToString\(\)

Returns a string that represents the current object.

```csharp
public override string ToString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

A string that represents the current object.
