using System.Collections.Generic;
using Jbltx.Ugas.Abilities;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Kernel;
using Jbltx.Ugas.Tags;

namespace Jbltx.Ugas.Runtime
{
    /// <summary>
    /// A live gameplay ability and its §8 lifecycle state machine, re-homed onto the Unity-native
    /// runtime. Drives NotGranted → Granted → Activating → Active → Ending → Granted, with
    /// Activating → Granted on validation failure. Activation-tag checks use interned handles
    /// resolved once at grant time. Cost and cooldown are applied as GameplayEffects; ability-task
    /// execution (§10) remains a virtual stub.
    /// </summary>
    public class GameplayAbility
    {
        public GameplayAbilityDefinition Definition { get; }
        public AbilityState State { get; private set; } = AbilityState.NotGranted;
        public int Level { get; private set; } = 1;

        protected IUgasRuntime Runtime { get; private set; }

        // Activation-tag handles, resolved once when granted.
        private readonly List<GameplayTag> _activationRequired = new List<GameplayTag>();
        private readonly List<GameplayTag> _activationBlocked = new List<GameplayTag>();
        private readonly List<GameplayTag> _blockedBy = new List<GameplayTag>();
        private readonly List<GameplayTag> _activationOwned = new List<GameplayTag>();
        // §8 inter-ability relationship handles (resolved once when granted). These describe THIS ability
        // and are coordinated across the owner's abilities by the controller (§8.6/§8.7): AbilityTags is
        // this ability's identity; CancelAbilitiesWith names ability-identity tags this cancels on activation;
        // BlockAbilitiesWith names ability-identity tags this blocks from activating while it is active.
        private readonly List<GameplayTag> _abilityTags = new List<GameplayTag>();
        private readonly List<GameplayTag> _cancelAbilitiesWith = new List<GameplayTag>();
        private readonly List<GameplayTag> _blockAbilitiesWith = new List<GameplayTag>();
        // Tags the cooldown effect grants for its duration; their presence means "on cooldown".
        private readonly List<GameplayTag> _cooldownTags = new List<GameplayTag>();
        private readonly List<IAbilityTask> _runningTasks = new List<IAbilityTask>();
        // Index of the task currently pausing the ability; -1 when no sequence is running (§10.2).
        private int _currentTaskIndex = -1;

        /// <summary>The ability's currently-instantiated tasks (§10), in declaration order.</summary>
        public IReadOnlyList<IAbilityTask> RunningTasks => _runningTasks;

        /// <summary>This ability's identity tags (§8.7 AbilityTags), resolved at grant time.</summary>
        public IReadOnlyList<GameplayTag> AbilityTags => _abilityTags;

        /// <summary>Ability-identity tags this ability cancels on activation (§8.6/§8.7 CancelAbilitiesWithTags).</summary>
        public IReadOnlyList<GameplayTag> CancelAbilitiesWithTags => _cancelAbilitiesWith;

        /// <summary>Ability-identity tags this ability blocks from activating while it is active (§8.7 BlockAbilitiesWithTags).</summary>
        public IReadOnlyList<GameplayTag> BlockAbilitiesWithTags => _blockAbilitiesWith;

        public GameplayAbility(GameplayAbilityDefinition definition, int level = 1)
        {
            Definition = definition;
            Level = level;
        }

        /// <summary>NotGranted → Granted. Resolves activation-tag handles against the runtime registry.</summary>
        public void Grant(IUgasRuntime runtime)
        {
            if (State != AbilityState.NotGranted) return;
            var registry = runtime.OwnedTags.Registry;
            Resolve(registry, Definition.Tags.ActivationRequiredTags, _activationRequired);
            Resolve(registry, Definition.Tags.ActivationBlockedTags, _activationBlocked);
            Resolve(registry, Definition.Tags.BlockedByTags, _blockedBy);
            Resolve(registry, Definition.Tags.ActivationOwnedTags, _activationOwned);
            Resolve(registry, Definition.Tags.AbilityTags, _abilityTags);
            Resolve(registry, Definition.Tags.CancelAbilitiesWithTags, _cancelAbilitiesWith);
            Resolve(registry, Definition.Tags.BlockAbilitiesWithTags, _blockAbilitiesWith);
            _cooldownTags.Clear();
            if (Definition.Cooldown != null) Resolve(registry, Definition.Cooldown.GrantedTags, _cooldownTags);
            State = AbilityState.Granted;
        }

        /// <summary>True if currently Granted and all §8 requirements are met.</summary>
        public bool CanActivate(IUgasRuntime runtime)
        {
            if (runtime == null || State != AbilityState.Granted) return false;
            return MeetsActivationRequirements(runtime);
        }

        /// <summary>State-independent §8 requirement checks (tags, cost, cooldown).</summary>
        protected bool MeetsActivationRequirements(IUgasRuntime runtime) => MeetsActivationRequirements(runtime, null);

        /// <summary>
        /// §8 requirement checks with per-attempt SetByCaller values for the cost (§8.8 attempts carry their payload).
        /// </summary>
        protected internal bool MeetsActivationRequirements(IUgasRuntime runtime, IReadOnlyDictionary<string, float> setByCaller)
        {
            var tags = runtime.OwnedTags;
            if (_activationRequired.Count > 0 && !tags.HasAll(_activationRequired)) return false;
            if (_activationBlocked.Count > 0 && tags.HasAny(_activationBlocked)) return false;
            if (_blockedBy.Count > 0 && tags.HasAny(_blockedBy)) return false;
            if (!(setByCaller == null ? CheckCost(runtime) : CheckCost(runtime, setByCaller))) return false;
            if (!CheckCooldown(runtime)) return false;
            return true;
        }

        // ---- §8.8 asynchronous activation (driven by UgasController.BeginActivation / ResolveActivation) ----

        /// <summary>Invoked once whenever an Active ability finishes ending (normally or by cancellation).</summary>
        internal System.Action<GameplayAbility> Ended;

        /// <summary>Granted → PendingConfirmation. Commits nothing (§8.8.1).</summary>
        internal void EnterPendingConfirmation()
        {
            if (State == AbilityState.Granted) State = AbilityState.PendingConfirmation;
        }

        /// <summary>PendingConfirmation → Granted (failure, timeout, cancel): nothing to undo.</summary>
        internal void LeavePendingConfirmation()
        {
            if (State == AbilityState.PendingConfirmation) State = AbilityState.Granted;
        }

        /// <summary>
        /// The commit step of PendingConfirmation → Active (cost, cooldown, owned tags). The ability stays
        /// PendingConfirmation, so the controller can roll the commit back before <see cref="EnterActive"/>.
        /// </summary>
        internal void CommitPending(IUgasRuntime runtime, IReadOnlyDictionary<string, float> setByCaller)
        {
            if (State != AbilityState.PendingConfirmation) return;
            Runtime = runtime;
            if (setByCaller == null) Commit(runtime);
            else Commit(runtime, setByCaller);
        }

        /// <summary>PendingConfirmation → Active after a successful commit: the tasks start.</summary>
        internal void EnterActive(IUgasRuntime runtime)
        {
            if (State != AbilityState.PendingConfirmation) return; // ungranted mid-commit: never resurrect it
            State = AbilityState.Active;
            OnActivate(runtime);
        }

        /// <summary>A rolled-back commit: back to Granted with nothing held.</summary>
        internal void AbandonCommit()
        {
            Runtime = null;
            LeavePendingConfirmation();
        }

        // Set when ungranted while Ending: the end in progress then finishes at NotGranted, not Granted.
        private bool _ungrantedWhileEnding;

        /// <summary>Any → NotGranted. An Active ability is cancelled first (its cost and cooldown stay).</summary>
        internal void Ungrant()
        {
            if (State == AbilityState.Active) CancelAbility();
            if (State == AbilityState.Ending) _ungrantedWhileEnding = true;
            State = AbilityState.NotGranted;
        }

        /// <summary>Granted → Activating → Active on success; back to Granted on failure.</summary>
        public bool TryActivate(IUgasRuntime runtime)
        {
            (runtime as UgasController)?.ThrowIfCommitting(nameof(TryActivate));
            if (runtime == null || State != AbilityState.Granted) return false;

            State = AbilityState.Activating;
            if (!MeetsActivationRequirements(runtime))
            {
                State = AbilityState.Granted;
                return false;
            }

            Runtime = runtime;
            Commit(runtime);
            State = AbilityState.Active;
            OnActivate(runtime);
            return true;
        }

        /// <summary>Active → Ending → Granted.</summary>
        public void EndAbility()
        {
            // Mid-commit (§8.8.3) an end is queued until the commit settles, like every lifecycle request.
            if (Runtime is UgasController gc && gc.DeferWhileCommitting(EndAbility)) return;
            if (State != AbilityState.Active) return;
            State = AbilityState.Ending;
            OnEnd(false);
            FinishEnding();
        }

        /// <summary>Active → Ending → Granted (cancellation).</summary>
        public void CancelAbility()
        {
            if (Runtime is UgasController gc && gc.DeferWhileCommitting(CancelAbility)) return;
            if (State != AbilityState.Active) return;
            State = AbilityState.Ending;
            OnEnd(true);
            FinishEnding();
        }

        private void FinishEnding()
        {
            if (Runtime != null)
            {
                for (int i = 0; i < _activationOwned.Count; i++) Runtime.OwnedTags.RemoveTag(_activationOwned[i]);
            }
            Runtime = null;
            // Ungranted by a callback during this end (e.g. a tag-change subscriber): stay NotGranted.
            State = _ungrantedWhileEnding || State == AbilityState.NotGranted ? AbilityState.NotGranted : AbilityState.Granted;
            _ungrantedWhileEnding = false;
            Ended?.Invoke(this);
        }

        // ---- Hooks (overridable; default behaviour intentionally minimal) ----

        /// <summary>Validates the cost can be paid (§8.3): see <see cref="IUgasRuntime.CanAfford"/>.</summary>
        protected virtual bool CheckCost(IUgasRuntime runtime) => runtime.CanAfford(Definition.Cost, Level);

        /// <summary>
        /// Cost check with per-attempt SetByCaller values (§8.8). The default reads them through
        /// <see cref="UgasController.CanAfford(GameplayEffectDefinition, int, IReadOnlyDictionary{string, float})"/>;
        /// other runtimes fall back to <see cref="CheckCost(IUgasRuntime)"/>.
        /// </summary>
        protected virtual bool CheckCost(IUgasRuntime runtime, IReadOnlyDictionary<string, float> setByCaller)
            => runtime is UgasController gc ? gc.CanAfford(Definition.Cost, Level, setByCaller) : CheckCost(runtime);

        /// <summary>Validates the ability is not on cooldown (no cooldown-granted tag present, §8.5).</summary>
        protected virtual bool CheckCooldown(IUgasRuntime runtime)
            => _cooldownTags.Count == 0 || !runtime.OwnedTags.HasAny(_cooldownTags);

        /// <summary>Commit phase (§8): apply Cost (Instant) + Cooldown (durational) effects, grant owned tags.</summary>
        protected virtual void Commit(IUgasRuntime runtime)
        {
            if (Definition.Cost != null) runtime.ApplyEffect(Definition.Cost, Level);
            if (Definition.Cooldown != null) runtime.ApplyEffect(Definition.Cooldown, Level);
            for (int i = 0; i < _activationOwned.Count; i++) runtime.OwnedTags.AddTag(_activationOwned[i]);
        }

        /// <summary>Commit with per-attempt SetByCaller values (§8.8): the cost resolves against them.</summary>
        protected virtual void Commit(IUgasRuntime runtime, IReadOnlyDictionary<string, float> setByCaller)
        {
            if (!(runtime is UgasController gc)) { Commit(runtime); return; }
            if (Definition.Cost != null) gc.ApplyEffect(Definition.Cost, Level, null, setByCaller);
            if (Definition.Cooldown != null) gc.ApplyEffect(Definition.Cooldown, Level, null, setByCaller);
            for (int i = 0; i < _activationOwned.Count; i++) runtime.OwnedTags.AddTag(_activationOwned[i]);
        }

        /// <summary>True while this ability holds every one of its ActivationOwnedTags (false when it has none).</summary>
        public bool HoldsActivationOwnedTags(IUgasRuntime runtime)
            => runtime != null && _activationOwned.Count > 0 && runtime.OwnedTags.HasAll(_activationOwned);

        /// <summary>
        /// Called on entering Active: instantiates the ability's tasks (§10) and activates the FIRST one.
        /// Tasks run in declaration order — each pauses the ability until it completes, then the next is
        /// activated (§10.1/§10.2: a task "pauses ability execution … then resumes the owning ability").
        /// They are sequential, not concurrent: at most one task is Active at a time. See <see cref="TickTasks"/>.
        /// </summary>
        protected virtual void OnActivate(IUgasRuntime runtime)
        {
            // Spatial/targeted tasks (§10.3/§17.3) need the instigator + its spatial provider; others ignore it.
            var instigator = runtime as UgasController;
            var ctx = new AbilityTaskContext(instigator, instigator != null ? instigator.SpatialProvider : null, Level);

            var tasks = Definition.Tasks;
            for (int i = 0; i < tasks.Count; i++)
                _runningTasks.Add(AbilityTaskFactory.Create(tasks[i], ctx));

            _currentTaskIndex = -1;
            AdvanceToNextTask(); // activates task 0, if any
        }

        /// <summary>
        /// Advances this ability's task sequence one step, called by the controller each tick (§10.2):
        /// ticks the current (only) Active task, and when it completes, activates the next. When the last
        /// task completes the ability auto-ends (releasing its owned tags and returning to Granted so it can
        /// re-activate). A cancelled task cancels the ability.
        /// </summary>
        public void TickTasks(float deltaSeconds)
        {
            if (State != AbilityState.Active) return;
            if (_currentTaskIndex < 0 || _currentTaskIndex >= _runningTasks.Count) return;

            var task = _runningTasks[_currentTaskIndex];
            if (task.State == AbilityTaskState.Active) task.Tick(deltaSeconds);

            if (task.State == AbilityTaskState.Completed) AdvanceToNextTask();
            else if (task.State == AbilityTaskState.Cancelled) CancelAbility();
        }

        /// <summary>Activates the next task in declaration order; auto-ends the ability when the sequence is exhausted.</summary>
        private void AdvanceToNextTask()
        {
            _currentTaskIndex++;
            if (_currentTaskIndex < _runningTasks.Count)
                _runningTasks[_currentTaskIndex].Activate();
            else if (_runningTasks.Count > 0 && State == AbilityState.Active)
                EndAbility(); // all authored tasks done → the ability's latent work is complete (§10.2)
        }

        /// <summary>Called when ending: cancels any in-flight tasks. <paramref name="cancelled"/> distinguishes cancel from normal end.</summary>
        protected virtual void OnEnd(bool cancelled)
        {
            for (int i = 0; i < _runningTasks.Count; i++)
                if (_runningTasks[i].State == AbilityTaskState.Active) _runningTasks[i].Cancel();
            _runningTasks.Clear();
            _currentTaskIndex = -1;
        }

        private static void Resolve(GameplayTagRegistryRuntime registry, IReadOnlyList<string> names, List<GameplayTag> into)
        {
            into.Clear();
            if (names == null) return;
            for (int i = 0; i < names.Count; i++)
            {
                var tag = registry.Resolve(names[i]);
                if (tag.IsValid) into.Add(tag);
            }
        }
    }
}
