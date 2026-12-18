# <a id="Jbltx_Ugas_Input_BindingKind"></a> Enum BindingKind

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

How a binding combines its device inputs (SPEC §11.5).

```csharp
public enum BindingKind
```

## Fields

<a id="Jbltx_Ugas_Input_BindingKind_Simple"></a> `Simple = 0` 

One device input drives the action.

<a id="Jbltx_Ugas_Input_BindingKind_Chord"></a> `Chord = 1` 

All inputs must be active simultaneously (modifier chords, e.g. Shift+1).

<a id="Jbltx_Ugas_Input_BindingKind_Composite"></a> `Composite = 2` 

Directional slots compose into an axis vector (e.g. WASD → 2D movement).

<a id="Jbltx_Ugas_Input_BindingKind_Axis"></a> `Axis = 3` 

Axis binding (§11.5): [Inputs](Jbltx.Ugas.Input.InputBinding.md#Jbltx_Ugas_Input_InputBinding_Inputs) supply the X, Y, Z components in order,
each read independently; a single entry is an input that reports a vector (e.g. <code>Gamepad.RightStick</code>).
