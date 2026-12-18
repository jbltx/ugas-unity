# <a id="Jbltx_Ugas_Input_InputModifierDefinition"></a> Struct InputModifierDefinition

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

A single reusable input-processing step (SPEC §11.6), authored as data. Only the fields relevant
to [Type](Jbltx.Ugas.Input.InputModifierDefinition.md#Jbltx_Ugas_Input_InputModifierDefinition_Type) are read. Applied to an input value (Axis1D uses X; Axis2D uses X,Y; Axis3D
uses X,Y,Z; a digital value is 0/1 on X) by [InputModifiers](Jbltx.Ugas.Input.InputModifiers.md).

```csharp
[Serializable]
public struct InputModifierDefinition
```


## Fields

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_CalculatorClass"></a> CalculatorClass

```csharp
[Header("Custom")]
public string CalculatorClass
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_CurvePoints"></a> CurvePoints

```csharp
[Tooltip("Custom curve: (In, Out) points on |value|, in increasing In order.")]
public List<Vector2> CurvePoints
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<Vector2\>

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_CurveType"></a> CurveType

```csharp
[Header("ResponseCurve")]
public ResponseCurveType CurveType
```

#### Field Value

 [ResponseCurveType](Jbltx.Ugas.Input.ResponseCurveType.md)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_DeadZoneShape"></a> DeadZoneShape

```csharp
public DeadZoneShape DeadZoneShape
```

#### Field Value

 [DeadZoneShape](Jbltx.Ugas.Input.DeadZoneShape.md)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_Exponent"></a> Exponent

```csharp
public float Exponent
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_InnerThreshold"></a> InnerThreshold

```csharp
[Header("DeadZone")]
public float InnerThreshold
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_InvertX"></a> InvertX

```csharp
[Header("AxisInvert")]
public bool InvertX
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_InvertY"></a> InvertY

```csharp
public bool InvertY
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_InvertZ"></a> InvertZ

```csharp
public bool InvertZ
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_Max"></a> Max

```csharp
public float Max
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_MaxRadius"></a> MaxRadius

```csharp
[Header("RadialScaling")]
public float MaxRadius
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_Min"></a> Min

```csharp
[Header("Clamp")]
public float Min
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_Multiplier"></a> Multiplier

```csharp
[Header("Sensitivity")]
public float Multiplier
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_MultiplierX"></a> MultiplierX

```csharp
public float MultiplierX
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_MultiplierY"></a> MultiplierY

```csharp
public float MultiplierY
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_Name"></a> Name

```csharp
[Tooltip("The modifier's Name, by which mappings reference it (§11.6).")]
public string Name
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_OuterThreshold"></a> OuterThreshold

```csharp
public float OuterThreshold
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_PerAxisMultiplier"></a> PerAxisMultiplier

```csharp
[Tooltip("When set, X and Y are scaled by MultiplierX and MultiplierY instead of Multiplier.")]
public bool PerAxisMultiplier
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_PressThreshold"></a> PressThreshold

```csharp
[Header("TriggerThreshold")]
public float PressThreshold
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_ScaleX"></a> ScaleX

```csharp
[Header("AxisScale")]
public float ScaleX
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_ScaleY"></a> ScaleY

```csharp
public float ScaleY
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_ScaleZ"></a> ScaleZ

```csharp
public float ScaleZ
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_SwizzleOrder"></a> SwizzleOrder

```csharp
[Header("AxisSwizzle")]
[Tooltip("Axis order of the output, e.g. YXZ swaps X and Y.")]
public string SwizzleOrder
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_Type"></a> Type

```csharp
public InputModifierType Type
```

#### Field Value

 [InputModifierType](Jbltx.Ugas.Input.InputModifierType.md)

### <a id="Jbltx_Ugas_Input_InputModifierDefinition_UserConfigurable"></a> UserConfigurable

```csharp
[Tooltip("Whether the player's settings screen should expose this modifier's params (§11.6).")]
public bool UserConfigurable
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
