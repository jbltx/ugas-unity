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
