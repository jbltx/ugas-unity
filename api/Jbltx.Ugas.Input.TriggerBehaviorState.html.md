# <a id="Jbltx_Ugas_Input_TriggerBehaviorState"></a> Class TriggerBehaviorState

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

Per-action trigger state (SPEC §11.2): turns a stream of input values + timestamps into discrete
"fire" events according to a [InputTriggerBehavior](Jbltx.Ugas.Definitions.InputTriggerBehavior.md) — press/release edges, hold, tap,
and double-tap. One instance per action; call [Evaluate(float, float, InputTriggerBehavior, float, float)](Jbltx.Ugas.Input.TriggerBehaviorState.md#Jbltx_Ugas_Input_TriggerBehaviorState_Evaluate_System_Single_System_Single_Jbltx_Ugas_Definitions_InputTriggerBehavior_System_Single_System_Single_) each update.

```csharp
public sealed class TriggerBehaviorState
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TriggerBehaviorState](Jbltx.Ugas.Input.TriggerBehaviorState.md)

## Methods

### <a id="Jbltx_Ugas_Input_TriggerBehaviorState_Evaluate_System_Single_System_Single_Jbltx_Ugas_Definitions_InputTriggerBehavior_System_Single_System_Single_"></a> Evaluate\(float, float, InputTriggerBehavior, float, float\)

Advances the state with the action's current <code class="paramref">value</code> at <code class="paramref">time</code>
and returns whether the action fires this update for <code class="paramref">behavior</code>.

```csharp
public bool Evaluate(float value, float time, InputTriggerBehavior behavior, float tapThreshold, float doubleTapWindow)
```

#### Parameters

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

`time` [float](https://learn.microsoft.com/dotnet/api/system.single)

`behavior` [InputTriggerBehavior](Jbltx.Ugas.Definitions.InputTriggerBehavior.md)

`tapThreshold` [float](https://learn.microsoft.com/dotnet/api/system.single)

`doubleTapWindow` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
