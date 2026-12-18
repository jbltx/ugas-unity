# <a id="Jbltx_Ugas_Input_DictionaryInputSource"></a> Class DictionaryInputSource

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

A dictionary-backed [IInputSource](Jbltx.Ugas.Input.IInputSource.md) — the engine binding pushes values in; tests set them directly.

```csharp
public sealed class DictionaryInputSource : IInputSource
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DictionaryInputSource](Jbltx.Ugas.Input.DictionaryInputSource.md)

#### Implements

[IInputSource](Jbltx.Ugas.Input.IInputSource.md)

## Methods

### <a id="Jbltx_Ugas_Input_DictionaryInputSource_Clear"></a> Clear\(\)

```csharp
public void Clear()
```

### <a id="Jbltx_Ugas_Input_DictionaryInputSource_GetValue_Jbltx_Ugas_Input_DeviceInput_"></a> GetValue\(DeviceInput\)

```csharp
public float GetValue(DeviceInput input)
```

#### Parameters

`input` [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_DictionaryInputSource_Set_System_String_System_String_System_Single_"></a> Set\(string, string, float\)

```csharp
public void Set(string device, string input, float value)
```

#### Parameters

`device` [string](https://learn.microsoft.com/dotnet/api/system.string)

`input` [string](https://learn.microsoft.com/dotnet/api/system.string)

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_DictionaryInputSource_Set_Jbltx_Ugas_Input_DeviceInput_System_Single_"></a> Set\(DeviceInput, float\)

```csharp
public void Set(DeviceInput input, float value)
```

#### Parameters

`input` [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_DictionaryInputSource_SetVector_System_String_System_String_UnityEngine_Vector2_"></a> SetVector\(string, string, Vector2\)

Sets a 2D input (e.g. <code>Gamepad.LeftStick</code>) through its <code>.X</code> and <code>.Y</code> components.

```csharp
public void SetVector(string device, string input, Vector2 value)
```

#### Parameters

`device` [string](https://learn.microsoft.com/dotnet/api/system.string)

`input` [string](https://learn.microsoft.com/dotnet/api/system.string)

`value` Vector2
