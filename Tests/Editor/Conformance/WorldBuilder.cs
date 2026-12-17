using System;
using System.Collections.Generic;
using System.IO;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Editor;
using Jbltx.Ugas.Editor.Yaml;
using Jbltx.Ugas.Kernel;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Jbltx.Ugas.Tests.Editor.Conformance
{
    /// <summary>
    /// The definitions a scenario runs on: a controller config plus effect definitions. Built only
    /// from what the scenario and the pack files say; it never sets runtime state.
    /// </summary>
    internal sealed class World : IDisposable
    {
        public GameplayControllerConfig Config;
        public readonly Dictionary<string, GameplayEffectDefinition> Effects = new Dictionary<string, GameplayEffectDefinition>();
        /// <summary>Pack <c>base_values</c>: Base Values that differ from the shipped configuration.</summary>
        /// <summary>Scenario fields this runtime's definitions cannot express (they are dropped).</summary>
        public readonly List<string> Unsupported = new List<string>();
        public readonly List<Object> Spawned = new List<Object>();

        public T New<T>() where T : ScriptableObject
        {
            var so = ScriptableObject.CreateInstance<T>();
            Spawned.Add(so);
            return so;
        }

        public void Dispose()
        {
            foreach (var o in Spawned) if (o != null) Object.DestroyImmediate(o);
            Spawned.Clear();
        }
    }

    internal static class WorldBuilder
    {
        public static World Build(Scenario s) => s.World != null ? BuildInline(s) : BuildPack(s);

        // ---- Inline world ----

        private static World BuildInline(Scenario s)
        {
            var world = new World();
            var attrs = new List<AttributeDefinition>();
            foreach (var o in (List<object>)s.World["attributes"])
            {
                var a = (Dictionary<string, object>)o;
                var def = new AttributeDefinition
                {
                    Name = (string)a["Name"],
                    DefaultBaseValue = (float)Scenario.Num(a["BaseValue"]),
                    Min = AttributeBound.Off,
                    Max = AttributeBound.Off,
                };
                if (a.TryGetValue("Clamping", out var c))
                {
                    var clamp = (Dictionary<string, object>)c;
                    if (clamp.TryGetValue("Min", out var min)) def.Min = Bound(min);
                    if (clamp.TryGetValue("Max", out var max)) def.Max = Bound(max);
                }
                attrs.Add(def);
            }
            var set = world.New<AttributeSetDefinition>();
            set.Populate("ConformanceSet", null, attrs);

            var owned = new List<string>();
            if (s.World.TryGetValue("owned_tags", out var ot))
                foreach (var t in (List<object>)ot) owned.Add((string)t);

            world.Config = world.New<GameplayControllerConfig>();
            world.Config.Populate(owned, null, ControllerReplication.Mixed, s.Id);
            world.Config.SetAttributeSets(new List<AttributeSetDefinition> { set });

            if (s.World.TryGetValue("effects", out var effects))
                foreach (var o in (List<object>)effects) AddInlineEffect(world, (Dictionary<string, object>)o);
            return world;
        }

        private static AttributeBound Bound(object v) =>
            v is string name ? AttributeBound.FromReference(name) : AttributeBound.FromLiteral((float)Scenario.Num(v));

        private static void AddInlineEffect(World world, Dictionary<string, object> e)
        {
            string name = (string)e["Name"];
            var policy = (string)e["DurationPolicy"] switch
            {
                "Instant" => DurationPolicy.Instant,
                "Infinite" => DurationPolicy.Infinite,
                _ => DurationPolicy.HasDuration,
            };
            var duration = e.TryGetValue("Duration", out var d) ? MagnitudeDefinition.Scalable((float)Scenario.Num(d)) : default;
            var period = default(PeriodDefinition);
            if (e.TryGetValue("Period", out var p))
            {
                var pm = (Dictionary<string, object>)p;
                period.Period = Scenario.Num(pm["Period"]);
                period.ExecuteOnApplication = pm.TryGetValue("ExecuteOnApplication", out var eoa) && (bool)eoa;
            }
            var exec = e.TryGetValue("ExecutionPolicy", out var x) ? (string)x switch
            {
                "RunInSequence" => ExecutionPolicy.RunInSequence,
                "RunInMerge" => ExecutionPolicy.RunInMerge,
                _ => ExecutionPolicy.RunInParallel,
            } : ExecutionPolicy.RunInParallel;
            int priority = e.TryGetValue("Priority", out var pr) ? (int)Scenario.Num(pr) : 0;

            var mods = new List<ModifierDefinition>();
            if (e.TryGetValue("Modifiers", out var ms))
            {
                foreach (var o in (List<object>)ms)
                {
                    var m = (Dictionary<string, object>)o;
                    mods.Add(new ModifierDefinition
                    {
                        Attribute = (string)m["Attribute"],
                        Operation = ParseOp((string)m["Operation"]),
                        Magnitude = MagnitudeDefinition.Scalable((float)Scenario.Num(m["Magnitude"])),
                        Channel = m.TryGetValue("Channel", out var ch) ? (string)ch : null,
                    });
                }
            }

            foreach (var unsupported in new[] { "ApplicationBlockedTags", "MaxInstances" })
                if (e.ContainsKey(unsupported)) world.Unsupported.Add($"{name}.{unsupported}");

            var so = world.New<GameplayEffectDefinition>();
            so.Populate(name, policy, duration, period, exec, priority, mods,
                Strings(e, "GrantedTags"), Strings(e, "ApplicationRequiredTags"), null);
            world.Effects[name] = so;
        }

        private static ModifierOp ParseOp(string op) => op switch
        {
            "Add" => ModifierOp.Add,
            "Multiply" => ModifierOp.Multiply,
            "AddPost" => ModifierOp.AddPost,
            "Override" => ModifierOp.Override,
            _ => throw new InvalidOperationException($"Unknown modifier operation '{op}'"),
        };

        private static List<string> Strings(Dictionary<string, object> d, string key)
        {
            var l = new List<string>();
            if (d.TryGetValue(key, out var v)) foreach (var o in (List<object>)v) l.Add((string)o);
            return l;
        }

        // ---- Pack world ----

        private static World BuildPack(Scenario s)
        {
            var world = new World();
            string pack = (string)s.Pack["name"];
            string controllerName = (string)s.Pack["controller"];
            HashSet<string> scope = null;
            if (s.Pack.TryGetValue("attributes", out var attrs))
            {
                scope = new HashSet<string>();
                foreach (var a in (List<object>)attrs) scope.Add((string)a);
            }
            bool startup = !s.Pack.TryGetValue("startup_effects", out var su) || (bool)su;

            var sets = new Dictionary<string, AttributeSetDefinition>();
            YamlMapping controller = null;
            foreach (var file in Directory.GetFiles(CorpusPaths.PackEntitiesDir(pack), "*.yaml"))
            foreach (var document in DriverWorkarounds.Enabled(DriverWorkarounds.SplitDocuments)
                         ? Documents(File.ReadAllText(file))
                         : new[] { File.ReadAllText(file) })
            {
                if (!(YamlParser.Parse(document) is YamlMapping m)) continue;
                switch (SpecEntityMapper.Detect(m))
                {
                    case SpecEntityKind.AttributeSet:
                    {
                        var set = world.New<AttributeSetDefinition>();
                        SpecEntityMapper.PopulateAttributeSet(set, m);
                        sets[set.SetName] = set;
                        break;
                    }
                    case SpecEntityKind.GameplayEffect:
                    {
                        var effect = world.New<GameplayEffectDefinition>();
                        SpecEntityMapper.PopulateEffect(effect, m);
                        world.Effects[effect.EffectName] = effect;
                        break;
                    }
                    case SpecEntityKind.GameplayController:
                        if (YamlParser.AsString(m.Get("Name")) == controllerName) controller = m;
                        break;
                }
            }
            if (controller == null) throw new InvalidOperationException($"{s.Id}: no controller '{controllerName}' in pack '{pack}'");

            world.Config = world.New<GameplayControllerConfig>();
            SpecEntityMapper.PopulateController(world.Config, controller);

            // The controller registers its sets by name; the config asset holds references, as the importer does.
            var registered = new List<AttributeSetDefinition>();
            if (controller.Get("AttributeSets") is YamlSequence setRefs)
            {
                foreach (var item in setRefs.Items)
                {
                    string setName = YamlParser.AsString((item as YamlMapping)?.Get("Name"));
                    if (setName == null || !sets.TryGetValue(setName, out var set))
                        throw new InvalidOperationException($"{s.Id}: controller set '{setName}' not found in pack '{pack}'");
                    registered.Add(scope == null ? set : Restrict(world, set, scope));
                }
            }
            world.Config.SetAttributeSets(OrderByDependencies(registered));

            if (scope != null)
                foreach (var effect in world.Effects.Values) DropOutOfScopeModifiers(effect, scope);

            // The scenario's base_values are Base Values the controller starts with: write them into the
            // config's starting values, as a differently-authored configuration would.
            if (s.Pack.TryGetValue("base_values", out var bv))
            {
                var values = new List<GameplayControllerConfig.StartingAttribute>(world.Config.StartingAttributeValues);
                foreach (var kv in (Dictionary<string, object>)bv)
                {
                    string setName = null;
                    foreach (var set in world.Config.AttributeSets)
                        foreach (var a in set.Attributes)
                            if (a.Name == kv.Key) setName = set.SetName;
                    if (setName == null) throw new InvalidOperationException($"{s.Id}: base_values names '{kv.Key}', which no registered set holds");
                    values.RemoveAll(v => v.AttributeName == kv.Key);
                    values.Add(new GameplayControllerConfig.StartingAttribute
                        { SetName = setName, AttributeName = kv.Key, BaseValue = (float)Scenario.Num(kv.Value) });
                }
                world.Config.SetStartingAttributeValues(values);
            }

            // startup_effects: false is a configuration without ActiveEffects.
            if (!startup) world.Config.SetActiveEffects(null);
            return world;
        }

        // A pack file may hold several entities as YAML documents separated by `---`. YamlParser reads
        // one document (it skips `---` lines, merging documents), so each is parsed on its own here.
        private static IEnumerable<string> Documents(string text)
        {
            var current = new System.Text.StringBuilder();
            foreach (var line in text.Split('\n'))
            {
                if (line.TrimEnd() == "---")
                {
                    if (current.Length > 0) yield return current.ToString();
                    current.Clear();
                    continue;
                }
                current.Append(line).Append('\n');
            }
            if (current.Length > 0) yield return current.ToString();
        }

        // The corpus's `attributes` restriction: keep only in-scope attributes. A restricted set no
        // longer needs the sets it depended on, so its dependencies are dropped with them.
        private static AttributeSetDefinition Restrict(World world, AttributeSetDefinition set, HashSet<string> scope)
        {
            var kept = new List<AttributeDefinition>();
            foreach (var a in set.Attributes) if (scope.Contains(a.Name)) kept.Add(a);
            var restricted = world.New<AttributeSetDefinition>();
            restricted.Populate(set.SetName, null, kept);
            return restricted;
        }

        private static void DropOutOfScopeModifiers(GameplayEffectDefinition effect, HashSet<string> scope)
        {
            var kept = new List<ModifierDefinition>();
            foreach (var m in effect.Modifiers) if (scope.Contains(m.Attribute)) kept.Add(m);
            if (kept.Count == effect.Modifiers.Count) return;
            effect.Populate(effect.EffectName, effect.DurationPolicy, effect.Duration, effect.Period,
                effect.ExecutionPolicy, effect.Priority, kept, new List<string>(effect.GrantedTags),
                new List<string>(effect.ApplicationRequiredTags), new List<string>(effect.GameplayCues));
        }

        private static List<AttributeSetDefinition> OrderByDependencies(List<AttributeSetDefinition> sets)
        {
            var ordered = new List<AttributeSetDefinition>();
            var names = new HashSet<string>();
            var remaining = new List<AttributeSetDefinition>(sets);
            while (remaining.Count > 0)
            {
                int before = remaining.Count;
                for (int i = 0; i < remaining.Count; i++)
                {
                    bool ready = true;
                    foreach (var dep in remaining[i].Dependencies) if (!names.Contains(dep)) ready = false;
                    if (!ready) continue;
                    ordered.Add(remaining[i]);
                    names.Add(remaining[i].SetName);
                    remaining.RemoveAt(i--);
                }
                if (remaining.Count == before) { ordered.AddRange(remaining); break; }
            }
            return ordered;
        }
    }
}
