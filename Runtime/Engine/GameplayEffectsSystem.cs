using System;
using System.Collections.Generic;
using Jbltx.Ugas.Cues;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Kernel;

namespace Jbltx.Ugas.Runtime
{
    /// <summary>
    /// Manages a controller's gameplay effects (SPEC §9). Instant effects mutate base values
    /// immediately; HasDuration / Infinite effects are tracked as pooled
    /// <see cref="ActiveGameplayEffect"/> records and advanced over time. Re-homes the validated
    /// Instant/periodic/expiry logic onto Unity-native types.
    /// </summary>
    /// <remarks>
    /// Active-effect records are pooled to avoid per-application allocations. All three execution
    /// policies are wired: <see cref="ExecutionPolicy.RunInParallel"/> (independent instances),
    /// <see cref="ExecutionPolicy.RunInMerge"/> (stack + refresh duration on the existing instance),
    /// and <see cref="ExecutionPolicy.RunInSequence"/> (queue behind the active instance, promoted on
    /// expiry). Custom Executions (calculation classes) remain stubbed (see TODO in Execute).
    /// </remarks>
    public sealed class GameplayEffectsSystem
    {
        private readonly IUgasRuntime _runtime;
        private readonly List<ActiveGameplayEffect> _active = new List<ActiveGameplayEffect>();
        private readonly Stack<ActiveGameplayEffect> _pool = new Stack<ActiveGameplayEffect>();
        // RunInSequence: instances queued behind the active one, promoted to active on its expiry.
        private readonly List<ActiveGameplayEffect> _pending = new List<ActiveGameplayEffect>();
        private int _nextHandle = 1;

        // Float tolerance for period/duration boundaries: a 0.5s duration decremented by 0.1f five times
        // leaves a tiny positive residual, which would otherwise let a HasDuration effect live one period
        // too long (and fire an extra tick). Above float error, below any realistic sub-ms period.
        private const float Epsilon = 1e-4f;

        /// <summary>Raised when an Instant effect executes or a periodic tick fires (effect, level).</summary>
        public event Action<GameplayEffectDefinition, int> OnEffectExecuted;

        /// <summary>
        /// Raised for each of an effect's <c>GameplayCue.*</c> tags (SPEC §12): Execute on an instant /
        /// periodic execution (handle -1), Add when a durational effect activates, Remove when it ends
        /// (handle = the active-effect handle). Carries tags only — never presentation assets.
        /// </summary>
        public event Action<string, CueNotifyType, int> OnCue;

        /// <summary>
        /// Raised for every effect event: applied, executed, expired, removed, merged, queued, rejected.
        /// Each carries its due time on <see cref="Now"/>'s clock.
        /// </summary>
        public event Action<EffectEvent> OnEffectEvent;

        /// <summary>The effects clock: the sum of every <see cref="Tick"/> delta, in tick-time units (§9.2).</summary>
        public double Now { get; private set; }

        // Events are buffered while a public operation mutates state and flushed once the outermost
        // operation has committed, so a subscriber that applies/removes effects never sees (or breaks)
        // a half-done mutation. Operations a subscriber starts during a flush append to the same buffer.
        private readonly List<EffectEvent> _eventBuffer = new List<EffectEvent>();
        private int _opDepth;
        private bool _flushing;

        private void Emit(EffectEventKind kind, GameplayEffectDefinition effect, int handle, double dueTime) =>
            _eventBuffer.Add(new EffectEvent(kind, effect != null ? effect.EffectName : null, handle, dueTime));

        private void BeginOp() => _opDepth++;

        private void EndOp()
        {
            if (--_opDepth > 0 || _flushing) return;
            _flushing = true;
            try
            {
                for (int i = 0; i < _eventBuffer.Count; i++) OnEffectEvent?.Invoke(_eventBuffer[i]);
            }
            finally
            {
                _eventBuffer.Clear();
                _flushing = false;
            }
        }

        /// <summary>Records an application that failed before reaching the system (e.g. a tag gate).</summary>
        public void NotifyRejected(GameplayEffectDefinition effect)
        {
            BeginOp();
            try { Emit(EffectEventKind.Rejected, effect, 0, Now); }
            finally { EndOp(); }
        }

        public GameplayEffectsSystem(IUgasRuntime runtime)
        {
            _runtime = runtime ?? throw new ArgumentNullException(nameof(runtime));
        }

        public IReadOnlyList<ActiveGameplayEffect> ActiveEffects => _active;

        /// <summary>
        /// Applies an effect. Instant effects mutate base values and return null; HasDuration /
        /// Infinite effects are tracked and the live (pooled) record is returned. Returns null when an
        /// <see cref="OnEffectEvent"/> subscriber removed the new instance before this call returned.
        /// </summary>
        public ActiveGameplayEffect ApplyEffect(GameplayEffectDefinition effect, int level = 1, int instigatorId = -1, IUgasRuntime source = null,
            IReadOnlyDictionary<string, float> setByCaller = null)
        {
            if (effect == null) throw new ArgumentNullException(nameof(effect));
            ActiveGameplayEffect result;
            int handle;
            BeginOp();
            try
            {
                result = ApplyEffectCore(effect, level, instigatorId, source, setByCaller);
                handle = result != null ? result.Handle : 0;
            }
            finally { EndOp(); }
            // A subscriber may have removed the instance during the flush; its pooled record may now be another effect's.
            if (result != null && (result.Handle != handle || (!_active.Contains(result) && !_pending.Contains(result)))) return null;
            return result;
        }

        private ActiveGameplayEffect ApplyEffectCore(GameplayEffectDefinition effect, int level, int instigatorId,
            IUgasRuntime source, IReadOnlyDictionary<string, float> setByCaller)
        {
            if (effect.DurationPolicy == DurationPolicy.Instant)
            {
                Execute(effect, level, source, setByCaller);
                Emit(EffectEventKind.Applied, effect, 0, Now);
                return null;
            }

            // Execution policy (§9.6) governs how re-applying an already-active effect combines.
            var existing = FindActive(effect);
            if (existing != null)
            {
                switch (effect.ExecutionPolicy)
                {
                    case ExecutionPolicy.RunInMerge:
                        // Fold into the existing instance: add a stack and refresh its duration + source + caller data.
                        existing.Stacks++;
                        Emit(EffectEventKind.Merged, effect, existing.Handle, Now);
                        existing.Source = source;
                        existing.SetByCaller = setByCaller;
                        if (existing.HasDuration)
                            existing.RemainingDuration = _runtime.ResolveMagnitude(effect.Duration, level, source, setByCaller);
                        if (existing.IsPeriodic && effect.Period.ExecuteOnApplication)
                        {
                            Emit(EffectEventKind.Executed, effect, existing.Handle, Now);
                            Execute(effect, level, source, setByCaller);
                            existing.ExecutionCount++;
                        }
                        _runtime.RecalculateAttributes();
                        return existing;

                    case ExecutionPolicy.RunInSequence:
                        // Queue behind the active instance; promoted when it ends (see RemoveAt).
                        var queued = NewRecord(effect, level, instigatorId, source, setByCaller);
                        _pending.Add(queued);
                        Emit(EffectEventKind.Queued, effect, queued.Handle, Now);
                        return queued;

                    // RunInParallel: fall through and add an independent instance.
                }
            }

            return ActivateNew(effect, level, instigatorId, source, setByCaller);
        }

        private ActiveGameplayEffect FindActive(GameplayEffectDefinition effect)
        {
            for (int i = 0; i < _active.Count; i++)
                if (_active[i].Definition == effect) return _active[i];
            return null;
        }

        // Builds a pooled record without adding it to the active set.
        private ActiveGameplayEffect NewRecord(GameplayEffectDefinition effect, int level, int instigatorId, IUgasRuntime source,
            IReadOnlyDictionary<string, float> setByCaller = null)
        {
            var a = Rent();
            a.Handle = _nextHandle++;
            a.Definition = effect;
            a.Level = level;
            a.InstigatorId = instigatorId;
            a.Source = source;
            a.SetByCaller = setByCaller;
            if (effect.DurationPolicy == DurationPolicy.HasDuration)
            {
                a.HasDuration = true;
                a.RemainingDuration = _runtime.ResolveMagnitude(effect.Duration, level, source, setByCaller);
            }
            else
            {
                a.HasDuration = false;
                a.RemainingDuration = -1f;
            }
            return a;
        }

        // Adds a record to the active set: grants tags, fires an apply-time periodic tick, recalculates.
        private ActiveGameplayEffect ActivateNew(GameplayEffectDefinition effect, int level, int instigatorId, IUgasRuntime source,
            IReadOnlyDictionary<string, float> setByCaller = null)
        {
            var active = NewRecord(effect, level, instigatorId, source, setByCaller);
            _active.Add(active);
            Emit(EffectEventKind.Applied, effect, active.Handle, Now);

            var granted = effect.GrantedTags;
            for (int i = 0; i < granted.Count; i++) _runtime.GrantTag(granted[i]);

            if (active.IsPeriodic && effect.Period.ExecuteOnApplication)
            {
                Emit(EffectEventKind.Executed, effect, active.Handle, Now);
                Execute(effect, level, source, setByCaller);
                active.ExecutionCount++;
            }

            // §12: a durational effect starts its looping cues on activation.
            var addCues = effect.GameplayCues;
            for (int i = 0; i < addCues.Count; i++) OnCue?.Invoke(addCues[i], CueNotifyType.Add, active.Handle);

            _runtime.RecalculateAttributes();
            return active;
        }

        /// <summary>Removes an active effect by handle. Returns true if one was removed.</summary>
        public bool RemoveEffect(int handle)
        {
            BeginOp();
            try { return RemoveEffectCore(handle); }
            finally { EndOp(); }
        }

        private bool RemoveEffectCore(int handle)
        {
            int idx = _active.FindIndex(a => a.Handle == handle);
            if (idx >= 0)
            {
                Emit(EffectEventKind.Removed, _active[idx].Definition, handle, Now);
                RemoveAt(idx, Now);
                return true;
            }

            // May be a queued (RunInSequence) instance that has not activated yet.
            int p = _pending.FindIndex(a => a.Handle == handle);
            if (p >= 0)
            {
                Emit(EffectEventKind.Removed, _pending[p].Definition, handle, Now);
                Return(_pending[p]);
                _pending.RemoveAt(p);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Re-applies a persisted active effect (SPEC §14.4 step 2) with resumed timers: the record is
        /// added with its saved RemainingDuration / PeriodElapsed / ExecutionCount / Stacks and its tags
        /// re-granted, then attributes recompute. It does NOT fire ExecuteOnApplication or re-execute the
        /// current period (§14.3.3 rule 2) — the effect resumes exactly where it was captured.
        /// </summary>
        public void RestoreActive(GameplayEffectDefinition effect, int level, bool hasDuration,
            float remainingDuration, float periodElapsed, int executionCount, int stacks,
            IUgasRuntime source = null, int instigatorId = -1, IReadOnlyDictionary<string, float> setByCaller = null)
        {
            if (effect == null) return;
            BeginOp();
            try { RestoreActiveCore(effect, level, hasDuration, remainingDuration, periodElapsed, executionCount, stacks, source, instigatorId, setByCaller); }
            finally { EndOp(); }
        }

        private void RestoreActiveCore(GameplayEffectDefinition effect, int level, bool hasDuration,
            float remainingDuration, float periodElapsed, int executionCount, int stacks,
            IUgasRuntime source, int instigatorId, IReadOnlyDictionary<string, float> setByCaller)
        {
            var a = Rent();
            a.Handle = _nextHandle++;
            a.Definition = effect;
            a.Level = level;
            a.HasDuration = hasDuration;
            a.RemainingDuration = hasDuration ? remainingDuration : -1f;
            a.PeriodElapsed = periodElapsed;
            a.ExecutionCount = executionCount;
            a.Stacks = stacks < 1 ? 1 : stacks;
            a.Source = source;          // rebind instigator/source so §9.4.2 source-scaled magnitudes re-derive correctly (§14.3.2)
            a.InstigatorId = instigatorId;
            a.SetByCaller = setByCaller; // rebind per-application SetByCaller magnitudes (§9.4.2)
            _active.Add(a);

            var granted = effect.GrantedTags;
            for (int i = 0; i < granted.Count; i++) _runtime.GrantTag(granted[i]);

            _runtime.RecalculateAttributes();
        }

        /// <summary>
        /// Advances all active effects by <paramref name="deltaSeconds"/>: ticks periodic executions
        /// and expires HasDuration effects whose remaining duration reaches zero.
        /// </summary>
        public void Tick(float deltaSeconds)
        {
            BeginOp();
            try
            {
                double tickStart = Now;
                Now = tickStart + deltaSeconds;
                // Iterate backwards so expiry-driven removals are index-safe and allocation-free.
                for (int i = _active.Count - 1; i >= 0; i--)
                {
                    // An OnEffectExecuted subscriber may have removed effects; stay in range.
                    if (i >= _active.Count) continue;
                    Advance(i, tickStart);
                }
            }
            finally { EndOp(); }
        }

        // Advances the active effect at index i from time `from` to Now.
        private void Advance(int i, double from)
        {
            var active = _active[i];
            float delta = (float)(Now - from);

            if (active.IsPeriodic)
            {
                // Due time of the next execution, on the clock: the schedule runs from activation.
                float period = active.Definition.Period.Period;
                double nextDue = from + (period - active.PeriodElapsed);
                active.PeriodElapsed += delta;
                var def = active.Definition;
                int handle = active.Handle;
                while (period > 0f && active.PeriodElapsed >= period - Epsilon)
                {
                    active.PeriodElapsed -= period;
                    // Buffer the event first: an OnEffectExecuted subscriber may remove (and pool) this record.
                    Emit(EffectEventKind.Executed, def, handle, nextDue);
                    Execute(def, active.Level, active.Source, active.SetByCaller);
                    if (active.Handle != handle) return; // removed during its own execution: stop advancing it
                    active.ExecutionCount++;
                    nextDue += period;
                }
            }

            if (active.HasDuration)
            {
                double expiresAt = from + active.RemainingDuration;
                active.RemainingDuration -= delta;
                if (active.RemainingDuration <= Epsilon)
                {
                    Emit(EffectEventKind.Expired, active.Definition, active.Handle, expiresAt);
                    RemoveAt(i, expiresAt);
                }
            }
        }

        private void RemoveAt(int idx, double at)
        {
            var active = _active[idx];
            _active.RemoveAt(idx);

            var endedDef = active.Definition;
            int endedHandle = active.Handle;
            var granted = endedDef.GrantedTags;
            for (int i = 0; i < granted.Count; i++) _runtime.RemoveGrantedTag(granted[i]);

            // §12: stop the effect's looping cues as it ends (handle captured before the record is pooled).
            var removeCues = endedDef.GameplayCues;
            for (int i = 0; i < removeCues.Count; i++) OnCue?.Invoke(removeCues[i], CueNotifyType.Remove, endedHandle);

            Return(active);

            // RunInSequence: promote the next queued instance of this definition, if any.
            if (endedDef.ExecutionPolicy == ExecutionPolicy.RunInSequence)
            {
                int p = _pending.FindIndex(e => e.Definition == endedDef);
                if (p >= 0)
                {
                    var next = _pending[p];
                    _pending.RemoveAt(p);
                    _active.Add(next);
                    // Its timers start at the next Tick (from Now), so that is its reported activation time,
                    // even when the predecessor expired earlier within this tick. An activation-anchored
                    // schedule is left to the Tick rewrite.
                    Emit(EffectEventKind.Applied, endedDef, next.Handle, Now);
                    for (int i = 0; i < granted.Count; i++) _runtime.GrantTag(granted[i]);
                    if (next.IsPeriodic && endedDef.Period.ExecuteOnApplication)
                    {
                        Emit(EffectEventKind.Executed, endedDef, next.Handle, Now);
                        Execute(endedDef, next.Level, next.Source);
                        next.ExecutionCount++;
                    }
                }
            }

            _runtime.RecalculateAttributes();
        }

        // Applies an Instant effect's modifiers to base values, then fires side effects. Source-scaled
        // magnitudes (§9.4.2) resolve against the source/instigator when one is supplied.
        private void Execute(GameplayEffectDefinition effect, int level, IUgasRuntime source,
            IReadOnlyDictionary<string, float> setByCaller = null)
        {
            var mods = effect.Modifiers;
            for (int i = 0; i < mods.Count; i++)
            {
                var mod = mods[i];
                float magnitude = _runtime.ResolveMagnitude(mod.Magnitude, level, source, setByCaller);
                switch (mod.Operation)
                {
                    case ModifierOp.Add:
                    case ModifierOp.AddPost:
                        _runtime.AddToBaseValue(mod.Attribute, magnitude);
                        break;
                    case ModifierOp.Override:
                        _runtime.SetBaseValue(mod.Attribute, magnitude);
                        break;
                    case ModifierOp.Multiply:
                        // §5.2/§5.3: an *Instant* Multiply scales the Base Value by (1 + magnitude) — the
                        // same signed-bonus convention as the Current-Value pipeline (e.g. +1.0 doubles,
                        // -0.25 removes 25%). Previously an unhandled no-op. A DURATIONAL effect's Multiply
                        // is a Current-Value modifier (aggregated in RecalculateAttributes); it is NOT written
                        // to the base, including on the periodic ticks of a periodic durational effect (which
                        // execute only Add/AddPost/Override to the base) — otherwise it would double-count
                        // against its own current-value modifier and compound each tick.
                        if (effect.DurationPolicy == DurationPolicy.Instant)
                            _runtime.MultiplyBaseValue(mod.Attribute, magnitude);
                        break;
                }
            }

            // §9.6: run the effect's custom execution calculation, if any, with source/target + a
            // deterministic RNG stream, so stateful/branching math (mitigation, random rolls) applies.
            if (effect.HasExecution && _runtime is UgasController target)
            {
                var calc = target.ResolveExecution(effect.ExecutionClass);
                calc?.Execute(new ExecutionContext { Source = source, Target = target, Level = level, Rng = target.NextExecutionRandom(), SetByCaller = setByCaller });
            }

            _runtime.RecalculateAttributes();
            OnEffectExecuted?.Invoke(effect, level);

            // §12: an instant execution or a periodic tick fires burst cues.
            var cues = effect.GameplayCues;
            for (int i = 0; i < cues.Count; i++) OnCue?.Invoke(cues[i], CueNotifyType.Execute, -1);
        }

        private ActiveGameplayEffect Rent()
        {
            var e = _pool.Count > 0 ? _pool.Pop() : new ActiveGameplayEffect();
            e.Reset();
            return e;
        }

        private void Return(ActiveGameplayEffect e)
        {
            e.Reset();
            _pool.Push(e);
        }
    }
}
