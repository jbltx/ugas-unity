# <a id="Jbltx_Ugas_Abilities_AbilityState"></a> Enum AbilityState

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

The gameplay-ability lifecycle states (SPEC §8). Legal transitions:

<ol><li>[NotGranted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_NotGranted) → [Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) (GrantAbility)</li><li>[Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) → [Activating](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Activating) (TryActivate)</li><li>[Activating](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Activating) → [Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) (activation fails validation)</li><li>[Activating](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Activating) → [Active](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Active) (Commit)</li><li>[Active](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Active) → [Ending](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Ending) (End or Cancel)</li><li>[Ending](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Ending) → [Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) (ability ends; re-activatable)</li><li>[Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) → [PendingConfirmation](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_PendingConfirmation) (BeginActivation passes the synchronous checks, §8.8.1)</li><li>[PendingConfirmation](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_PendingConfirmation) → [Active](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Active) (ResolveActivation succeeds, rechecks and commits)</li><li>[PendingConfirmation](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_PendingConfirmation) → [Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) (rejection, deadline, failed recheck or commit, cancel, §8.8.2)</li><li>any → [NotGranted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_NotGranted) (UngrantAbility; retires pending attempts and ends an active one)</li></ol>

```csharp
public enum AbilityState
```

## Fields

<a id="Jbltx_Ugas_Abilities_AbilityState_NotGranted"></a> `NotGranted = 0` 

Not granted to any controller.

<a id="Jbltx_Ugas_Abilities_AbilityState_Granted"></a> `Granted = 1` 

Granted and inactive; eligible for activation.

<a id="Jbltx_Ugas_Abilities_AbilityState_Activating"></a> `Activating = 2` 

Activation requested; validating requirements (point before commit).

<a id="Jbltx_Ugas_Abilities_AbilityState_Active"></a> `Active = 3` 

Committed and executing.

<a id="Jbltx_Ugas_Abilities_AbilityState_Ending"></a> `Ending = 4` 

Ending or being cancelled; cleaning up before returning to Granted.

<a id="Jbltx_Ugas_Abilities_AbilityState_PendingConfirmation"></a> `PendingConfirmation = 5` 

Waiting for an asynchronous validation result (§8.8.1). Nothing is committed: no cost, no
cooldown, no ActivationOwnedTags, no tasks. Not active, but it blocks another activation.
