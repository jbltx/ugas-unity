# <a id="Jbltx_Ugas_Abilities"></a> Namespace Jbltx.Ugas.Abilities

### Classes

 [AbilityTaskBase](Jbltx.Ugas.Abilities.AbilityTaskBase.md)

Base class for latent ability tasks (SPEC §10). Handles the lifecycle state and
[TickInterval](Jbltx.Ugas.Abilities.IAbilityTask.md#Jbltx_Ugas_Abilities_IAbilityTask_TickInterval) accumulation so concrete tasks only implement
[OnTick(float)](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_OnTick_System_Single_) and call [Complete()](Jbltx.Ugas.Abilities.AbilityTaskBase.md#Jbltx_Ugas_Abilities_AbilityTaskBase_Complete) when their trigger fires.

 [AbilityTaskFactory](Jbltx.Ugas.Abilities.AbilityTaskFactory.md)

Builds [IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md) instances from authored [AbilityTaskDefinition](Jbltx.Ugas.Definitions.AbilityTaskDefinition.md)
data (SPEC §10). Unknown task types fall back to a [NoOpTask](Jbltx.Ugas.Abilities.NoOpTask.md) that completes
immediately, so an ability never hangs on a type this reference implementation doesn't model yet.

 [ApplyEffectInRadiusTask](Jbltx.Ugas.Abilities.ApplyEffectInRadiusTask.md)

The spatial ability task (SPEC §10.3 / §17.3): on its first evaluation it applies an effect to
every actor within a radius of the instigator, skipping anyone owning the ignore tag, then
completes. This is the runtime behind an authored <code>ApplyEffectToActorsInRadius</code> task — e.g.
the Barbarian Whirlwind striking every enemy in range with its damage effect.

 [ApplyEffectToOwnerTask](Jbltx.Ugas.Abilities.ApplyEffectToOwnerTask.md)

Applies an effect to the ability's owner (SPEC §10.3): the payload of self-targeted verbs like
gather (grant materials), consume (restore a need), or buff-self. Instantaneous: it completes
during its own activation (§10.7 rule 2). Resolves its <code>EffectClass</code>
against the instigator's effect registry and applies it, with the owner as the source.

 [ApplyEffectToTargetTask](Jbltx.Ugas.Abilities.ApplyEffectToTargetTask.md)

Applies an effect to one target (SPEC §10.8 <code>ApplyEffectToTarget</code>), with the instigator as source
(§9.4.2). The target is selected when the task activates, by the first §10.8 rule that applies:

<ol><li><b>Supplied target.</b> When the activation carries target data (§4.5), that target is the only
candidate: it is selected when it passes the filter and is within range, otherwise nothing is selected and
rule 2 does not apply.</li><li><b>Nearest candidate.</b> Without target data, the first result of <code>Nearest(ownerAnchor, 1, filter)</code>
(§17.2) that lies within range.</li></ol>

 [NoOpTask](Jbltx.Ugas.Abilities.NoOpTask.md)

Completes during its activation — fallback for task types not yet modeled (SPEC §10.7).

 [RemoveEffectFromOwnerTask](Jbltx.Ugas.Abilities.RemoveEffectFromOwnerTask.md)

Removes an active effect from the ability's owner by effect class (SPEC §10.3): the payload of
verbs that clear a state — dropping a stance, cancelling a channel, ending a self-applied buff.
Removes every active and queued instance of the effect, whoever applied it, together (§9.6 rule 5): the
waiting ones first so none starts, then the running ones in the order they became active. No-op when there is none.
Instantaneous: it completes during its own activation (§10.7 rule 2).

 [TargetSelection](Jbltx.Ugas.Abilities.TargetSelection.md)

Anchor and range tests shared by §8.3 check 8 and §10.8 target selection.

 [WaitAnyTask](Jbltx.Ugas.Abilities.WaitAnyTask.md)

Waits on alternatives (SPEC §10.7 Concurrency, §10.8 <code>WaitAny</code>): activates its children in declaration
order, completes when the first one completes and cancels the others. A child that completes during its own
activation completes the task at once, and the children after it are not activated. Children that complete
in the same tick are taken in declaration order. Cancelling the task cancels every child still waiting.

 [WaitDelayTask](Jbltx.Ugas.Abilities.WaitDelayTask.md)

A latent task that waits a fixed duration, then completes (SPEC §10.8) — the canonical cast-time /
wind-up primitive. Built from a <code>WaitDelay</code> task entry with a <code>Duration</code> parameter.

 [WaitInputReleaseTask](Jbltx.Ugas.Abilities.WaitInputReleaseTask.md)

Latent input task (SPEC §10.3 Input-Based / WaitInputRelease): pauses the ability until the
triggering input action is released — the "hold to aim / charge, release to fire" shape. Polls the
owner's [IInputStateSource](Jbltx.Ugas.Input.IInputStateSource.md) (auto-wired by the input system), completing
once the action is no longer held. If no input state is attached (an unwired eval-sim) or no action
is named, it completes immediately rather than hanging the ability.

 [WaitTagAddedTask](Jbltx.Ugas.Abilities.WaitTagAddedTask.md)

Waits until the owner has <code>Tag</code> (SPEC §10.8 <code>WaitTagAdded</code>), e.g. "resume once <code>State.Reloaded</code> appears".

 [WaitTagRemovedTask](Jbltx.Ugas.Abilities.WaitTagRemovedTask.md)

Waits until the owner no longer has <code>Tag</code> (SPEC §10.8 <code>WaitTagRemoved</code>).

 [WaitTagTaskBase](Jbltx.Ugas.Abilities.WaitTagTaskBase.md)

Latent task that pauses the ability until the owner's tag state meets a condition (SPEC §10.8
<code>WaitTagAdded</code> / <code>WaitTagRemoved</code>). Completes during its activation if the condition already
holds; otherwise right after the effect event that meets it, before the next event (§10.7 rule 9).
A tag changed outside an effect event (a loose tag) is seen on the owner's next update.

### Structs

 [AbilityTaskContext](Jbltx.Ugas.Abilities.AbilityTaskContext.md)

The execution context a task needs beyond its authored definition (SPEC §10): the instigating
controller, the spatial provider it queries (§17), the ability level, the activation's target data
(§4.5) and the ability's <code>MaxRange</code> (§8.7). Supplied by <code>GameplayAbility.OnActivate</code>;
<code>default</code> for context-free tasks.

### Interfaces

 [IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

A latent ability task (SPEC §10): an asynchronous node that pauses ability execution until a
trigger condition (timer, gameplay event, input, tag change, overlap, animation notify) is
met, then resumes the owning ability.

### Enums

 [AbilityState](Jbltx.Ugas.Abilities.AbilityState.md)

The gameplay-ability lifecycle states (SPEC §8). Legal transitions:

<ol><li>[NotGranted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_NotGranted) → [Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) (GrantAbility)</li><li>[Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) → [Activating](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Activating) (TryActivate)</li><li>[Activating](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Activating) → [Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) (activation fails validation)</li><li>[Activating](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Activating) → [Active](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Active) (Commit)</li><li>[Active](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Active) → [Ending](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Ending) (End or Cancel)</li><li>[Ending](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Ending) → [Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) (ability ends; re-activatable)</li><li>[Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) → [PendingConfirmation](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_PendingConfirmation) (BeginActivation passes the synchronous checks, §8.8.1)</li><li>[PendingConfirmation](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_PendingConfirmation) → [Active](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Active) (ResolveActivation succeeds, rechecks and commits)</li><li>[PendingConfirmation](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_PendingConfirmation) → [Granted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_Granted) (rejection, deadline, failed recheck or commit, cancel, §8.8.2)</li><li>any → [NotGranted](Jbltx.Ugas.Abilities.AbilityState.md#Jbltx_Ugas_Abilities_AbilityState_NotGranted) (UngrantAbility; retires pending attempts and ends an active one)</li></ol>

 [AbilityTaskState](Jbltx.Ugas.Abilities.AbilityTaskState.md)

Ability-task lifecycle states (SPEC §10).
