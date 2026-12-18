# <a id="Jbltx_Ugas_Input_UgasInputSystem"></a> Class UgasInputSystem

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

The top of the §11 input stack: each [Update(float)](Jbltx.Ugas.Input.UgasInputSystem.md#Jbltx_Ugas_Input_UgasInputSystem_Update_System_Single_) it resolves every binding against the
input source (device → value through the §11.6 modifier pipeline, §11.5), aggregates the strongest
value per action, evaluates the action's trigger behavior (§11.2), and routes fired actions to the
[UgasInputRouter](Jbltx.Ugas.Input.UgasInputRouter.md) — which gates them by the active tag-driven action sets (§11.3) and
activates the bound ability. Closing the loop from a raw device event to an ability activation.

```csharp
public sealed class UgasInputSystem : IInputStateSource
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UgasInputSystem](Jbltx.Ugas.Input.UgasInputSystem.md)

#### Implements

[IInputStateSource](Jbltx.Ugas.Input.IInputStateSource.md)

## Constructors

### <a id="Jbltx_Ugas_Input_UgasInputSystem__ctor_Jbltx_Ugas_Input_UgasInputRouter_Jbltx_Ugas_Input_IInputSource_"></a> UgasInputSystem\(UgasInputRouter, IInputSource\)

```csharp
public UgasInputSystem(UgasInputRouter router, IInputSource source)
```

#### Parameters

`router` [UgasInputRouter](Jbltx.Ugas.Input.UgasInputRouter.md)

`source` [IInputSource](Jbltx.Ugas.Input.IInputSource.md)

## Fields

### <a id="Jbltx_Ugas_Input_UgasInputSystem_Buffering"></a> Buffering

Input buffering (§11.7); disabled by default. A fired action that can't activate is queued and retried.

```csharp
public InputBufferConfig Buffering
```

#### Field Value

 [InputBufferConfig](Jbltx.Ugas.Input.InputBufferConfig.md)

### <a id="Jbltx_Ugas_Input_UgasInputSystem_DoubleTapWindow"></a> DoubleTapWindow

Max seconds between taps for an OnDoubleTap (§11.2).

```csharp
public float DoubleTapWindow
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_UgasInputSystem_TapThreshold"></a> TapThreshold

Max seconds between press and release for an OnTap (§11.2).

```csharp
public float TapThreshold
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

## Methods

### <a id="Jbltx_Ugas_Input_UgasInputSystem_AddBinding_Jbltx_Ugas_Input_InputBinding_"></a> AddBinding\(InputBinding\)

```csharp
public void AddBinding(InputBinding binding)
```

#### Parameters

`binding` [InputBinding](Jbltx.Ugas.Input.InputBinding.md)

### <a id="Jbltx_Ugas_Input_UgasInputSystem_GetActionValue_System_String_"></a> GetActionValue\(string\)

The action's value on the last [Update(float)](Jbltx.Ugas.Input.UgasInputSystem.md#Jbltx_Ugas_Input_UgasInputSystem_Update_System_Single_) (§11.5): the vector of its strongest binding,
e.g. the 2D look vector of an Axis2D action; zero when no binding produced one.

```csharp
public Vector3 GetActionValue(string action)
```

#### Parameters

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 Vector3

### <a id="Jbltx_Ugas_Input_UgasInputSystem_IsActionHeld_System_String_"></a> IsActionHeld\(string\)

§10.3/§11.2: true while the action resolved to a non-zero value on the last [Update(float)](Jbltx.Ugas.Input.UgasInputSystem.md#Jbltx_Ugas_Input_UgasInputSystem_Update_System_Single_) (held).

```csharp
public bool IsActionHeld(string action)
```

#### Parameters

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_UgasInputSystem_SetTriggerBehavior_System_String_Jbltx_Ugas_Definitions_InputTriggerBehavior_"></a> SetTriggerBehavior\(string, InputTriggerBehavior\)

Sets an action's trigger behavior (§11.2); defaults to OnPressed when unset.

```csharp
public void SetTriggerBehavior(string action, InputTriggerBehavior behavior)
```

#### Parameters

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

`behavior` [InputTriggerBehavior](Jbltx.Ugas.Definitions.InputTriggerBehavior.md)

### <a id="Jbltx_Ugas_Input_UgasInputSystem_Update_System_Single_"></a> Update\(float\)

Resolves all bindings, evaluates each action's trigger, and routes fired actions to the router.
Call once per input frame with a monotonic <code class="paramref">time</code> (seconds).

```csharp
public void Update(float time)
```

#### Parameters

`time` [float](https://learn.microsoft.com/dotnet/api/system.single)
