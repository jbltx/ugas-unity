# <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition"></a> Struct MagnitudeDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

How a single numeric magnitude (a duration or a modifier amount) is resolved (SPEC §9).

```csharp
[Serializable]
public struct MagnitudeDefinition
```


## Fields

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_BackingAttribute"></a> BackingAttribute

```csharp
[Header("AttributeBased")]
public string BackingAttribute
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_CalculatorClass"></a> CalculatorClass

```csharp
[Header("CustomCalculation / SetByCaller")]
public string CalculatorClass
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_Coefficient"></a> Coefficient

```csharp
public float Coefficient
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_Curve"></a> Curve

```csharp
[Header("ScalableFloat curve (optional, §9.4.2)")]
[Tooltip("Named curve-table reference; a ScalableFloat's Value is scaled by curve(CurveInput). The curve is registered via UgasController.RegisterCurves (or RegisterCurve); an unresolved curve fails the application. Empty = flat Value.")]
public string Curve
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_CurveInput"></a> CurveInput

```csharp
[Tooltip("The curve's x-axis input: an attribute name (e.g. Level) read from the target, or empty to use the applied ability/effect level.")]
public string CurveInput
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_DataTag"></a> DataTag

```csharp
public string DataTag
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_PostMultiplyAdditive"></a> PostMultiplyAdditive

```csharp
public float PostMultiplyAdditive
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_PreMultiplyAdditive"></a> PreMultiplyAdditive

```csharp
public float PreMultiplyAdditive
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_Snapshot"></a> Snapshot

```csharp
[Tooltip("AttributeBased on a durational modifier: false (default) keeps the magnitude live, re-evaluated when the backing attribute's Current Value changes; true captures it once at application (§9.4.2).")]
public bool Snapshot
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_Source"></a> Source

```csharp
public MagnitudeSource Source
```

#### Field Value

 [MagnitudeSource](Jbltx.Ugas.Definitions.MagnitudeSource.md)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_Type"></a> Type

```csharp
public MagnitudeType Type
```

#### Field Value

 [MagnitudeType](Jbltx.Ugas.Definitions.MagnitudeType.md)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_Value"></a> Value

```csharp
[Tooltip("Static value for ScalableFloat / fallback for other types.")]
public float Value
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

## Methods

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_Scalable_System_Single_"></a> Scalable\(float\)

```csharp
public static MagnitudeDefinition Scalable(float v)
```

#### Parameters

`v` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [MagnitudeDefinition](Jbltx.Ugas.Definitions.MagnitudeDefinition.md)

### <a id="Jbltx_Ugas_Definitions_MagnitudeDefinition_ScalableCurved_System_Single_System_String_System_String_"></a> ScalableCurved\(float, string, string\)

A ScalableFloat scaled by a named curve table at <code class="paramref">curveInput</code> (SPEC §9.4.2).

```csharp
public static MagnitudeDefinition ScalableCurved(float v, string curve, string curveInput)
```

#### Parameters

`v` [float](https://learn.microsoft.com/dotnet/api/system.single)

`curve` [string](https://learn.microsoft.com/dotnet/api/system.string)

`curveInput` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [MagnitudeDefinition](Jbltx.Ugas.Definitions.MagnitudeDefinition.md)
