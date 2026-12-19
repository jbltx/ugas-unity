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

<p>
Routing (§11.9): build the router for a local player with
[UgasInputRouter(UgasLocalPlayers, int)](Jbltx.Ugas.Input.UgasInputRouter.md#Jbltx_Ugas_Input_UgasInputRouter__ctor_Jbltx_Ugas_Input_UgasLocalPlayers_System_Int32_) and it sends input to whatever GC that player
controls now (the scene placement carrying its <code>PlayerIndex</code>, or a GC title code gave it). While
the player controls nothing, no input is routed. [UgasInputRouter(UgasController)](Jbltx.Ugas.Input.UgasInputRouter.md#Jbltx_Ugas_Input_UgasInputRouter__ctor_Jbltx_Ugas_Runtime_UgasController_) binds
a fixed GC directly: the title's own control decision, which §11.9 allows ("title code MAY give a
player another GC"); it is kept for existing code and single-GC setups.
</p>

## Constructors

### <a id="Jbltx_Ugas_Input_UgasInputRouter__ctor_Jbltx_Ugas_Runtime_UgasController_"></a> UgasInputRouter\(UgasController\)

```csharp
public UgasInputRouter(UgasController owner)
```

#### Parameters

`owner` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Input_UgasInputRouter__ctor_Jbltx_Ugas_Input_UgasLocalPlayers_System_Int32_"></a> UgasInputRouter\(UgasLocalPlayers, int\)

Routes the input of local player <code class="paramref">playerIndex</code> (§11.9): the owner is the GC that
player controls in <code class="paramref">players</code> at the time of each call, and nothing while it
controls none.

```csharp
public UgasInputRouter(UgasLocalPlayers players, int playerIndex)
```

#### Parameters

`players` [UgasLocalPlayers](Jbltx.Ugas.Input.UgasLocalPlayers.md)

`playerIndex` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Input_UgasInputRouter_ActiveActionSets"></a> ActiveActionSets

The names of the action sets currently active on the owner (§11.3 ActiveActionSets).

```csharp
public IEnumerable<string> ActiveActionSets { get; }
```

#### Property Value

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Input_UgasInputRouter_Owner"></a> Owner

The controller this router activates abilities on now (§11.3, §11.9); null while its player
controls no GC. Lets the input system wire itself as the owner's input-state source for latent
input tasks like WaitInputRelease (§10.3).

```csharp
public UgasController Owner { get; }
```

#### Property Value

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Input_UgasInputRouter_PlayerIndex"></a> PlayerIndex

The local player this router serves, or -1 for a router bound directly to a GC.

```csharp
public int PlayerIndex { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="Jbltx_Ugas_Input_UgasInputRouter_BindAction_System_String_System_String_"></a> BindAction\(string, string\)

Binds an action to an ability by name, on the router side. Grants that carry the action as their own
<code>InputID</code> (§4.6) need no binding. A router binding activates by ability name: the owner's grants
of that ability are tried in ascending handle order until one activates.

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

### <a id="Jbltx_Ugas_Input_UgasInputRouter_OwnerHasAllTags_System_Collections_Generic_IReadOnlyList_System_String__"></a> OwnerHasAllTags\(IReadOnlyList<string\>\)

True when the current owner has every tag in <code class="paramref">tags</code>: a binding's
<code>Tags.RequiredTags</code> (§11.5). An empty list passes; no owner, or a tag the owner's registry
does not know, fails.

```csharp
public bool OwnerHasAllTags(IReadOnlyList<string> tags)
```

#### Parameters

`tags` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_UgasInputRouter_RegisterActionSet_Jbltx_Ugas_Definitions_ActionSetDefinition_"></a> RegisterActionSet\(ActionSetDefinition\)

```csharp
public void RegisterActionSet(ActionSetDefinition set)
```

#### Parameters

`set` [ActionSetDefinition](Jbltx.Ugas.Definitions.ActionSetDefinition.md)

### <a id="Jbltx_Ugas_Input_UgasInputRouter_SendInput_System_String_"></a> SendInput\(string\)

Feeds an input event for <code class="paramref">actionName</code> when the action is in an active set (§11.3):
every owner grant whose InputID names the action is attempted, in ascending handle order, whether or
not an earlier one activated (§11.9); then a router binding from [BindAction(string, string)](Jbltx.Ugas.Input.UgasInputRouter.md#Jbltx_Ugas_Input_UgasInputRouter_BindAction_System_String_System_String_), if any,
activates by ability name. Returns whether anything activated.

```csharp
public bool SendInput(string actionName)
```

#### Parameters

`actionName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
