using System;
using System.Collections.Generic;
using Jbltx.Ugas.Abilities;
using Jbltx.Ugas.Persistence;
using Jbltx.Ugas.Runtime;
using Jbltx.Ugas.Scene;
using Jbltx.Ugas.Spatial;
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

        /// <summary>One live controller of the run and the effect events it raised.</summary>
        private sealed class Live
        {
            public string Id;
            public UgasController Gc;
            public readonly List<EffectEvent> Events = new List<EffectEvent>();
        }

        public static List<object> Run(Scenario s, World world, StepMode mode)
        {
            var observations = new object[s.Expect.Count];
            var live = new List<Live>();
            var byId = new Dictionary<string, Live>();
            var objects = new List<GameObject>();
            LoadedScene loaded = null;
            try
            {
                // Engine part: the spatial index of the controllers' anchors (§17.1). Teams use the default team
                // model (§17.2), which every controller has unless a title replaces it. With one controller both are inert.
                var spatial = new SimpleSpatialProvider();
                // The controllers of a scenario can affect one another, so they share one clock (§9.3 rule 4).
                var clock = new UgasWorld();

                // Scene part: the placements are the controllers, loaded by the runtime's SceneLoader (§18.3).
                UgasSpatialWorld spatialWorld = null;
                if (world.Scene != null)
                {
                    spatialWorld = new UgasSpatialWorld(spatial);
                    bool ignore = UnityEngine.TestTools.LogAssert.ignoreFailingMessages;
                    UnityEngine.TestTools.LogAssert.ignoreFailingMessages = true; // a refused scene logs an error
                    // The hook runs before each placement's startup state is applied (§18.3), so its startup
                    // effects' events are observed and the curves and effects they read are registered.
                    void OnCreated(ScenePlacement placement, UgasController gc)
                    {
                        var l = new Live { Id = placement.InstanceId, Gc = gc };
                        clock.Add(gc);
                        gc.Effects.OnEffectEvent += e => l.Events.Add(e);
                        foreach (var effect in world.Effects.Values) gc.RegisterEffect(effect);
                        gc.RegisterCurves(world.Curves);
                        gc.SpatialProvider = spatial;
                        live.Add(l);
                        byId[placement.InstanceId] = l;
                    }
                    try { loaded = SceneLoader.Load(world.Scene, spatialWorld, null, OnCreated); }
                    catch (UgasException) { loaded = null; }
                    finally { UnityEngine.TestTools.LogAssert.ignoreFailingMessages = ignore; }
                    for (int i = 0; i < s.Expect.Count; i++)
                        if ((string)s.Expect[i]["check"] == "scene")
                            observations[i] = new Dictionary<string, object> { ["loaded"] = loaded != null };
                    if (loaded == null) return new List<object>(observations);
                    foreach (string id in world.SceneIds)
                    {
                        var gc = loaded.Instance(id);
                        if (world.SceneAbilities.TryGetValue(id, out var grants))
                            foreach (var grant in grants)
                                if (gc.GetAbility(grant.Key) == null && world.Abilities.TryGetValue(grant.Key, out var ability))
                                    gc.GrantAbility(ability, grant.Value);
                    }
                    // SceneLoader evaluated region membership once at load (§18.3); then only at `evaluate` entries.
                }

                // Controllers are created in declared order, each one completely (§4.3: starting values, owned
                // tags, then its startup effects) before the next, all at t = 0.
                foreach (var spec in world.Controllers)
                {
                    var go = new GameObject("UGAS Conformance " + s.Id + (spec.Id != null ? "/" + spec.Id : ""));
                    objects.Add(go);
                    if (spec.Position is Vector3 position) go.transform.position = position;
                    var gc = go.AddComponent<UgasController>();
                    var l = new Live { Id = spec.Id, Gc = gc };
                    clock.Add(gc);
                    gc.Effects.OnEffectEvent += e => l.Events.Add(e);
                    foreach (var effect in world.Effects.Values) gc.RegisterEffect(effect);
                    gc.RegisterCurves(world.Curves);
                    // A pack entry's `team` replaces the configuration's, as a scene placement's does (§17.2, §18.2).
                    gc.Bootstrap(spec.Config, spec.Team);
                    // GrantedAbilities by name (the config asset holds references, which the importer resolves).
                    foreach (var grant in spec.Abilities)
                    {
                        if (!world.Abilities.TryGetValue(grant.Key, out var ability))
                            throw new InvalidOperationException($"{s.Id}: no ability named '{grant.Key}'");
                        gc.GrantAbility(ability, grant.Value);
                    }
                    if (spec.Position.HasValue)
                    {
                        spatial.Register(gc);
                        gc.SpatialProvider = spatial;
                    }
                    live.Add(l);
                    if (spec.Id != null) byId[spec.Id] = l;
                }

                Live Of(string id) => id == null ? live[0] : byId.TryGetValue(id, out var x) ? x
                    : throw new InvalidOperationException($"{s.Id}: no controller '{id}'");
                Live Observed(Dictionary<string, object> x) => Of(x.TryGetValue("controller", out var c) ? (string)c : null);

                var handles = new Dictionary<int, int?>();
                var saves = new Dictionary<string, GCSnapshot>();
                var activated = new Dictionary<int, GameplayAbility>();
                // The entry whose attempt each ability is running: `cancel_at` cancels that attempt only, so a cancel
                // for an attempt that ended and was followed by another activation is a no-op.
                var attempt = new Dictionary<GameplayAbility, int>();
                double now = 0;
                foreach (double t in Stops(s, mode))
                {
                    Advance(clock, ref now, t, mode);

                    // Timeline entries in file order, applications and activations alike; then explicit removals
                    // and cancellations in timeline order (§9.3 rule 6).
                    foreach (var entry in s.Timeline)
                    {
                        if (!Same(entry.At, t) || entry.IsPersistence) continue;
                        Observe(s, observations, x => Is(x, "before", entry.Id), Observed);
                        var actor = Of(entry.Actor);
                        if (entry.Move != null)
                        {
                            var to = entry.To;
                            actor.Gc.transform.position = new Vector3((float)Scenario.Num(to[0]), (float)Scenario.Num(to[1]), (float)Scenario.Num(to[2]));
                        }
                        else if (entry.Evaluate != null)
                        {
                            if (spatialWorld == null) throw new InvalidOperationException($"{s.Id}: `evaluate` needs a scene");
                            spatialWorld.Tick();
                        }
                        else if (entry.Activate != null)
                        {
                            // The entry's `target` is the activation's target data (§4.5): §8.3 range, §10.8 rule 1.
                            var target = entry.Target != null ? Of(entry.Target).Gc : null;
                            bool ok = actor.Gc.TryActivateAbility(entry.Activate, target);
                            if (ok)
                            {
                                var started = actor.Gc.GetAbility(entry.Activate);
                                activated[entry.Index] = started;
                                attempt[started] = entry.Index;
                            }
                            RecordActivation(s, observations, entry, ok);
                        }
                        else
                        {
                            int first = actor.Events.Count;
                            var source = entry.Source != null ? Of(entry.Source).Gc : null;
                            var instance = source != null
                                ? actor.Gc.ApplyEffect(Effect(world, s, entry.Apply), entry.Level, source)
                                : actor.Gc.ApplyEffect(Effect(world, s, entry.Apply), entry.Level);
                            handles[entry.Index] = instance != null ? instance.Handle : (int?)null;
                            RecordOutcome(s, observations, entry, actor.Events, first);
                        }
                        Observe(s, observations, x => Is(x, "after", entry.Id), Observed);
                    }
                    foreach (var entry in s.Timeline)
                    {
                        if (entry.RemoveAt is double r && Same(r, t) && handles.TryGetValue(entry.Index, out var h) && h.HasValue)
                            Of(entry.Actor).Gc.RemoveEffect(h.Value);
                        if (entry.CancelAt is double c && Same(c, t) && activated.TryGetValue(entry.Index, out var a)
                            && a.State == AbilityState.Active && attempt.TryGetValue(a, out var owner) && owner == entry.Index)
                            a.CancelAbility();
                    }

                    // Every application and removal of this instant is made: let the runtime run what is due at it.
                    clock.CloseInstant();

                    // A save, then a restore or a load, end their instant (§14.2; corpus "Order within one instant",
                    // step 5): they run once everything due at it is processed, in timeline order.
                    foreach (var entry in s.Timeline)
                    {
                        if (!Same(entry.At, t) || !entry.IsPersistence) continue;
                        Observe(s, observations, x => Is(x, "before", entry.Id), Observed);
                        var gc = live[0].Gc;
                        if (entry.Save != null)
                        {
                            var snap = gc.CaptureSnapshot();
                            saves[entry.Save] = snap;
                            var doc = SnapshotDocument.Write(gc, snap);
                            for (int i = 0; i < s.Expect.Count; i++)
                                if ((string)s.Expect[i]["check"] == "saved" && (string)s.Expect[i]["save"] == entry.Save)
                                    observations[i] = new Dictionary<string, object> { ["document"] = doc };
                        }
                        else if (entry.Restore != null)
                        {
                            if (!saves.TryGetValue(entry.Restore, out var snap))
                                throw new InvalidOperationException($"{s.Id}: restore of '{entry.Restore}', which no earlier save wrote");
                            gc.RestoreSnapshot(snap);
                        }
                        else
                        {
                            // The runtime reports a refusal as an exception with no §14.4.1 reason, so none is observed.
                            // Any throw is a refusal here, so one load never aborts the rest of the scenario.
                            var outcome = new Dictionary<string, object> { ["outcome"] = "loaded" };
                            try { gc.RestoreSnapshot(SnapshotDocument.Read(entry.Load, world, gc)); }
                            catch (Exception) { outcome["outcome"] = "refused"; }
                            for (int i = 0; i < s.Expect.Count; i++)
                                if ((string)s.Expect[i]["check"] == "load" && (string)s.Expect[i]["id"] == entry.Id)
                                    observations[i] = outcome;
                        }
                        Observe(s, observations, x => Is(x, "after", entry.Id), Observed);
                    }

                    Observe(s, observations, x => (string)x["check"] == "state" && x.TryGetValue("at", out var at) && Same(Scenario.Num(at), t), Observed);
                    for (int i = 0; i < s.Expect.Count; i++)
                    {
                        var x = s.Expect[i];
                        if (!x.TryGetValue("at", out var at) || !Same(Scenario.Num(at), t)) continue;
                        var gc = Observed(x).Gc;
                        switch ((string)x["check"])
                        {
                            case "affordable":
                                observations[i] = new Dictionary<string, object> { ["affordable"] = gc.CanAfford(Effect(world, s, (string)x["cost"])) };
                                break;
                            case "active":
                                var ability = gc.GetAbility((string)x["ability"]);
                                observations[i] = new Dictionary<string, object> { ["active"] = ability != null && ability.State == AbilityState.Active };
                                break;
                        }
                    }
                }

                for (int i = 0; i < s.Expect.Count; i++)
                {
                    var x = s.Expect[i];
                    switch ((string)x["check"])
                    {
                        case "executions":
                            observations[i] = ObserveExecutions(x, Observed(x).Events);
                            break;
                        case "events":
                            observations[i] = ObserveEvents(x, Observed(x).Events);
                            break;
                        // `affordable` and `active` are observed at their instant.
                    }
                }
            }
            finally
            {
                loaded?.Unload();
                foreach (var go in objects) Object.DestroyImmediate(go);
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
                if (e.CancelAt is double c) set.Add(c);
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

        // One update of the shared world advances every controller (§9.3 rule 4).
        private static void Advance(UgasWorld clock, ref double now, double target, StepMode mode)
        {
            while (target - now > TimeEps)
            {
                double dt = target - now;
                if (mode == StepMode.Fixed && dt > 0.1 + TimeEps) dt = 0.1;
                clock.Tick((float)dt);
                now += dt;
            }
            now = target;
        }

        private static bool Same(double a, double b) => Math.Abs(a - b) <= TimeEps;

        private static bool Is(Dictionary<string, object> x, string key, string id) =>
            id != null && (string)x["check"] == "state" && x.TryGetValue(key, out var v) && (string)v == id;

        private static void Observe(Scenario s, object[] observations, Func<Dictionary<string, object>, bool> match,
            Func<Dictionary<string, object>, Live> controllerOf)
        {
            for (int i = 0; i < s.Expect.Count; i++)
                if (match(s.Expect[i])) observations[i] = ObserveState(controllerOf(s.Expect[i]).Gc, s.Expect[i]);
        }

        private static void RecordActivation(Scenario s, object[] observations, TimelineEntry entry, bool ok)
        {
            if (entry.Id == null) return;
            for (int i = 0; i < s.Expect.Count; i++)
            {
                var x = s.Expect[i];
                if ((string)x["check"] == "activation" && (string)x["id"] == entry.Id)
                    observations[i] = new Dictionary<string, object> { ["outcome"] = ok ? "activated" : "rejected" };
            }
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
