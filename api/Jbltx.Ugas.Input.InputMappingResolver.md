# <a id="Jbltx_Ugas_Input_InputMappingResolver"></a> Class InputMappingResolver

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

Resolves a binding to its action value (SPEC §11.5): composes the device inputs by
[BindingKind](Jbltx.Ugas.Input.BindingKind.md), then runs the §11.6 modifier pipeline. The engine binding calls this
each frame and feeds the resulting value/event to the [UgasInputRouter](Jbltx.Ugas.Input.UgasInputRouter.md).

```csharp
public static class InputMappingResolver
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[InputMappingResolver](Jbltx.Ugas.Input.InputMappingResolver.md)

## Methods

### <a id="Jbltx_Ugas_Input_InputMappingResolver_Resolve_Jbltx_Ugas_Input_InputBinding_Jbltx_Ugas_Input_IInputSource_"></a> Resolve\(InputBinding, IInputSource\)

```csharp
public static Vector3 Resolve(InputBinding binding, IInputSource source)
```

#### Parameters

`binding` [InputBinding](Jbltx.Ugas.Input.InputBinding.md)

`source` [IInputSource](Jbltx.Ugas.Input.IInputSource.md)

#### Returns

 Vector3
