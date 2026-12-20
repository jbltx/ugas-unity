# <a id="Jbltx_Ugas_Runtime_UgasWorld"></a> Class UgasWorld

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

The tick-time clock shared by controllers that can affect one another (SPEC §9.3 rule 4, §10.7 rule 8).
At one instant it processes the events of every member together: the calls made from outside first,
then the waits due at it in the order they began waiting, each followed by its tasks, then the periodic
executions of every member in the order their instances became active, then the expiries in that order.
The order in which the controllers were created or added plays no part.

```csharp
public sealed class UgasWorld
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UgasWorld](Jbltx.Ugas.Runtime.UgasWorld.md)

## Remarks

Every controller starts in a world of its own, so a lone controller behaves as it always did. Put
controllers that read or apply to one another in one world with [Add(UgasController)](Jbltx.Ugas.Runtime.UgasWorld.md#Jbltx_Ugas_Runtime_UgasWorld_Add_Jbltx_Ugas_Runtime_UgasController_), and
advance it once per step: [Tick(float)](Jbltx.Ugas.Runtime.UgasWorld.md#Jbltx_Ugas_Runtime_UgasWorld_Tick_System_Single_) on the world, or [Tick(float)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_Tick_System_Single_) on any one
member (it advances the whole world). Members that tick from Update advance the world on the first
Update of a frame; the others' Updates that frame do nothing.

<p>
The activation and wait orders are not part of a snapshot (§14.2): a snapshot captures one controller at
a closed instant, its records in the order their instances were applied (§14.3), and a restore re-applies
them in that order, so they take new places in the world's activation order, after every instance active
in the world at the time. In-progress ability activations, and so their waits, are not captured (§14.2).
</p>

## Properties

### <a id="Jbltx_Ugas_Runtime_UgasWorld_Members"></a> Members

The effects systems of the controllers in this world, in the order they were added.

```csharp
public IReadOnlyList<GameplayEffectsSystem> Members { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[GameplayEffectsSystem](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md)\>

### <a id="Jbltx_Ugas_Runtime_UgasWorld_Now"></a> Now

The world's clock: the sum of every Tick delta, in tick-time units (§9.2).

```csharp
public double Now { get; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_UgasWorld_OperationInProgress"></a> OperationInProgress

True while an effects operation of any member is in progress, or the clock is advancing.

```csharp
public bool OperationInProgress { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="Jbltx_Ugas_Runtime_UgasWorld_Add_Jbltx_Ugas_Runtime_UgasController_"></a> Add\(UgasController\)

Moves <code class="paramref">controller</code> into this world. Running effects are never re-timed, so the move is
allowed only when the controller has no active effects, no queued RunInSequence instances and no
pending waits, or when its clock reads exactly this world's [Now](Jbltx.Ugas.Runtime.UgasWorld.md#Jbltx_Ugas_Runtime_UgasWorld_Now). Add controllers before
their effects start. Its active instances and waits take places after this world's in the activation
and wait orders, keeping their own order.

```csharp
public void Add(UgasController controller)
```

#### Parameters

`controller` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

#### Exceptions

 [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception)

Either world has an operation in progress, or the
controller has running effects, queued instances or waits and its clock differs from this world's.

### <a id="Jbltx_Ugas_Runtime_UgasWorld_Add_Jbltx_Ugas_Runtime_GameplayEffectsSystem_"></a> Add\(GameplayEffectsSystem\)

Moves <code class="paramref">controller</code> into this world. Running effects are never re-timed, so the move is
allowed only when the controller has no active effects, no queued RunInSequence instances and no
pending waits, or when its clock reads exactly this world's [Now](Jbltx.Ugas.Runtime.UgasWorld.md#Jbltx_Ugas_Runtime_UgasWorld_Now). Add controllers before
their effects start. Its active instances and waits take places after this world's in the activation
and wait orders, keeping their own order.

```csharp
public void Add(GameplayEffectsSystem system)
```

#### Parameters

`system` [GameplayEffectsSystem](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md)

#### Exceptions

 [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception)

Either world has an operation in progress, or the
controller has running effects, queued instances or waits and its clock differs from this world's.

### <a id="Jbltx_Ugas_Runtime_UgasWorld_AdvanceEffects_System_Single_"></a> AdvanceEffects\(float\)

Advances the effects clock by <code class="paramref">deltaSeconds</code> (§9.3). First closes the current
instant, then processes every instant due strictly before the new time, earliest first, across all
members. Events due exactly at the new time stay pending until the next Tick or
[CloseInstant()](Jbltx.Ugas.Runtime.UgasWorld.md#Jbltx_Ugas_Runtime_UgasWorld_CloseInstant), so applications and removals made at that instant come first. The result
does not depend on how time is split into ticks (§9.3 rules 3 and 4, §10.7 rule 7).

```csharp
public void AdvanceEffects(float deltaSeconds)
```

#### Parameters

`deltaSeconds` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Exceptions

 [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception)

A positive delta while an effects operation of any member
is in progress (see [Tick(float)](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_Tick_System_Single_)).

### <a id="Jbltx_Ugas_Runtime_UgasWorld_CloseInstant"></a> CloseInstant\(\)

Processes every wait, execution and expiry due at [Now](Jbltx.Ugas.Runtime.UgasWorld.md#Jbltx_Ugas_Runtime_UgasWorld_Now) on every member, without
advancing time (see [CloseInstant()](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md#Jbltx_Ugas_Runtime_GameplayEffectsSystem_CloseInstant)).

```csharp
public void CloseInstant()
```

### <a id="Jbltx_Ugas_Runtime_UgasWorld_Remove_Jbltx_Ugas_Runtime_GameplayEffectsSystem_"></a> Remove\(GameplayEffectsSystem\)

Takes <code class="paramref">system</code> out of this world into one of its own, on a clock that reads the
same time, so nothing it has scheduled moves. A destroyed controller leaves its world this way.

```csharp
public void Remove(GameplayEffectsSystem system)
```

#### Parameters

`system` [GameplayEffectsSystem](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md)

### <a id="Jbltx_Ugas_Runtime_UgasWorld_Tick_System_Single_"></a> Tick\(float\)

Advances the world by <code class="paramref">deltaSeconds</code>: the effects of every member (see
[AdvanceEffects(float)](Jbltx.Ugas.Runtime.UgasWorld.md#Jbltx_Ugas_Runtime_UgasWorld_AdvanceEffects_System_Single_)), then each member controller's ability tasks and activation timeouts,
in the order the members were added.

```csharp
public void Tick(float deltaSeconds)
```

#### Parameters

`deltaSeconds` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_UgasWorld_WorldLoaded"></a> WorldLoaded

Raised once an accepted world load has completed (§14.6), before any later operation, with the scene that
now holds the world's instances. Every GC the world held before has ended: code that observes GCs registers
again from here. Not a GC event and not a cue notification; a refused load raises nothing.

```csharp
public event Action<LoadedScene> WorldLoaded
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action-1)<[LoadedScene](Jbltx.Ugas.Scene.LoadedScene.md)\>
