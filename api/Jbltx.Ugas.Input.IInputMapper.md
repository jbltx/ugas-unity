# <a id="Jbltx_Ugas_Input_IInputMapper"></a> Interface IInputMapper

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

Runtime rebinding of input bindings (SPEC §11.8): query an action's bindings, remap a device
input, and reset to defaults. Implementations MUST respect [Rebindable](Jbltx.Ugas.Input.InputBinding.md#Jbltx_Ugas_Input_InputBinding_Rebindable)
and detect conflicts (two bindings sharing a device input).

```csharp
public interface IInputMapper
```

## Methods

### <a id="Jbltx_Ugas_Input_IInputMapper_GetBindingsForAction_System_String_"></a> GetBindingsForAction\(string\)

The bindings currently mapped to <code class="paramref">action</code>.

```csharp
IReadOnlyList<InputBinding> GetBindingsForAction(string action)
```

#### Parameters

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[InputBinding](Jbltx.Ugas.Input.InputBinding.md)\>

### <a id="Jbltx_Ugas_Input_IInputMapper_RemapBinding_System_String_Jbltx_Ugas_Input_DeviceInput_Jbltx_Ugas_Input_DeviceInput_"></a> RemapBinding\(string, DeviceInput, DeviceInput\)

Rebinds <code class="paramref">action</code>'s binding from <code class="paramref">oldInput</code> to
<code class="paramref">newInput</code>. Returns false if no rebindable binding matches or the new input
conflicts with an existing binding.

```csharp
bool RemapBinding(string action, DeviceInput oldInput, DeviceInput newInput)
```

#### Parameters

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

`oldInput` [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

`newInput` [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_IInputMapper_ResetToDefaults"></a> ResetToDefaults\(\)

Restores every binding's device inputs to the defaults captured at construction.

```csharp
void ResetToDefaults()
```
