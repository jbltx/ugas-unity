using System;
using System.Collections.Generic;
using Jbltx.Ugas.Runtime;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Jbltx.Ugas.Tests.Editor.Conformance
{
    internal enum StepMode
    {
        /// <summary>One Tick per gap between named instants (every at, remove_at, until, duration).</summary>
        Landing,
        /// <summary>Ticks of 0.1, the last one of each gap shortened to land on the named instant.</summary>
        Fixed,
        /// <summary>Stops only where something happens or is observed; `until` instants are jumped over.</summary>
        Jump,
    }

    /// <summary>
    /// Replays a scenario on a real <see cref="UgasController"/> and records one observation per
    /// <c>expect</c> entry. The driver only stops the clock at instants the scenario names, applies and
    /// removes through the controller, and reads state and the effect event stream. It never computes
    /// a schedule, an ordering or a value itself.
    /// </summary>
    internal static class ScenarioDriver
    {
        private const double TimeEps = 1e-9;

        public static List<object> Run(Scenario s, World world, StepMode mode)
        {
            var observations = new object[s.Expect.Count];
            var events = new List<EffectEvent>();
            var go = new GameObject("UGAS Conformance " + s.Id);
            try
            {
                var gc = go.AddComponent<UgasController>();
                gc.Effects.OnEffectEvent += e => events.Add(e);

                // t = 0: owned tags (the controller's own config path), Base Value overrides, startup effects.
                gc.Bootstrap(world.Config);
                foreach (var kv in world.BaseValues) gc.SetBaseValue(kv.Key, kv.Value);
                gc.RecalculateAttributes();
                foreach (var name in world.StartupEffects) gc.ApplyEffect(Effect(world, s, name));

                var handles = new Dictionary<int, int?>();
                double now = 0;
                foreach (double t in Stops(s, mode))
                {
                    Advance(gc, ref now, t, mode);

                    // Applications in timeline order, then explicit removals in timeline order (§9.3 rule 6).
                    foreach (var entry in s.Timeline)
                    {
                        if (!Same(entry.At, t)) continue;
                        Observe(s, gc, observations, x => Is(x, "before", entry.Id));
                        int first = events.Count;
                        var instance = gc.ApplyEffect(Effect(world, s, entry.Apply));
                        handles[entry.Index] = instance != null ? instance.Handle : (int?)null;
                        RecordOutcome(s, observations, entry, events, first);
                        Observe(s, gc, observations, x => Is(x, "after", entry.Id));
                    }
                    foreach (var entry in s.Timeline)
                    {
                        if (entry.RemoveAt is double r && Same(r, t) && handles.TryGetValue(entry.Index, out var h) && h.HasValue)
                            gc.RemoveEffect(h.Value);
                    }

                    // Every application and removal of this instant is made: let the runtime run what is due at it.
                    gc.Effects.CloseInstant();
                    Observe(s, gc, observations, x => (string)x["check"] == "state" && x.TryGetValue("at", out var at) && Same(Scenario.Num(at), t));
                    for (int i = 0; i < s.Expect.Count; i++)
                    {
                        var x = s.Expect[i];
                        if ((string)x["check"] == "affordable" && Same(Scenario.Num(x["at"]), t))
                            observations[i] = new Dictionary<string, object> { ["affordable"] = gc.CanAfford(Effect(world, s, (string)x["cost"])) };
                    }
                }

                for (int i = 0; i < s.Expect.Count; i++)
                {
                    var x = s.Expect[i];
                    switch ((string)x["check"])
                    {
                        case "executions":
                            observations[i] = ObserveExecutions(x, events);
                            break;
                        case "events":
                            observations[i] = ObserveEvents(x, events);
                            break;
                        // `affordable` is observed at its instant through UgasController.CanAfford (§8.3).
                    }
                }
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
            return new List<object>(observations);
        }

        private static Jbltx.Ugas.Definitions.GameplayEffectDefinition Effect(World world, Scenario s, string name)
        {
            if (!world.Effects.TryGetValue(name, out var def))
                throw new InvalidOperationException($"{s.Id}: no effect named '{name}'");
            return def;
        }

        // Every instant the scenario names, in order. Jump skips instants named only by `until`.
        private static List<double> Stops(Scenario s, StepMode mode)
        {
            var set = new SortedSet<double> { 0, s.Duration };
            foreach (var e in s.Timeline)
            {
                set.Add(e.At);
                if (e.RemoveAt is double r) set.Add(r);
            }
            foreach (var x in s.Expect)
            {
                if (x.TryGetValue("at", out var at)) set.Add(Scenario.Num(at));
                if (mode != StepMode.Jump && x.TryGetValue("until", out var u)) set.Add(Scenario.Num(u));
            }
            var stops = new List<double>();
            foreach (double t in set)
                if (stops.Count == 0 || !Same(stops[stops.Count - 1], t)) stops.Add(t);
            return stops;
        }

        private static void Advance(UgasController gc, ref double now, double target, StepMode mode)
        {
            while (target - now > TimeEps)
            {
                double dt = target - now;
                if (mode == StepMode.Fixed && dt > 0.1 + TimeEps) dt = 0.1;
                gc.Tick((float)dt);
                now += dt;
            }
            now = target;
        }

        private static bool Same(double a, double b) => Math.Abs(a - b) <= TimeEps;

        private static bool Is(Dictionary<string, object> x, string key, string id) =>
            id != null && (string)x["check"] == "state" && x.TryGetValue(key, out var v) && (string)v == id;

        private static void Observe(Scenario s, UgasController gc, object[] observations, Func<Dictionary<string, object>, bool> match)
        {
            for (int i = 0; i < s.Expect.Count; i++)
                if (match(s.Expect[i])) observations[i] = ObserveState(gc, s.Expect[i]);
        }

        private static Dictionary<string, object> ObserveState(UgasController gc, Dictionary<string, object> x)
        {
            var o = new Dictionary<string, object>();
            if (x.TryGetValue("current", out var cur)) o["current"] = Values(cur, n => gc.FindAttribute(n) != null ? (object)(double)gc.GetCurrentValue(n) : null);
            if (x.TryGetValue("base", out var bas)) o["base"] = Values(bas, n => gc.FindAttribute(n) != null ? (object)(double)gc.GetBaseValue(n) : null);
            if (x.TryGetValue("tags", out var tags)) o["tags"] = Values(tags, n => gc.OwnedTags.GetTagCount(n));
            if (x.TryGetValue("all_tags", out var all)) o["all_tags"] = Values(all, n => gc.OwnedTags.GetAllTagCount(n));
            return o;
        }

        private static Dictionary<string, object> Values(object names, Func<string, object> read)
        {
            var d = new Dictionary<string, object>();
            foreach (var kv in (Dictionary<string, object>)names) d[kv.Key] = read(kv.Key);
            return d;
        }

        // The outcome of one application is the first apply-class event that application raised.
        private static void RecordOutcome(Scenario s, object[] observations, TimelineEntry entry, List<EffectEvent> events, int first)
        {
            if (entry.Id == null) return;
            string outcome = null;
            for (int i = first; i < events.Count && outcome == null; i++)
            {
                switch (events[i].Kind)
                {
                    case EffectEventKind.Applied: outcome = "applied"; break;
                    case EffectEventKind.Merged: outcome = "merged"; break;
                    case EffectEventKind.Queued: outcome = "queued"; break;
                    case EffectEventKind.Rejected: outcome = "rejected"; break;
                }
            }
            for (int i = 0; i < s.Expect.Count; i++)
            {
                var x = s.Expect[i];
                if ((string)x["check"] == "application" && (string)x["id"] == entry.Id)
                    observations[i] = new Dictionary<string, object> { ["outcome"] = outcome };
            }
        }

        private static Dictionary<string, object> ObserveExecutions(Dictionary<string, object> x, List<EffectEvent> events)
        {
            string effect = (string)x["effect"];
            double until = x.TryGetValue("until", out var u) ? Scenario.Num(u) : double.PositiveInfinity;
            int count = 0;
            foreach (var e in events)
                if (e.Kind == EffectEventKind.Executed && e.EffectName == effect && e.DueTime <= until + 1e-6) count++;
            return new Dictionary<string, object> { ["count"] = count };
        }

        private static Dictionary<string, object> ObserveEvents(Dictionary<string, object> x, List<EffectEvent> events)
        {
            string effect = (string)x["effect"];
            var seq = new List<object>();
            foreach (var e in events)
            {
                if (e.EffectName != effect) continue;
                seq.Add(new Dictionary<string, object> { ["event"] = e.Kind.ToString().ToLowerInvariant(), ["at"] = e.DueTime });
            }
            return new Dictionary<string, object> { ["sequence"] = seq };
        }
    }
}
