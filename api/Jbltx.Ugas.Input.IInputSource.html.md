# <a id="Jbltx_Ugas_Input_IInputSource"></a> Interface IInputSource

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

Supplies the current value of a canonical [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md) (engine binding at runtime).

```csharp
public interface IInputSource
```

## Methods

### <a id="Jbltx_Ugas_Input_IInputSource_GetValue_Jbltx_Ugas_Input_DeviceInput_"></a> GetValue\(DeviceInput\)

```csharp
float GetValue(DeviceInput input)
```

#### Parameters

`input` [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_IInputSource_GetVector_Jbltx_Ugas_Input_DeviceInput_"></a> GetVector\(DeviceInput\)

The value of an input that reports a vector (§11.4 Axis, e.g. <code>Gamepad.LeftStick</code> or
<code>Mouse.Axis</code>). By default it is read from the input's catalogued <code>.X</code> and <code>.Y</code>
components; a source with native vector reads may override it.

```csharp
Vector3 GetVector(DeviceInput input)
```

#### Parameters

`input` [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

#### Returns

 Vector3
