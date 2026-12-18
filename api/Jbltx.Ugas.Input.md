# <a id="Jbltx_Ugas_Input"></a> Namespace Jbltx.Ugas.Input

### Classes

 [DictionaryInputSource](Jbltx.Ugas.Input.DictionaryInputSource.md)

A dictionary-backed [IInputSource](Jbltx.Ugas.Input.IInputSource.md) — the engine binding pushes values in; tests set them directly.

 [InputBinding](Jbltx.Ugas.Input.InputBinding.md)

Binds device inputs to an action (SPEC §11.5). Simple/Chord use [Inputs](Jbltx.Ugas.Input.InputBinding.md#Jbltx_Ugas_Input_InputBinding_Inputs); Composite
uses the directional slots. The resolved value is passed through [Modifiers](Jbltx.Ugas.Input.InputBinding.md#Jbltx_Ugas_Input_InputBinding_Modifiers) (§11.6).

 [InputMappingDefinition](Jbltx.Ugas.Input.InputMappingDefinition.md)

Authored device→action bindings for one action set + platform (SPEC §11.5). The runtime resolves
them each frame against an [IInputSource](Jbltx.Ugas.Input.IInputSource.md) via [InputMappingResolver](Jbltx.Ugas.Input.InputMappingResolver.md).

 [InputMappingResolver](Jbltx.Ugas.Input.InputMappingResolver.md)

Resolves a binding to its action value (SPEC §11.5): composes the device inputs by
[BindingKind](Jbltx.Ugas.Input.BindingKind.md), then runs the §11.6 modifier pipeline. The engine binding calls this
each frame and feeds the resulting value/event to the [UgasInputRouter](Jbltx.Ugas.Input.UgasInputRouter.md).

 [InputModifiers](Jbltx.Ugas.Input.InputModifiers.md)

The §11.6 modifier pipeline: pure, deterministic transforms applied to raw input values as they
flow toward an action. [Process(IReadOnlyList<InputModifierDefinition>, Vector3)](Jbltx.Ugas.Input.InputModifiers.md#Jbltx_Ugas_Input_InputModifiers_Process_System_Collections_Generic_IReadOnlyList_Jbltx_Ugas_Input_InputModifierDefinition__UnityEngine_Vector3_) runs a list of modifiers in order — the output of
each feeds the next — matching the spec's ordered pipeline (e.g. DeadZone → RadialScaling for a
stick, or Sensitivity for mouse look).

 [TriggerBehaviorState](Jbltx.Ugas.Input.TriggerBehaviorState.md)

Per-action trigger state (SPEC §11.2): turns a stream of input values + timestamps into discrete
"fire" events according to a [InputTriggerBehavior](Jbltx.Ugas.Definitions.InputTriggerBehavior.md) — press/release edges, hold, tap,
and double-tap. One instance per action; call [Evaluate(float, float, InputTriggerBehavior, float, float)](Jbltx.Ugas.Input.TriggerBehaviorState.md#Jbltx_Ugas_Input_TriggerBehaviorState_Evaluate_System_Single_System_Single_Jbltx_Ugas_Definitions_InputTriggerBehavior_System_Single_System_Single_) each update.

 [UgasInputRemapper](Jbltx.Ugas.Input.UgasInputRemapper.md)

The reference [IInputMapper](Jbltx.Ugas.Input.IInputMapper.md) over a live list of [InputBinding](Jbltx.Ugas.Input.InputBinding.md) (§11.8).
Rebinding mutates the same bindings the [InputMappingResolver](Jbltx.Ugas.Input.InputMappingResolver.md) reads, so a remap takes
effect immediately; the defaults captured at construction back [ResetToDefaults()](Jbltx.Ugas.Input.UgasInputRemapper.md#Jbltx_Ugas_Input_UgasInputRemapper_ResetToDefaults).
Conflicts are refused (an engine MAY instead offer to swap — a UI choice).

 [UgasInputRouter](Jbltx.Ugas.Input.UgasInputRouter.md)

Routes semantic input actions to ability activation through tag-driven action sets (SPEC §11).
Register the action sets, bind each action's InputID to an ability, then feed input events with
[SendInput(string)](Jbltx.Ugas.Input.UgasInputRouter.md#Jbltx_Ugas_Input_UgasInputRouter_SendInput_System_String_): an action fires only while a set that contains it is active per the
owner's tags (§11.3), and the highest-priority active set wins for a shared action. This is the
Command-pattern seam that lets input schemes switch by context (OnFoot vs InVehicle) without
touching gameplay.

 [UgasInputSystem](Jbltx.Ugas.Input.UgasInputSystem.md)

The top of the §11 input stack: each [Update(float)](Jbltx.Ugas.Input.UgasInputSystem.md#Jbltx_Ugas_Input_UgasInputSystem_Update_System_Single_) it resolves every binding against the
input source (device → value through the §11.6 modifier pipeline, §11.5), aggregates the strongest
value per action, evaluates the action's trigger behavior (§11.2), and routes fired actions to the
[UgasInputRouter](Jbltx.Ugas.Input.UgasInputRouter.md) — which gates them by the active tag-driven action sets (§11.3) and
activates the bound ability. Closing the loop from a raw device event to an ability activation.

 [UgasLocalPlayers](Jbltx.Ugas.Input.UgasLocalPlayers.md)

The local players of one machine and the GC each controls (SPEC §11.9). A player is numbered from 0
(its <code>PlayerIndex</code>); it controls at most one GC, and a GC is controlled by at most one player.
A GC that no player controls receives no input. Which GC a player controls is not GC state: it is not
saved (§14) and says nothing about affiliation (§17.2).

### Structs

 [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

A canonical, engine-agnostic identifier for a physical input (SPEC §11.4): a device (e.g.
<code>Keyboard</code>, <code>Gamepad</code>) plus a dot-notation input (e.g. <code>Key.Space</code>,
<code>Gamepad.LeftStick.X</code>). The engine binding bridges its real events to these identifiers.

 [InputBufferConfig](Jbltx.Ugas.Input.InputBufferConfig.md)

Input buffering configuration (SPEC §11.7).

 [InputModifierDefinition](Jbltx.Ugas.Input.InputModifierDefinition.md)

A single reusable input-processing step (SPEC §11.6), authored as data. Only the fields relevant
to [Type](Jbltx.Ugas.Input.InputModifierDefinition.md#Jbltx_Ugas_Input_InputModifierDefinition_Type) are read. Applied to an input value (Axis1D uses X; Axis2D uses X,Y; Axis3D
uses X,Y,Z; a digital value is 0/1 on X) by [InputModifiers](Jbltx.Ugas.Input.InputModifiers.md).

### Interfaces

 [IInputMapper](Jbltx.Ugas.Input.IInputMapper.md)

Runtime rebinding of input bindings (SPEC §11.8): query an action's bindings, remap a device
input, and reset to defaults. Implementations MUST respect [Rebindable](Jbltx.Ugas.Input.InputBinding.md#Jbltx_Ugas_Input_InputBinding_Rebindable)
and detect conflicts (two bindings sharing a device input).

 [IInputSource](Jbltx.Ugas.Input.IInputSource.md)

Supplies the current value of a canonical [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md) (engine binding at runtime).

 [IInputStateSource](Jbltx.Ugas.Input.IInputStateSource.md)

Read-only access to current input-action state for latent input tasks (SPEC §10.3 / §11.2): e.g.
<code>WaitInputRelease</code> polls this to complete when its action is no longer held. Implemented by
[UgasInputSystem](Jbltx.Ugas.Input.UgasInputSystem.md); a controller exposes one via <code>UgasController.InputState</code>.

### Enums

 [BindingKind](Jbltx.Ugas.Input.BindingKind.md)

How a binding combines its device inputs (SPEC §11.5).

 [DeadZoneShape](Jbltx.Ugas.Input.DeadZoneShape.md)

DeadZone shape: per-axis, or on the vector's magnitude (SPEC §11.6).

 [InputModifierType](Jbltx.Ugas.Input.InputModifierType.md)

The processing step a modifier performs on an input value (SPEC §11.6).

 [ResponseCurveType](Jbltx.Ugas.Input.ResponseCurveType.md)

Response-curve shape (SPEC §11.6).
