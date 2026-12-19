using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Persistence;
using Jbltx.Ugas.Runtime;

namespace Jbltx.Ugas.Tests.Editor.Conformance
{
    /// <summary>
    /// Maps the runtime's in-memory <see cref="GCSnapshot"/> to and from a <c>GCSnapshot</c> document of
    /// <c>schemas/gc_snapshot.json</c> (§14.2) for the core series S. The runtime has no document format of its
    /// own yet, so this is the harness's serializer: it writes what the runtime captured and reads what the runtime
    /// can restore. It checks nothing that §14.4.1 asks a load to check; a document it cannot express in the runtime's
    /// snapshot (an unknown name, a missing field) is reported as refused with no reason, and the runtime refuses
    /// the rest without a §14.4.1 reason either.
    /// </summary>
    internal static class SnapshotDocument
    {
        /// <summary>The document <c>Version</c> of this specification's <c>GCSnapshot</c>.</summary>
        public const int DocumentVersion = 1;

        /// <summary>Every application of a scenario is self-applied, so this is also each record's InstigatorGC.</summary>
        public const string Owner = "controller";

        /// <summary>A document the harness cannot turn into a runtime snapshot.</summary>
        public sealed class Unmappable : Exception
        {
            public Unmappable(string message) : base(message) { }
        }

        public static Dictionary<string, object> Write(UgasController gc, GCSnapshot snap)
        {
            var doc = new Dictionary<string, object>
            {
                ["Version"] = DocumentVersion,
                ["OwnerActorID"] = Owner,
            };

            // One entry per registered set, in the order the runtime captured them.
            var sets = new List<object>();
            var bySet = new Dictionary<string, List<object>>();
            foreach (var a in snap.Attributes)
            {
                if (!bySet.TryGetValue(a.Set, out var attrs))
                {
                    attrs = new List<object>();
                    bySet[a.Set] = attrs;
                    sets.Add(new Dictionary<string, object> { ["Name"] = a.Set, ["Attributes"] = attrs });
                }
                attrs.Add(new Dictionary<string, object> { ["Name"] = a.Name, ["BaseValue"] = (double)a.BaseValue });
            }
            doc["AttributeSets"] = sets;

            // The runtime's records carry no handle: pair them with the live instances they were captured from
            // (running then waiting, generated effects left out, as CaptureSnapshot orders them).
            var handles = new List<int>();
            foreach (var a in gc.Effects.ActiveEffects) if (!a.Definition.IsGenerated) handles.Add(a.Handle);
            foreach (var q in gc.Effects.QueuedEffects) if (!q.Definition.IsGenerated) handles.Add(q.Handle);
            bool paired = handles.Count == snap.ActiveEffects.Count;

            var records = new List<object>();
            for (int i = 0; i < snap.ActiveEffects.Count; i++)
            {
                var r = snap.ActiveEffects[i];
                var d = new Dictionary<string, object>
                {
                    ["Handle"] = (paired ? handles[i] : i + 1).ToString(CultureInfo.InvariantCulture),
                    ["EffectClass"] = r.Effect.EffectName,
                    ["DurationPolicy"] = r.HasDuration ? "HasDuration" : "Infinite",
                    ["Level"] = Math.Max(1, r.Level),
                };
                if (r.Source == null || ReferenceEquals(r.Source, gc)) d["InstigatorGC"] = Owner;
                else if (r.Source is UgasController other) d["InstigatorGC"] = other.name;
                if (r.HasDuration) d["RemainingDuration"] = r.RemainingDuration;
                if (r.Effect.IsPeriodic)
                    d["PeriodicState"] = new Dictionary<string, object>
                    {
                        ["PeriodElapsed"] = r.PeriodElapsed,
                        ["ExecutionCount"] = r.ExecutionCount,
                    };
                if (r.ExecutionPolicyState.HasValue)
                    d["ExecutionPolicyState"] = new Dictionary<string, object> { ["QueueIndex"] = r.ExecutionPolicyState.Value.QueueIndex };
                if (r.SetByCaller != null && r.SetByCaller.Count > 0)
                {
                    var sbc = new Dictionary<string, object>();
                    foreach (var kv in r.SetByCaller) sbc[kv.Key] = (double)kv.Value;
                    d["SetByCallerMagnitudes"] = sbc;
                }
                // CapturedAttributes are not written: the runtime keeps the captured magnitudes, not the attribute
                // values they were read from (§14.3), so it has nothing to write in the document's shape.
                records.Add(d);
            }
            doc["ActiveEffects"] = records;

            // The runtime has no grant handles (§8.1): number the grants in order so the document validates.
            var grants = new List<object>();
            for (int i = 0; i < snap.GrantedAbilities.Count; i++)
            {
                var g = snap.GrantedAbilities[i];
                if (g.Ability == null) continue;
                grants.Add(new Dictionary<string, object>
                {
                    ["AbilityClass"] = g.Ability.AbilityName,
                    ["Level"] = Math.Max(1, g.Level),
                    ["Handle"] = (grants.Count + 1).ToString(CultureInfo.InvariantCulture),
                });
            }
            doc["GrantedAbilities"] = grants;
            return doc;
        }

        public static GCSnapshot Read(Dictionary<string, object> doc, World world, UgasController gc)
        {
            int version = (int)Scenario.Num(Required(doc, "Version", "the document"));
            var snap = new GCSnapshot
            {
                // The runtime numbers its own in-memory format: this specification's Version 1 is the one it reads
                // now; any other is passed on, and the runtime refuses what it does not read.
                Version = version == DocumentVersion ? GCSnapshot.CurrentVersion : version,
                OwnerActorId = Required(doc, "OwnerActorID", "the document") as string,
            };

            foreach (var o in List(Required(doc, "AttributeSets", "the document")))
            {
                var set = (Dictionary<string, object>)o;
                string setName = (string)Required(set, "Name", "an AttributeSets entry");
                foreach (var a in List(Required(set, "Attributes", $"set '{setName}'")))
                {
                    var am = (Dictionary<string, object>)a;
                    snap.Attributes.Add(new AttributeState
                    {
                        Set = setName,
                        Name = (string)Required(am, "Name", $"an attribute of set '{setName}'"),
                        BaseValue = (float)Scenario.Num(Required(am, "BaseValue", $"an attribute of set '{setName}'")),
                    });
                }
            }

            int instigator = InstanceId(gc);
            foreach (var o in List(Required(doc, "ActiveEffects", "the document")))
            {
                var r = (Dictionary<string, object>)o;
                string name = (string)Required(r, "EffectClass", "a record");
                var effect = world.Effects.TryGetValue(name, out var def) ? def : gc.ResolveEffect(name);
                if (effect == null) throw new Unmappable($"no effect named '{name}'");
                var record = new ActiveEffectRecord
                {
                    Effect = effect,
                    Level = (int)Scenario.Num(Required(r, "Level", $"record '{name}'")),
                    HasDuration = (string)Required(r, "DurationPolicy", $"record '{name}'") == "HasDuration",
                    RemainingDuration = r.TryGetValue("RemainingDuration", out var rd) ? Scenario.Num(rd) : 0.0,
                    InstanceCount = 1,
                    InstigatorId = instigator,
                };
                if (r.TryGetValue("PeriodicState", out var ps))
                {
                    var p = (Dictionary<string, object>)ps;
                    record.PeriodElapsed = Scenario.Num(Required(p, "PeriodElapsed", $"record '{name}' PeriodicState"));
                    record.ExecutionCount = (int)Scenario.Num(Required(p, "ExecutionCount", $"record '{name}' PeriodicState"));
                }
                if (r.TryGetValue("ExecutionPolicyState", out var es))
                    record.ExecutionPolicyState = new ExecutionPolicyState
                        { QueueIndex = (int)Scenario.Num(Required((Dictionary<string, object>)es, "QueueIndex", $"record '{name}'")) };
                if (r.TryGetValue("SetByCallerMagnitudes", out var sb))
                {
                    var values = new Dictionary<string, float>();
                    foreach (var kv in (Dictionary<string, object>)sb) values[kv.Key] = (float)Scenario.Num(kv.Value);
                    record.SetByCaller = values;
                }
                snap.ActiveEffects.Add(record);
            }

            foreach (var o in List(Required(doc, "GrantedAbilities", "the document")))
            {
                var g = (Dictionary<string, object>)o;
                string name = (string)Required(g, "AbilityClass", "a grant");
                if (!world.Abilities.TryGetValue(name, out var ability)) throw new Unmappable($"no ability named '{name}'");
                snap.GrantedAbilities.Add(new AbilityGrant { Ability = ability, Level = (int)Scenario.Num(Required(g, "Level", $"grant '{name}'")) });
            }
            return snap;
        }

        private static object Required(Dictionary<string, object> d, string key, string where) =>
            d.TryGetValue(key, out var v) && v != null ? v : throw new Unmappable($"{where} has no {key}");

        private static List<object> List(object o) => o as List<object> ?? throw new Unmappable("expected an array");

        // Every application of a scenario is self-applied: a loaded record's instigator is the controller itself,
        // under the id its own applications carry (not public, so read as a test).
        private static int InstanceId(UgasController gc)
        {
            var field = typeof(UgasController).GetField("_instanceId", BindingFlags.Instance | BindingFlags.NonPublic);
            return field != null ? (int)field.GetValue(gc) : -1;
        }

        /// <summary>Differences between a <c>saved</c> expectation and the document (the runner checks the schema).</summary>
        public static void Compare(Dictionary<string, object> x, Dictionary<string, object> doc, string where, List<string> failures)
        {
            if (doc == null) { failures.Add($"{where}: no document"); return; }
            if (x.TryGetValue("base", out var b))
            {
                var bases = new Dictionary<string, object>();
                foreach (var s in (List<object>)doc["AttributeSets"])
                    foreach (var a in (List<object>)((Dictionary<string, object>)s)["Attributes"])
                        bases[(string)((Dictionary<string, object>)a)["Name"]] = ((Dictionary<string, object>)a)["BaseValue"];
                foreach (var kv in (Dictionary<string, object>)b)
                    if (!ObservationCompare.NumberEquals(kv.Value, bases.TryGetValue(kv.Key, out var v) ? v : null, ObservationCompare.Tolerance))
                        failures.Add($"{where} base.{kv.Key}: expected {MiniJson.Write(kv.Value)}, got {(v == null ? "null" : MiniJson.Write(v))}");
            }
            if (x.TryGetValue("grants", out var gr))
            {
                // The whole GrantedAbilities list, in order, on AbilityClass, Level and InputID (absent means absent).
                var wantGrants = (List<object>)gr;
                var gotGrants = doc.TryGetValue("GrantedAbilities", out var ga) ? (List<object>)ga : new List<object>();
                bool same = wantGrants.Count == gotGrants.Count;
                for (int i = 0; same && i < wantGrants.Count; i++)
                {
                    var w = (Dictionary<string, object>)wantGrants[i];
                    var g = (Dictionary<string, object>)gotGrants[i];
                    foreach (var key in new[] { "AbilityClass", "Level", "InputID" })
                    {
                        bool hw = w.TryGetValue(key, out var wv), hg = g.TryGetValue(key, out var gv);
                        if (hw != hg || (hw && !ObservationCompare.NumberEquals(wv, gv, 0))) same = false;
                    }
                }
                if (!same) failures.Add($"{where} grants: expected {MiniJson.Write(wantGrants)}, got {MiniJson.Write(gotGrants)}");
            }
            if (!x.TryGetValue("effects", out var e)) return;
            var want = (List<object>)e;
            var got = (List<object>)doc["ActiveEffects"];
            if (want.Count != got.Count)
            {
                failures.Add($"{where} effects: expected {want.Count} record(s), got {got.Count}: {MiniJson.Write(got)}");
                return;
            }
            string[] fields = { "EffectClass", "DurationPolicy", "Level", "InstigatorGC", "SourceAbility", "RemainingDuration",
                "PeriodicState", "ExecutionPolicyState", "CapturedAttributes", "SetByCallerMagnitudes", "Stream" };
            for (int i = 0; i < want.Count; i++)
            {
                var w = new Dictionary<string, object>((Dictionary<string, object>)want[i]);
                if (w.TryGetValue("QueueIndex", out var qi))
                {
                    w.Remove("QueueIndex");
                    w["ExecutionPolicyState"] = new Dictionary<string, object> { ["QueueIndex"] = qi };
                }
                var g = (Dictionary<string, object>)got[i];
                foreach (var f in fields)
                {
                    bool hasW = w.TryGetValue(f, out var wv), hasG = g.TryGetValue(f, out var gv);
                    if (!hasW && !hasG) continue;
                    if (hasW != hasG || ObservationCompare.Diff(wv, gv) != null)
                        failures.Add($"{where} effects[{i}].{f}: expected {(hasW ? MiniJson.Write(wv) : "none")}, got {(hasG ? MiniJson.Write(gv) : "none")}");
                }
            }
        }
    }
}
