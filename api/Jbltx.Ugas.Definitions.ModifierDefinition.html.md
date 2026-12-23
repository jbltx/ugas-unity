# <a id="Jbltx_Ugas_Definitions_ModifierDefinition"></a> Struct ModifierDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

A single attribute modifier within an effect (SPEC §9).

```csharp
[Serializable]
public struct ModifierDefinition
```


## Fields

### <a id="Jbltx_Ugas_Definitions_ModifierDefinition_Attribute"></a> Attribute

```csharp
[Tooltip("Target attribute name.")]
public string Attribute
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_ModifierDefinition_Channel"></a> Channel

```csharp
[Tooltip("Optional aggregation channel. Same-channel Multiply bonuses (factor - 1) sum; different channels multiply.")]
public string Channel
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_ModifierDefinition_Magnitude"></a> Magnitude

```csharp
public MagnitudeDefinition Magnitude
```

#### Field Value

 [MagnitudeDefinition](Jbltx.Ugas.Definitions.MagnitudeDefinition.md)

### <a id="Jbltx_Ugas_Definitions_ModifierDefinition_Operation"></a> Operation

```csharp
[Tooltip("Operation: Add (pre-mult flat), Multiply (factor: 1.25 = +25%, 1 = no change), AddPost (post-mult flat), Override.")]
public ModifierOp Operation
```

#### Field Value

 [ModifierOp](Jbltx.Ugas.Kernel.ModifierOp.md)
