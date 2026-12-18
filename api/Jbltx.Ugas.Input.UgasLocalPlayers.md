# <a id="Jbltx_Ugas_Input_UgasLocalPlayers"></a> Class UgasLocalPlayers

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

The local players of one machine and the GC each controls (SPEC §11.9). A player is numbered from 0
(its <code>PlayerIndex</code>); it controls at most one GC, and a GC is controlled by at most one player.
A GC that no player controls receives no input. Which GC a player controls is not GC state: it is not
saved (§14) and says nothing about affiliation (§17.2).

```csharp
public sealed class UgasLocalPlayers
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UgasLocalPlayers](Jbltx.Ugas.Input.UgasLocalPlayers.md)

## Remarks

[SceneLoader](Jbltx.Ugas.Scene.SceneLoader.md) assigns the placements that carry a <code>PlayerIndex</code>
(§18.2); title code may give a player another GC at any time with [SetControlled(int, UgasController)](Jbltx.Ugas.Input.UgasLocalPlayers.md#Jbltx_Ugas_Input_UgasLocalPlayers_SetControlled_System_Int32_Jbltx_Ugas_Runtime_UgasController_)
(a respawn, a vehicle, a possessed creature). A [UgasInputRouter](Jbltx.Ugas.Input.UgasInputRouter.md) built for a player index
routes to whatever GC that player controls now.

## Methods

### <a id="Jbltx_Ugas_Input_UgasLocalPlayers_GetControlled_System_Int32_"></a> GetControlled\(int\)

The GC player <code class="paramref">playerIndex</code> controls, or null.

```csharp
public UgasController GetControlled(int playerIndex)
```

#### Parameters

`playerIndex` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Input_UgasLocalPlayers_PlayerIndexOf_Jbltx_Ugas_Runtime_UgasController_"></a> PlayerIndexOf\(UgasController\)

The index of the player controlling <code class="paramref">gc</code>, or -1 when none does.

```csharp
public int PlayerIndexOf(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Input_UgasLocalPlayers_Release_Jbltx_Ugas_Runtime_UgasController_"></a> Release\(UgasController\)

Releases <code class="paramref">gc</code> from the player controlling it, if any.

```csharp
public void Release(UgasController gc)
```

#### Parameters

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Input_UgasLocalPlayers_SetControlled_System_Int32_Jbltx_Ugas_Runtime_UgasController_"></a> SetControlled\(int, UgasController\)

Gives player <code class="paramref">playerIndex</code> control of <code class="paramref">gc</code> (null releases it).
A GC is controlled by at most one player, so a player that controlled <code class="paramref">gc</code> before
is released.

```csharp
public void SetControlled(int playerIndex, UgasController gc)
```

#### Parameters

`playerIndex` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`gc` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

#### Remarks

Every mapping change of one call is committed before any [ControlChanged](Jbltx.Ugas.Input.UgasLocalPlayers.md#Jbltx_Ugas_Input_UgasLocalPlayers_ControlChanged) is raised;
notifications are queued and raised in order (the released player first, then the assigned one).
A change a handler makes runs after the outer call's mappings are committed, and its notifications
are raised after the ones already queued.

### <a id="Jbltx_Ugas_Input_UgasLocalPlayers_ControlChanged"></a> ControlChanged

Raised after a player's controlled GC changes: (playerIndex, previous, current).

```csharp
public event Action<int, UgasController, UgasController> ControlChanged
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action-3)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [UgasController](Jbltx.Ugas.Runtime.UgasController.md), [UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>
