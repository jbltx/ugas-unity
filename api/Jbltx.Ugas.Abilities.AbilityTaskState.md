# <a id="Jbltx_Ugas_Abilities_AbilityTaskState"></a> Enum AbilityTaskState

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Ability-task lifecycle states (SPEC §10).

```csharp
public enum AbilityTaskState
```

## Fields

<a id="Jbltx_Ugas_Abilities_AbilityTaskState_Inactive"></a> `Inactive = 0` 

Created but not yet active.

<a id="Jbltx_Ugas_Abilities_AbilityTaskState_Ready"></a> `Ready = 1` 

Configured, awaiting activation.

<a id="Jbltx_Ugas_Abilities_AbilityTaskState_Active"></a> `Active = 2` 

Listening / executing.

<a id="Jbltx_Ugas_Abilities_AbilityTaskState_Completed"></a> `Completed = 3` 

Trigger condition met; ability execution resumes.

<a id="Jbltx_Ugas_Abilities_AbilityTaskState_Cancelled"></a> `Cancelled = 4` 

Aborted (ability cancelled, owner died).
