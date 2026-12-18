# <a id="Jbltx_Ugas_Input_InputModifiers"></a> Class InputModifiers

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

The §11.6 modifier pipeline: pure, deterministic transforms applied to raw input values as they
flow toward an action. [Process(IReadOnlyList<InputModifierDefinition>, Vector3)](Jbltx.Ugas.Input.InputModifiers.md#Jbltx_Ugas_Input_InputModifiers_Process_System_Collections_Generic_IReadOnlyList_Jbltx_Ugas_Input_InputModifierDefinition__UnityEngine_Vector3_) runs a list of modifiers in order — the output of
each feeds the next — matching the spec's ordered pipeline (e.g. DeadZone → RadialScaling for a
stick, or Sensitivity for mouse look).

```csharp
public static class InputModifiers
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[InputModifiers](Jbltx.Ugas.Input.InputModifiers.md)

## Methods

### <a id="Jbltx_Ugas_Input_InputModifiers_Apply_Jbltx_Ugas_Input_InputModifierDefinition__UnityEngine_Vector3_"></a> Apply\(in InputModifierDefinition, Vector3\)

Applies one modifier to a value.

```csharp
public static Vector3 Apply(in InputModifierDefinition m, Vector3 value)
```

#### Parameters

`m` [InputModifierDefinition](Jbltx.Ugas.Input.InputModifierDefinition.md)

`value` Vector3

#### Returns

 Vector3

### <a id="Jbltx_Ugas_Input_InputModifiers_Process_System_Collections_Generic_IReadOnlyList_Jbltx_Ugas_Input_InputModifierDefinition__UnityEngine_Vector3_"></a> Process\(IReadOnlyList<InputModifierDefinition\>, Vector3\)

Applies each modifier in order to <code class="paramref">value</code> and returns the result.

```csharp
public static Vector3 Process(IReadOnlyList<InputModifierDefinition> pipeline, Vector3 value)
```

#### Parameters

`pipeline` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[InputModifierDefinition](Jbltx.Ugas.Input.InputModifierDefinition.md)\>

`value` Vector3

#### Returns

 Vector3

### <a id="Jbltx_Ugas_Input_InputModifiers_Process_System_Collections_Generic_IReadOnlyList_Jbltx_Ugas_Input_InputModifierDefinition__UnityEngine_Vector3_System_Boolean_"></a> Process\(IReadOnlyList<InputModifierDefinition\>, Vector3, bool\)

Applies each modifier in order. With <code class="paramref">oneComponent</code> (a Digital or Axis1D binding), the
value lives on X and Y/Z stay zero after every step (spec main §11.6 One-Component Values: e.g. an
AxisSwizzle not starting with X gives 0).

```csharp
public static Vector3 Process(IReadOnlyList<InputModifierDefinition> pipeline, Vector3 value, bool oneComponent)
```

#### Parameters

`pipeline` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[InputModifierDefinition](Jbltx.Ugas.Input.InputModifierDefinition.md)\>

`value` Vector3

`oneComponent` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Returns

 Vector3

### <a id="Jbltx_Ugas_Input_InputModifiers_RegisterCustom_System_String_System_Func_UnityEngine_Vector3_UnityEngine_Vector3__"></a> RegisterCustom\(string, Func<Vector3, Vector3\>\)

Registers the engine code that runs a [Custom](Jbltx.Ugas.Input.InputModifierType.md#Jbltx_Ugas_Input_InputModifierType_Custom) modifier whose
<code>CalculatorClass</code> is <code class="paramref">calculatorClass</code> (§11.6). Null unregisters it.
A Custom modifier with no registered calculator passes its value through unchanged.

```csharp
public static void RegisterCustom(string calculatorClass, Func<Vector3, Vector3> calculator)
```

#### Parameters

`calculatorClass` [string](https://learn.microsoft.com/dotnet/api/system.string)

`calculator` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<Vector3, Vector3\>
