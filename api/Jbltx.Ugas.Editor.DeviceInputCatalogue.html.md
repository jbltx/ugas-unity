# <a id="Jbltx_Ugas_Editor_DeviceInputCatalogue"></a> Class DeviceInputCatalogue

Namespace: [Jbltx.Ugas.Editor](Jbltx.Ugas.Editor.md)  

The closed catalogue of device input names (SPEC §11.4) for the <code>Keyboard</code>, <code>Mouse</code>,
<code>Gamepad</code> and <code>Gyro</code> devices. <code>Touch</code> and <code>Custom</code> inputs are not catalogued.

```csharp
public static class DeviceInputCatalogue
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DeviceInputCatalogue](Jbltx.Ugas.Editor.DeviceInputCatalogue.md)

## Remarks

Copied from the <code>KeyboardInput</code>, <code>MouseInput</code>, <code>GamepadInput</code> and <code>GyroInput</code> enums of
<code>schemas/input_mapping.json</code> at spec tag <code>1.0.0-draft.17</code>. Update it with the spec version.

## Fields

### <a id="Jbltx_Ugas_Editor_DeviceInputCatalogue_Devices"></a> Devices

The §11.5 <code>DeviceInput.Device</code> enum of the input_mapping schema (case-sensitive).

```csharp
public static readonly string[] Devices
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

### <a id="Jbltx_Ugas_Editor_DeviceInputCatalogue_Source"></a> Source

Where the catalogue is defined, for error messages.

```csharp
public const string Source = "SPEC §11.4 Device Inputs (1.0.0-draft.17)"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Editor_DeviceInputCatalogue_Classify_System_String_System_String_"></a> Classify\(string, string\)

The §11.4 class of a catalogued input: [Button](Jbltx.Ugas.Editor.InputClass.md#Jbltx_Ugas_Editor_InputClass_Button) (digital) or
[Axis](Jbltx.Ugas.Editor.InputClass.md#Jbltx_Ugas_Editor_InputClass_Axis) (scalar analog), [Axis2D](Jbltx.Ugas.Editor.InputClass.md#Jbltx_Ugas_Editor_InputClass_Axis2D) (a whole 2D axis), or
<code>null</code> when the device has no catalogue or the name is not in it.

```csharp
public static InputClass? Classify(string device, string input)
```

#### Parameters

`device` [string](https://learn.microsoft.com/dotnet/api/system.string)

`input` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [InputClass](Jbltx.Ugas.Editor.InputClass.md)?

### <a id="Jbltx_Ugas_Editor_DeviceInputCatalogue_IsAllowed_System_String_System_String_"></a> IsAllowed\(string, string\)

Whether <code class="paramref">input</code> may be bound on <code class="paramref">device</code>: false for a device outside
[Devices](Jbltx.Ugas.Editor.DeviceInputCatalogue.md#Jbltx_Ugas_Editor_DeviceInputCatalogue_Devices), true for Touch and Custom (no catalogue), otherwise true only for a catalogued name.

```csharp
public static bool IsAllowed(string device, string input)
```

#### Parameters

`device` [string](https://learn.microsoft.com/dotnet/api/system.string)

`input` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_DeviceInputCatalogue_IsCatalogued_System_String_"></a> IsCatalogued\(string\)

Whether <code class="paramref">device</code> has a closed catalogue of input names.

```csharp
public static bool IsCatalogued(string device)
```

#### Parameters

`device` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_DeviceInputCatalogue_IsKnownDevice_System_String_"></a> IsKnownDevice\(string\)

Whether <code class="paramref">device</code> is a value of the schema's Device enum (exact, case-sensitive).

```csharp
public static bool IsKnownDevice(string device)
```

#### Parameters

`device` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_DeviceInputCatalogue_NamesOf_System_String_"></a> NamesOf\(string\)

The catalogued names of <code class="paramref">device</code>, or an empty set.

```csharp
public static IReadOnlyCollection<string> NamesOf(string device)
```

#### Parameters

`device` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>
