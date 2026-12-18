# <a id="Jbltx_Ugas_Runtime_RuntimeAttributeSet"></a> Class RuntimeAttributeSet

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

A live attribute-set instance (SPEC §6): a named collection of [RuntimeAttribute](Jbltx.Ugas.Runtime.RuntimeAttribute.md)
created from an [AttributeSetDefinition](Jbltx.Ugas.Definitions.AttributeSetDefinition.md). Stores the attributes and resolves clamp
bounds (including bounds that reference another attribute's current value, e.g. Health →
MaxHealth). The actual aggregation is driven by [UgasController](Jbltx.Ugas.Runtime.UgasController.md) via the shared
kernel.

```csharp
public sealed class RuntimeAttributeSet
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[RuntimeAttributeSet](Jbltx.Ugas.Runtime.RuntimeAttributeSet.md)

## Constructors

### <a id="Jbltx_Ugas_Runtime_RuntimeAttributeSet__ctor_Jbltx_Ugas_Definitions_AttributeSetDefinition_"></a> RuntimeAttributeSet\(AttributeSetDefinition\)

```csharp
public RuntimeAttributeSet(AttributeSetDefinition definition)
```

#### Parameters

`definition` [AttributeSetDefinition](Jbltx.Ugas.Definitions.AttributeSetDefinition.md)

## Properties

### <a id="Jbltx_Ugas_Runtime_RuntimeAttributeSet_Attributes"></a> Attributes

```csharp
public IEnumerable<RuntimeAttribute> Attributes { get; }
```

#### Property Value

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[RuntimeAttribute](Jbltx.Ugas.Runtime.RuntimeAttribute.md)\>

### <a id="Jbltx_Ugas_Runtime_RuntimeAttributeSet_Definition"></a> Definition

```csharp
public AttributeSetDefinition Definition { get; }
```

#### Property Value

 [AttributeSetDefinition](Jbltx.Ugas.Definitions.AttributeSetDefinition.md)

### <a id="Jbltx_Ugas_Runtime_RuntimeAttributeSet_Dependencies"></a> Dependencies

```csharp
public IReadOnlyList<string> Dependencies { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Runtime_RuntimeAttributeSet_Name"></a> Name

```csharp
public string Name { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Runtime_RuntimeAttributeSet_Get_System_String_"></a> Get\(string\)

```csharp
public RuntimeAttribute Get(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [RuntimeAttribute](Jbltx.Ugas.Runtime.RuntimeAttribute.md)

### <a id="Jbltx_Ugas_Runtime_RuntimeAttributeSet_Has_System_String_"></a> Has\(string\)

```csharp
public bool Has(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_RuntimeAttributeSet_ResolveClamp_Jbltx_Ugas_Definitions_AttributeDefinition__System_Func_System_String_System_Nullable_System_Single___System_Boolean__System_Single__System_Boolean__System_Single__"></a> ResolveClamp\(in AttributeDefinition, Func<string, float?\>, out bool, out float, out bool, out float\)

Resolves the clamp bounds for an attribute. Attribute-reference bounds are looked up via
<code class="paramref">resolveRef</code>, which should return the current value of the referenced
attribute (searching across all sets on the controller).

```csharp
public static void ResolveClamp(in AttributeDefinition def, Func<string, float?> resolveRef, out bool hasMin, out float min, out bool hasMax, out float max)
```

#### Parameters

`def` [AttributeDefinition](Jbltx.Ugas.Definitions.AttributeDefinition.md)

`resolveRef` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)?\>

`hasMin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`min` [float](https://learn.microsoft.com/dotnet/api/system.single)

`hasMax` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`max` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_RuntimeAttributeSet_TryGet_System_String_Jbltx_Ugas_Runtime_RuntimeAttribute__"></a> TryGet\(string, out RuntimeAttribute\)

```csharp
public bool TryGet(string name, out RuntimeAttribute attribute)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`attribute` [RuntimeAttribute](Jbltx.Ugas.Runtime.RuntimeAttribute.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
