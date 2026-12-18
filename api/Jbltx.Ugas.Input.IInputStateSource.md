# <a id="Jbltx_Ugas_Input_IInputStateSource"></a> Interface IInputStateSource

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

Read-only access to current input-action state for latent input tasks (SPEC §10.3 / §11.2): e.g.
<code>WaitInputRelease</code> polls this to complete when its action is no longer held. Implemented by
[UgasInputSystem](Jbltx.Ugas.Input.UgasInputSystem.md); a controller exposes one via <code>UgasController.InputState</code>.

```csharp
public interface IInputStateSource
```

## Methods

### <a id="Jbltx_Ugas_Input_IInputStateSource_IsActionHeld_System_String_"></a> IsActionHeld\(string\)

True while <code class="paramref">action</code> resolves to a non-zero value this frame (held).

```csharp
bool IsActionHeld(string action)
```

#### Parameters

`action` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
