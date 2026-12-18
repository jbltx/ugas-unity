using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Runtime;
using Jbltx.Ugas.Spatial;

namespace Jbltx.Ugas.Abilities
{
    /// <summary>
    /// Applies an effect to a single acquired target (SPEC §10.3, the "spatial / WaitForTarget" family):
    /// the payload of a directed verb like a shot, a bolt, or a single-target debuff. Acquires the
    /// <b>nearest</b> controller within <c>MaxRange</c> of the instigator that matches the tag filter
    /// (e.g. <c>RequireTag: Faction.Hostile</c>), then applies the effect with the instigator as source.
    /// </summary>
    /// <remarks>
    /// This is the engine-agnostic reference model: auto-acquire the nearest matching target via a §17.2
    /// query. A title with real hit resolution (raycast / projectile) supplies the target through an
    /// <c>ExecCalc_HitResolution</c> seam instead; here the nearest-in-range query keeps the verb
    /// deterministically verifiable. Tag matching is by name (sound across registries, §7). Completes on
    /// its first evaluation whether or not a target was found, so the ability never hangs.
    /// </remarks>
    public sealed class ApplyEffectToTargetTask : AbilityTaskBase
    {
        private readonly UgasController _instigator;
        private readonly ISpatialQueryProvider _provider;
        private readonly GameplayEffectDefinition _effect;
        private readonly float _range;
        private readonly string _requireTag;
        private readonly string _ignoreTag;
        private readonly int _level;

        public override string Type => "ApplyEffectToTarget";

        /// <summary>The controller hit by the most recent execution, or null if none matched (for inspection/tests).</summary>
        public UgasController LastTarget { get; private set; }

        public ApplyEffectToTargetTask(
            UgasController instigator, ISpatialQueryProvider provider, GameplayEffectDefinition effect,
            float range, string requireTag, string ignoreTag, int level, float tickInterval = 0f, int priority = 0)
            : base(tickInterval, priority)
        {
            _instigator = instigator;
            _provider = provider;
            _effect = effect;
            _range = range;
            _requireTag = requireTag;
            _ignoreTag = ignoreTag;
            _level = level;
        }

        protected override void OnActivate()
        {
            if (_instigator != null && _provider != null && _effect != null && _range > 0f)
            {
                var filter = new SpatialFilter { MaxResults = 1 }; // the single nearest match (§17.2 ordering)
                if (!string.IsNullOrEmpty(_requireTag)) filter.RequireTags = new[] { _requireTag };
                if (!string.IsNullOrEmpty(_ignoreTag)) filter.ExcludeTags = new[] { _ignoreTag };

                var hits = _provider.OverlapSphere(_instigator.transform.position, _range, filter);
                if (hits.Count > 0)
                {
                    LastTarget = hits[0];
                    LastTarget.ApplyEffect(_effect, _level, _instigator); // instigator is the source (§9.4.2)
                }
            }

            Complete();
        }
    }

    /// <summary>
    /// Latent task that pauses the ability until the owner's tag state meets a condition (SPEC §10.8
    /// <c>WaitTagAdded</c> / <c>WaitTagRemoved</c>). Completes during its activation if the condition already
    /// holds; otherwise right after the effect event that meets it, before the next event (§10.7 rule 9).
    /// A tag changed outside an effect event (a loose tag) is seen on the owner's next update.
    /// </summary>
    public abstract class WaitTagTaskBase : AbilityTaskBase
    {
        private readonly UgasController _owner;
        private readonly string _tagName;
        private int _waitId;

        protected WaitTagTaskBase(UgasController owner, string tagName, float tickInterval, int priority)
            : base(tickInterval, priority)
        {
            _owner = owner;
            _tagName = tagName;
        }

        /// <summary>True when the owner's tags meet the wait's condition.</summary>
        protected abstract bool Met(bool ownerHasTag);

        private bool ConditionMet()
        {
            // No owner or no tag to wait on → nothing to wait for; don't hang the ability.
            if (_owner == null || string.IsNullOrEmpty(_tagName)) return true;
            return Met(_owner.OwnedTags != null && _owner.OwnedTags.HasTag(_tagName));
        }

        protected override void OnActivate()
        {
            if (ConditionMet()) { Complete(); return; }
            _waitId = _owner.Effects.ScheduleCondition(ConditionMet, () => { _waitId = 0; Complete(); });
        }

        protected override void OnCancel() => Release();

        protected override void OnTick(float step)
        {
            if (!ConditionMet()) return;
            Release();
            Complete();
        }

        private void Release()
        {
            if (_waitId != 0) _owner.Effects.CancelWait(_waitId);
            _waitId = 0;
        }
    }

    /// <summary>Waits until the owner has <c>Tag</c> (SPEC §10.8 <c>WaitTagAdded</c>), e.g. "resume once <c>State.Reloaded</c> appears".</summary>
    public sealed class WaitTagAddedTask : WaitTagTaskBase
    {
        public override string Type => "WaitTagAdded";

        public WaitTagAddedTask(UgasController owner, string tagName, float tickInterval = 0f, int priority = 0)
            : base(owner, tagName, tickInterval, priority) { }

        protected override bool Met(bool ownerHasTag) => ownerHasTag;
    }

    /// <summary>Waits until the owner no longer has <c>Tag</c> (SPEC §10.8 <c>WaitTagRemoved</c>).</summary>
    public sealed class WaitTagRemovedTask : WaitTagTaskBase
    {
        public override string Type => "WaitTagRemoved";

        public WaitTagRemovedTask(UgasController owner, string tagName, float tickInterval = 0f, int priority = 0)
            : base(owner, tagName, tickInterval, priority) { }

        protected override bool Met(bool ownerHasTag) => !ownerHasTag;
    }

    /// <summary>
    /// Latent input task (SPEC §10.3 Input-Based / WaitInputRelease): pauses the ability until the
    /// triggering input action is released — the "hold to aim / charge, release to fire" shape. Polls the
    /// owner's <see cref="Jbltx.Ugas.Input.IInputStateSource"/> (auto-wired by the input system), completing
    /// once the action is no longer held. If no input state is attached (an unwired eval-sim) or no action
    /// is named, it completes immediately rather than hanging the ability.
    /// </summary>
    public sealed class WaitInputReleaseTask : AbilityTaskBase
    {
        private readonly UgasController _owner;
        private readonly string _action;

        public override string Type => "WaitInputRelease";

        public WaitInputReleaseTask(UgasController owner, string action, float tickInterval = 0f, int priority = 0)
            : base(tickInterval, priority)
        {
            _owner = owner;
            _action = action;
        }

        protected override void OnTick(float step)
        {
            var input = _owner != null ? _owner.InputState : null;
            if (input == null || string.IsNullOrEmpty(_action)) { Complete(); return; } // unwired → don't hang
            if (!input.IsActionHeld(_action)) Complete(); // released
        }
    }
}
