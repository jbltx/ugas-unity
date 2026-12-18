# <a id="Jbltx_Ugas_Input_UgasInputRemapper"></a> Class UgasInputRemapper

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

The reference [IInputMapper](Jbltx.Ugas.Input.IInputMapper.md) over a live list of [InputBinding](Jbltx.Ugas.Input.InputBinding.md) (§11.8).
Rebinding mutates the same bindings the [InputMappingResolver](Jbltx.Ugas.Input.InputMappingResolver.md) reads, so a remap takes
effect immediately; the defaults captured at construction back [ResetToDefaults()](Jbltx.Ugas.Input.UgasInputRemapper.md#Jbltx_Ugas_Input_UgasInputRemapper_ResetToDefaults).
Conflicts are refused (an engine MAY instead offer to swap — a UI choice).

```csharp
public sealed class UgasInputRemapper : IInputMapper
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UgasInputRemapper](Jbltx.Ugas.Input.UgasInputRemapper.md)

#### Implements

[IInputMapper](Jbltx.Ugas.Input.IInputMapper.md)

## Remarks

Persisting/loading remaps to storage (§11.8 Save/Load) is the engine binding's concern; this
mapper operates on the in-memory bindings.

## Constructors

### <a id="Jbltx_Ugas_Input_UgasInputRemapper__ctor_System_Collections_Generic_List_Jbltx_Ugas_Input_InputBinding__"></a> UgasInputRemapper\(List<InputBinding\>\)

```csharp
public UgasInputRemapper(List<InputBinding> bindings)
```

#### Parameters

`bindings` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[InputBinding](Jbltx.Ugas.Input.InputBinding.md)\>

## Methods

### <a id="Jbltx_Ugas_Input_UgasInputRemapper_GetBindingsForAction_System_String_"></a> GetBindingsForAction\(string\)

The bindings currently mapped to <code class="paramref">action</code>.

```csharp
public IReadOnlyList<InputBinding> GetBindingsForAction(string action)
```

#### Parameters

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[InputBinding](Jbltx.Ugas.Input.InputBinding.md)\>

### <a id="Jbltx_Ugas_Input_UgasInputRemapper_RemapBinding_System_String_Jbltx_Ugas_Input_DeviceInput_Jbltx_Ugas_Input_DeviceInput_"></a> RemapBinding\(string, DeviceInput, DeviceInput\)

Rebinds <code class="paramref">action</code>'s binding from <code class="paramref">oldInput</code> to
<code class="paramref">newInput</code>. Returns false if no rebindable binding matches or the new input
conflicts with an existing binding.

```csharp
public bool RemapBinding(string action, DeviceInput oldInput, DeviceInput newInput)
```

#### Parameters

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

`oldInput` [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

`newInput` [DeviceInput](Jbltx.Ugas.Input.DeviceInput.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_UgasInputRemapper_ResetToDefaults"></a> ResetToDefaults\(\)

Restores every binding's device inputs to the defaults captured at construction.

```csharp
public void ResetToDefaults()
```
