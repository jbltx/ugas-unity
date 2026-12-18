using System;
using System.Collections.Generic;

namespace Jbltx.Ugas.Runtime
{
    // Ability-task waits (SPEC §10.7 rules 7 to 9) share the effects timeline, so an update processes
    // waits, periodic executions and expiries in one due-time order whatever its step.
    public sealed partial class GameplayEffectsSystem
    {
        private sealed class Wait
        {
            public int Seq;
            public double Due;    // +Infinity for a condition wait
            public double Scale;  // the wait's duration: its same-instant tolerance (§9.3 rule 7)
            public Func<bool> Condition;
            public Action OnDone;
        }

        // In the order they began waiting (ascending Seq).
        private readonly List<Wait> _waits = new List<Wait>();
        private int _nextWaitSeq = 1;
        // Condition waits met by an event, captured at that event and completed in capture order (rule 9).
        // One list per event being handled: a completion's own event completes its waits before returning.
        private readonly List<List<Wait>> _metWaits = new List<List<Wait>>();
        private int _conditionHold;
        // Set while a timed wait's continuation runs: a nested CloseInstant / Tick(0) leaves the instant to it.
        private int _waitDepth;

        /// <summary>True while a timed wait's continuation runs; the current instant cannot be closed then (§10.7 rule 8).</summary>
        public bool InWaitContinuation => _waitDepth > 0;

        /// <summary>
        /// Schedules <paramref name="onDue"/> at <see cref="Now"/> + <paramref name="duration"/> (§10.7 rule 7).
        /// It runs in the instant of its due time, after that instant's outside calls and before its periodic
        /// executions and expiries; waits due together run in the order they were scheduled (rule 8).
        /// Returns an id for <see cref="CancelWait"/>.
        /// </summary>
        internal int ScheduleWait(double duration, Action onDue)
        {
            var w = new Wait { Seq = _nextWaitSeq++, Due = Now + duration, Scale = duration, OnDone = onDue };
            _waits.Add(w);
            return w.Seq;
        }

        /// <summary>
        /// Registers a wait that completes right after the first event (an application, execution, expiry or
        /// removal) after which <paramref name="condition"/> holds (§10.7 rule 9). The caller checks it first.
        /// </summary>
        internal int ScheduleCondition(Func<bool> condition, Action onMet)
        {
            var w = new Wait { Seq = _nextWaitSeq++, Due = double.PositiveInfinity, Condition = condition, OnDone = onMet };
            _waits.Add(w);
            return w.Seq;
        }

        internal void CancelWait(int id)
        {
            for (int i = 0; i < _waits.Count; i++)
                if (_waits[i].Seq == id) { _waits.RemoveAt(i); return; }
            foreach (var met in _metWaits)
                for (int i = 0; i < met.Count; i++)
                    if (met[i].Seq == id) { met.RemoveAt(i); return; }
        }

        // A commit that may still roll back (§8.4): its events cannot complete condition waits until it is kept.
        internal void HoldConditions() => _conditionHold++;
        internal void ReleaseConditions(bool check)
        {
            if (--_conditionHold == 0 && check) AfterEvent();
        }

        private static bool WaitInInstant(Wait w, double at, double target)
        {
            if (double.IsInfinity(w.Due)) return false;
            double tol = 1e-9 * w.Scale + 1e-15 * Math.Max(1.0, Math.Abs(at));
            return w.Due <= at + tol
                && (double.IsPositiveInfinity(target) || w.Due + 1e-9 * w.Scale + 1e-15 * Math.Max(1.0, Math.Abs(target)) < target);
        }

        private bool AnyWaitDueAt(double t)
        {
            for (int i = 0; i < _waits.Count; i++) if (WaitInInstant(_waits[i], t, double.PositiveInfinity)) return true;
            return false;
        }

        private void EarliestWait(double target, ref double due)
        {
            for (int i = 0; i < _waits.Count; i++)
            {
                var w = _waits[i];
                if (double.IsInfinity(w.Due)) continue;
                if (w.Due < due && w.Due + 1e-9 * w.Scale + 1e-15 * Math.Max(1.0, Math.Abs(target)) < target) due = w.Due;
            }
        }

        // Rule 8: every wait due in the instant, in the order it began waiting, each followed at once by what it
        // leads to (its callback). Rescans after each: a callback may schedule or cancel waits.
        private void RunDueWaits(double t, double target)
        {
            while (true)
            {
                Wait next = null;
                for (int i = 0; i < _waits.Count; i++)
                    if (WaitInInstant(_waits[i], t, target)) { next = _waits[i]; break; }
                if (next == null) return;
                _waits.Remove(next);
                _waitDepth++;
                try { next.OnDone(); }
                finally { _waitDepth--; }
                AfterEvent();
            }
        }

        // Rule 9: called after each event. Captures every condition wait met right now (in the order they began
        // waiting), so a later event that undoes the condition cannot lose it, then completes the captured waits
        // in capture order. An event a completion causes is handled the same way, inside that completion: the
        // waits it meets complete right after it, before the completion goes on to its next event.
        private void AfterEvent()
        {
            if (_conditionHold > 0) return; // inside a commit that may still roll back: checked once it is kept
            List<Wait> met = null;
            for (int i = 0; i < _waits.Count; i++)
            {
                var w = _waits[i];
                if (w.Condition == null || !w.Condition()) continue;
                _waits.RemoveAt(i--);
                (met ??= new List<Wait>()).Add(w);
            }
            if (met == null) return;
            _metWaits.Add(met);
            System.Runtime.ExceptionServices.ExceptionDispatchInfo first = null;
            try
            {
                while (met.Count > 0)
                {
                    var w = met[0];
                    met.RemoveAt(0);
                    try { w.OnDone(); }
                    catch (Exception e) { first ??= System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(e); }
                }
            }
            finally { _metWaits.Remove(met); }
            first?.Throw();
        }

        /// <summary>Checks the condition waits now: for state changed outside an effect event (loose tags).</summary>
        internal void CheckConditionWaits() => AfterEvent();
    }
}
