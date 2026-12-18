# <a id="Jbltx_Ugas_Input_DeviceInput"></a> Struct DeviceInput

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

A canonical, engine-agnostic identifier for a physical input (SPEC §11.4): a device (e.g.
<code>Keyboard</code>, <code>Gamepad</code>) plus a dot-notation input (e.g. <code>Key.Space</code>,
<code>Gamepad.LeftStick.X</code>). The engine binding bridges its real events to these identifiers.

```csharp
[Serializable]
public struct DeviceInput
```


## Constructors

### <a id="Jbltx_Ugas_Input_DeviceInput__ctor_System_String_System_String_"></a> DeviceInput\(string, string\)

```csharp
public DeviceInput(string device, string input)
```

#### Parameters

`device` [string](https://learn.microsoft.com/dotnet/api/system.string)

`input` [string](https://learn.microsoft.com/dotnet/api/system.string)

## Fields

### <a id="Jbltx_Ugas_Input_DeviceInput_Device"></a> Device

```csharp
public string Device
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Input_DeviceInput_Input"></a> Input

```csharp
public string Input
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)
