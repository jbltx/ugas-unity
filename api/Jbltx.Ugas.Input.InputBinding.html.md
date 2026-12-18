# <a id="Jbltx_Ugas_Input_InputBinding"></a> Class InputBinding

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

Binds device inputs to an action (SPEC §11.5). Simple/Chord use [Inputs](Jbltx.Ugas.Input.InputBinding.md#Jbltx_Ugas_Input_InputBinding_Inputs); Composite
uses the directional slots. The resolved value is passed through [Modifiers](Jbltx.Ugas.Input.InputBinding.md#Jbltx_Ugas_Input_InputBinding_Modifiers) (§11.6).

```csharp
[Serializable]
public sealed class InputBinding
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[InputBinding](Jbltx.Ugas.Input.InputBinding.md)

## Fields

### <a id="Jbltx_Ugas_Input_InputBinding_Action"></a> Action

```csharp
public string Action
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Input_InputBinding_Backward"></a> Backward

```csharp
public DeviceInput Backward
```

#### Field Value

 [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

### <a id="Jbltx_Ugas_Input_InputBinding_Down"></a> Down

```csharp
public DeviceInput Down
```

#### Field Value

 [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

### <a id="Jbltx_Ugas_Input_InputBinding_Forward"></a> Forward

```csharp
public DeviceInput Forward
```

#### Field Value

 [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

### <a id="Jbltx_Ugas_Input_InputBinding_Inputs"></a> Inputs

```csharp
[Tooltip("Simple: the single input. Chord: all must be active.")]
public List<DeviceInput> Inputs
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)\>

### <a id="Jbltx_Ugas_Input_InputBinding_Kind"></a> Kind

```csharp
public BindingKind Kind
```

#### Field Value

 [BindingKind](Jbltx.Ugas.Input.BindingKind.md)

### <a id="Jbltx_Ugas_Input_InputBinding_Left"></a> Left

```csharp
public DeviceInput Left
```

#### Field Value

 [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

### <a id="Jbltx_Ugas_Input_InputBinding_Modifiers"></a> Modifiers

```csharp
public List<InputModifierDefinition> Modifiers
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[InputModifierDefinition](Jbltx.Ugas.Input.InputModifierDefinition.md)\>

### <a id="Jbltx_Ugas_Input_InputBinding_Priority"></a> Priority

```csharp
[Tooltip("Higher priority wins when a chord and a simple binding share an input (§11.5).")]
public int Priority
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Input_InputBinding_Rebindable"></a> Rebindable

```csharp
[Tooltip("Whether this binding may be remapped at runtime (§11.5).")]
public bool Rebindable
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_InputBinding_Right"></a> Right

```csharp
public DeviceInput Right
```

#### Field Value

 [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

### <a id="Jbltx_Ugas_Input_InputBinding_Up"></a> Up

```csharp
[Header("Composite slots (Composite kind)")]
public DeviceInput Up
```

#### Field Value

 [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)
