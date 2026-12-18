# <a id="Jbltx_Ugas_Input_UgasInputRouter"></a> Class UgasInputRouter

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

Routes semantic input actions to ability activation through tag-driven action sets (SPEC §11).
Register the action sets, bind each action's InputID to an ability, then feed input events with
[SendInput(string)](Jbltx.Ugas.Input.UgasInputRouter.md#Jbltx_Ugas_Input_UgasInputRouter_SendInput_System_String_): an action fires only while a set that contains it is active per the
owner's tags (§11.3), and the highest-priority active set wins for a shared action. This is the
Command-pattern seam that lets input schemes switch by context (OnFoot vs InVehicle) without
touching gameplay.

```csharp
public sealed class UgasInputRouter
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UgasInputRouter](Jbltx.Ugas.Input.UgasInputRouter.md)

## Remarks

This is the semantic layer — actions → ability activation, gated by tag-driven contexts. The
hardware layer (device mappings, the modifier pipeline, buffering, remapping — §11.4–§11.8) is
the engine binding's job and a follow-up; feed this router the already-resolved action names.

## Constructors

### <a id="Jbltx_Ugas_Input_UgasInputRouter__ctor_Jbltx_Ugas_Runtime_UgasController_"></a> UgasInputRouter\(UgasController\)

```csharp
public UgasInputRouter(UgasController owner)
```

#### Parameters

`owner` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

## Properties

### <a id="Jbltx_Ugas_Input_UgasInputRouter_ActiveActionSets"></a> ActiveActionSets

The names of the action sets currently active on the owner (§11.3 ActiveActionSets).

```csharp
public IEnumerable<string> ActiveActionSets { get; }
```

#### Property Value

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Input_UgasInputRouter_Owner"></a> Owner

The controller this router activates abilities on (§11.3). Lets the input system wire
itself as the owner's input-state source for latent input tasks like WaitInputRelease (§10.3).

```csharp
public UgasController Owner { get; }
```

#### Property Value

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

## Methods

### <a id="Jbltx_Ugas_Input_UgasInputRouter_BindAction_System_String_System_String_"></a> BindAction\(string, string\)

Binds an action's InputID (§11.2) to the ability it activates.

```csharp
public void BindAction(string actionName, string abilityName)
```

#### Parameters

`actionName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`abilityName` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Input_UgasInputRouter_IsActionActive_System_String_"></a> IsActionActive\(string\)

True if the action is contained in at least one currently-active set.

```csharp
public bool IsActionActive(string actionName)
```

#### Parameters

`actionName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_UgasInputRouter_IsActive_Jbltx_Ugas_Definitions_ActionSetDefinition_"></a> IsActive\(ActionSetDefinition\)

True while a set is active: its tag gate passes AND it is not suppressed by an exclusive set
(§11.3 rule 4). The tag gate is all <code>RequiredTags</code> present and no <code>BlockedTags</code> present.

```csharp
public bool IsActive(ActionSetDefinition set)
```

#### Parameters

`set` [ActionSetDefinition](Jbltx.Ugas.Definitions.ActionSetDefinition.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_UgasInputRouter_RegisterActionSet_Jbltx_Ugas_Definitions_ActionSetDefinition_"></a> RegisterActionSet\(ActionSetDefinition\)

```csharp
public void RegisterActionSet(ActionSetDefinition set)
```

#### Parameters

`set` [ActionSetDefinition](Jbltx.Ugas.Definitions.ActionSetDefinition.md)

### <a id="Jbltx_Ugas_Input_UgasInputRouter_SendInput_System_String_"></a> SendInput\(string\)

Feeds an input event for <code class="paramref">actionName</code>: if the action is in an active set and
bound to an ability, activates it. Returns whether an ability activated.

```csharp
public bool SendInput(string actionName)
```

#### Parameters

`actionName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
