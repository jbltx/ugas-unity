# <a id="Jbltx_Ugas_Input_InputModifierType"></a> Enum InputModifierType

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

The processing step a modifier performs on an input value (SPEC §11.6).

```csharp
public enum InputModifierType
```

## Fields

<a id="Jbltx_Ugas_Input_InputModifierType_DeadZone"></a> `DeadZone = 0` 

<a id="Jbltx_Ugas_Input_InputModifierType_Sensitivity"></a> `Sensitivity = 1` 

<a id="Jbltx_Ugas_Input_InputModifierType_AxisInvert"></a> `AxisInvert = 2` 

<a id="Jbltx_Ugas_Input_InputModifierType_ResponseCurve"></a> `ResponseCurve = 3` 

<a id="Jbltx_Ugas_Input_InputModifierType_Clamp"></a> `Clamp = 4` 

<a id="Jbltx_Ugas_Input_InputModifierType_Normalize"></a> `Normalize = 5` 

<a id="Jbltx_Ugas_Input_InputModifierType_TriggerThreshold"></a> `TriggerThreshold = 6` 

<a id="Jbltx_Ugas_Input_InputModifierType_AxisScale"></a> `AxisScale = 7` 

<a id="Jbltx_Ugas_Input_InputModifierType_AxisSwizzle"></a> `AxisSwizzle = 8` 

<a id="Jbltx_Ugas_Input_InputModifierType_RadialScaling"></a> `RadialScaling = 9` 

<a id="Jbltx_Ugas_Input_InputModifierType_Custom"></a> `Custom = 10` 

Engine-specific step, run by the calculator registered for [CalculatorClass](Jbltx.Ugas.Input.InputModifierDefinition.md#Jbltx_Ugas_Input_InputModifierDefinition_CalculatorClass).
