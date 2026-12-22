using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Editor.Yaml;
using Jbltx.Ugas.Input;
using Jbltx.Ugas.Kernel;
using UnityEngine;

namespace Jbltx.Ugas.Editor
{
    /// <summary>
    /// Editor-only conversion of parsed UGAS spec YAML into the runtime ScriptableObject definitions.
    /// This is the re-homed deserialization logic (formerly a runtime layer): the runtime never parses
    /// YAML; it consumes the <c>.asset</c> definitions this mapper produces at import time.
    /// </summary>
    /// <remarks>Public so editor tooling and tests can convert spec text to SOs without the AssetDatabase.</remarks>
    public static class SpecEntityMapper
    {
        /// <summary>Detects the entity kind from the parsed root mapping's keys.</summary>
        public static SpecEntityKind Detect(YamlMapping root)
        {
            if (root == null) return SpecEntityKind.Unknown;
            if (root.Has("ActionSet") && root.Get("Bindings") is YamlSequence) return SpecEntityKind.InputMapping;
            if (root.Has("DurationPolicy")) return SpecEntityKind.GameplayEffect;
            // §4.6 (draft.31): OwnerActor is optional, so a controller is also known by its other lists. Effects
            // (which may carry GrantedAbilities) were matched above by DurationPolicy.
            if (root.Has("OwnerActor") || root.Has("AttributeSets") || root.Has("GrantedAbilities") ||
                root.Has("StartupEffects") || IsSchema(root, "gameplay_controller.json"))
                return SpecEntityKind.GameplayController;
            if (root.Has("Attributes")) return SpecEntityKind.AttributeSet;
            // Any Points key (null, scalar, mapping, empty) marks a curve: only curves carry top-level Points, and a
            // malformed one must still reach the whole-file refusal so a valid namesake is refused too (§9.4.2).
            if (root.Has("Name") && root.Has("Points")) return SpecEntityKind.Curve;
            if (root.Has("Tags") && root.Get("Tags") is YamlSequence) return SpecEntityKind.GameplayTagRegistry;
            if (root.Has("Name") && (root.Has("Cost") || root.Has("Cooldown") || root.Has("Tasks") ||
                                     root.Get("Tags") is YamlMapping))
                return SpecEntityKind.GameplayAbility;
            return SpecEntityKind.Unknown;
        }

        // ---- Attribute set ----

        public static void PopulateAttributeSet(AttributeSetDefinition so, YamlMapping m)
        {
            var attrs = new List<AttributeDefinition>();
            if (m.Get("Attributes") is YamlSequence seq)
            {
                foreach (var item in seq.Items)
                    if (item is YamlMapping am) attrs.Add(MapAttribute(am));
            }

            string display = null, desc = null;
            if (m.Get("Metadata") is YamlMapping meta)
            {
                display = Str(meta.Get("DisplayName"));
                desc = Str(meta.Get("Description"));
            }

            so.Populate(Str(m.Get("Name")), StrList(m.Get("Dependencies")), attrs, display, desc);
        }

        private static AttributeDefinition MapAttribute(YamlMapping m)
        {
            var a = new AttributeDefinition
            {
                Name = Str(m.Get("Name")),
                DefaultBaseValue = F(m, "DefaultBaseValue"),
                Category = ParseCategory(Str(m.Get("Category"))),
                Replication = ParseReplication(Str(m.Get("ReplicationMode"))),
                Min = AttributeBound.Off,
                Max = AttributeBound.Off
            };

            if (m.Get("Clamping") is YamlMapping clamp)
            {
                a.Min = MapBound(clamp.Get("Min"));
                a.Max = MapBound(clamp.Get("Max"));
            }

            if (m.Get("Metadata") is YamlMapping meta)
            {
                a.DisplayName = Str(meta.Get("DisplayName"));
                a.Description = Str(meta.Get("Description"));
                a.UICategory = Str(meta.Get("UICategory"));
            }
            return a;
        }

        private static AttributeBound MapBound(YamlNode node)
        {
            if (!(node is YamlScalar s)) return AttributeBound.Off;
            if (!s.WasQuoted && float.TryParse(s.Raw, NumberStyles.Float, CultureInfo.InvariantCulture, out float v))
                return AttributeBound.FromLiteral(v);
            var str = Str(s);
            return str == null ? AttributeBound.Off : AttributeBound.FromReference(str);
        }

        // ---- Gameplay effect ----

        public static void PopulateEffect(GameplayEffectDefinition so, YamlMapping m)
        {
            var duration = MapMagnitude(m.Get("Duration"));

            var period = default(PeriodDefinition);
            if (m.Get("Period") is YamlMapping pm)
            {
                period.Period = D(pm, "Period");
                period.ExecuteOnApplication = B(pm.Get("ExecuteOnApplication"));
            }

            var mods = new List<ModifierDefinition>();
            if (m.Get("Modifiers") is YamlSequence ms)
            {
                foreach (var item in ms.Items)
                {
                    if (item is YamlMapping mm)
                    {
                        mods.Add(new ModifierDefinition
                        {
                            Attribute = Str(mm.Get("Attribute")),
                            Operation = ParseOp(Str(mm.Get("Operation"))),
                            Magnitude = MapMagnitude(mm.Get("Magnitude")),
                            Channel = Str(mm.Get("Channel"))
                        });
                    }
                }
            }

            so.Populate(
                Str(m.Get("Name")),
                ParseDuration(Str(m.Get("DurationPolicy"))),
                duration, period,
                ParseExecution(Str(m.Get("ExecutionPolicy"))),
                I(m, "Priority"),
                mods,
                StrList(m.Get("GrantedTags")),
                StrList(m.Get("ApplicationRequiredTags")),
                StrList(m.Get("GameplayCues")));
            so.SetMaxInstances(I(m, "MaxInstances"));
            var overflow = Str(m.Get("OverflowPolicy"));
            so.SetOverflowPolicy(overflow == "RefreshDuration" ? OverflowPolicy.RefreshDuration
                : overflow == "ReplaceOldest" ? OverflowPolicy.ReplaceOldest : OverflowPolicy.Reject);
            so.SetEffectTags(StrList(m.Get("EffectTags")));
            so.SetRemoveEffectsWithTags(StrList(m.Get("RemoveEffectsWithTags")));
            so.SetExpirationEffects(StrList(m.Get("ExpirationEffects")));
            so.SetApplicationBlockedTags(StrList(m.Get("ApplicationBlockedTags")));

            // §9.8 GrantedAbilities: abilities by name, bound to definitions with BindGrantedAbilities.
            var grants = new List<EffectAbilityGrant>();
            if (m.Get("GrantedAbilities") is YamlSequence gs)
                foreach (var item in gs.Items)
                    if (item is YamlMapping gm)
                        grants.Add(new EffectAbilityGrant
                        {
                            AbilityClass = Str(gm.Get("AbilityClass")),
                            Level = gm.Has("Level") ? I(gm, "Level") : 1,
                            InputID = Str(gm.Get("InputID")),
                        });
            so.SetGrantedAbilities(grants);

            // §9.1 Metadata (draft.16): presentation only, imported like an ability's.
            string display = null, desc = null;
            if (m.Get("Metadata") is YamlMapping meta)
            {
                display = Str(meta.Get("DisplayName"));
                desc = Str(meta.Get("Description"));
            }
            so.SetMetadata(display, desc);

            // §9.6 custom execution: the schema's `Executions` is a list of { CalculatorClass }. The
            // reference effect runs a single ExecCalc, so map the first CalculatorClass. Previously dropped,
            // which left HasExecution=false — imported execution-driven combat effects silently did nothing.
            if (m.Get("Executions") is YamlSequence execs)
            {
                foreach (var item in execs.Items)
                {
                    if (item is YamlMapping em)
                    {
                        var cls = Str(em.Get("CalculatorClass"));
                        if (!string.IsNullOrEmpty(cls)) { so.SetExecutionClass(cls); break; }
                    }
                }
            }
        }

        /// <summary>
        /// Returns why an effect document is invalid before it is mapped, or null. §9.8 / schema (draft.20): an
        /// Instant effect has no instance to hold a grant, so <c>GrantedAbilities</c> on it is refused.
        /// </summary>
        public static string ValidateEffectDocument(YamlMapping m)
        {
            if (Str(m.Get("DurationPolicy")) == "Instant" && m.Has("GrantedAbilities"))
                return $"effect '{Str(m.Get("Name"))}' is Instant and has GrantedAbilities; an Instant effect cannot grant abilities (§9.8).";
            // draft.31: only the controller's lists take a string short form; an effect's grant is always a mapping.
            if (m.Get("GrantedAbilities") is YamlSequence gs)
                foreach (var item in gs.Items)
                    if (!(item is YamlMapping))
                        return $"effect '{Str(m.Get("Name"))}' has a GrantedAbilities entry that is not a mapping; an effect's grant is {{AbilityClass, Level?, InputID?}} (§9.8).";
            return null;
        }

        /// <summary>
        /// Returns why an imported effect is invalid, or null. SPEC §9.1 / §9.4.2: a HasDuration effect whose
        /// Duration is a flat ScalableFloat (no Curve) needs a finite Value greater than zero. A curve-backed or
        /// otherwise evaluated Duration resolves at apply time (Value × Curve(x) can be positive even when Value
        /// is not), so it is checked by the runtime on the resolved Duration instead.
        /// </summary>
        public static string ValidateEffect(GameplayEffectDefinition effect)
        {
            // §9.4.2: Level is the only CurveInput the specification defines (schema enum [Level]).
            if (!IsLevelCurveInput(effect.Duration.CurveInput))
                return BadCurveInput(effect, effect.Duration.CurveInput);
            foreach (var mod in effect.Modifiers)
                if (!IsLevelCurveInput(mod.Magnitude.CurveInput))
                    return BadCurveInput(effect, mod.Magnitude.CurveInput);
            if (effect.DurationPolicy != DurationPolicy.HasDuration) return null;
            var d = effect.Duration;
            if (d.Type != MagnitudeType.ScalableFloat) return null;
            if (!string.IsNullOrEmpty(d.Curve)) return null;
            if (d.Value > 0f && !float.IsInfinity(d.Value)) return null;
            return $"effect '{effect.EffectName}' is HasDuration but its Duration Value is {d.Value.ToString(CultureInfo.InvariantCulture)}; "
                + "it must be finite and greater than zero (SPEC §9.1).";
        }

        private static bool IsLevelCurveInput(string curveInput) => string.IsNullOrEmpty(curveInput) || curveInput == "Level";

        private static string BadCurveInput(GameplayEffectDefinition effect, string curveInput) =>
            $"effect '{effect.EffectName}' has CurveInput '{curveInput}'; Level is the only curve input (SPEC §9.4.2).";

        // §9.4.2 (draft.31): a number n where a magnitude definition is taken reads as {Type: ScalableFloat, Value: n}.
        // Absent reads as the default definition; a scalar that is not a finite number is recorded as a number error.
        private static MagnitudeDefinition MapMagnitude(YamlNode n)
        {
            if (n is YamlMapping m) return MapMagnitude(m);
            if (YamlParser.IsAbsent(n) || !(n is YamlScalar)) return default;
            // Read through the long form so both forms yield the same definition.
            var longForm = new YamlMapping();
            longForm.Add("Type", new YamlScalar("ScalableFloat", false));
            longForm.Add("Value", n);
            return MapMagnitude(longForm);
        }

        /// <summary>
        /// draft.31 short form of a list entry: a string <c>"X"</c> reads as <c>{key: X}</c> (§4.6, §7.6, §18.2). A
        /// mapping is returned as is; anything else is null.
        /// </summary>
        public static YamlMapping EntryMapping(YamlNode item, string key)
        {
            if (item is YamlMapping m) return m;
            if (!(item is YamlScalar s) || YamlParser.IsAbsent(s)) return null;
            var entry = new YamlMapping();
            entry.Add(key, s);
            return entry;
        }

        private static bool IsSchema(YamlMapping root, string file)
        {
            var schema = Str(root.Get("$schema"));
            return schema != null && schema.EndsWith("/" + file, StringComparison.Ordinal);
        }

        private static MagnitudeDefinition MapMagnitude(YamlMapping m)
        {
            // §9.4.2: a ScalableFloat with only a Curve is Curve(x); the runtime computes Value × Curve(x).
            string curve = Str(m.Get("Curve"));
            return new MagnitudeDefinition
            {
                Type = ParseMagnitudeType(Str(m.Get("Type"))),
                Value = F(m, "Value", string.IsNullOrEmpty(curve) ? 0f : 1f),
                Curve = curve,
                CurveInput = Str(m.Get("CurveInput")),
                BackingAttribute = Str(m.Get("BackingAttribute")),
                Source = ParseSource(Str(m.Get("Source"))),
                Coefficient = F(m, "Coefficient", 1f),
                PreMultiplyAdditive = F(m, "PreMultiplyAdditive"),
                PostMultiplyAdditive = F(m, "PostMultiplyAdditive"),
                Snapshot = B(m.Get("Snapshot")),
                CalculatorClass = Str(m.Get("CalculatorClass")),
                DataTag = Str(m.Get("DataTag"))
            };
        }

        // ---- Curve (§9.4.2) ----

        public static void PopulateCurve(CurveDefinition so, YamlMapping m)
        {
            var points = new List<CurvePoint>();
            if (m.Get("Points") is YamlSequence seq)
                foreach (var item in seq.Items)
                    points.Add(item is YamlMapping pm
                        ? new CurvePoint(PointValue(pm.Get("In")), PointValue(pm.Get("Out")))
                        : new CurvePoint(float.NaN, float.NaN)); // a non-mapping point is refused, not skipped
            string display = null, desc = null;
            if (m.Get("Metadata") is YamlMapping meta)
            {
                display = Str(meta.Get("DisplayName"));
                desc = Str(meta.Get("Description"));
            }
            so.Populate(Str(m.Get("Name")), points, display, desc);
        }

        // ---- Gameplay ability ----

        // An ability's Tasks, or the children of a WaitAny (§10.8), whose Params.Tasks is kept encoded
        // (AbilityTaskDefinition.EncodeTasks) so a nested WaitAny keeps its own children.
        private static List<AbilityTaskDefinition> Tasks(YamlSequence ts)
        {
            var tasks = new List<AbilityTaskDefinition>();
            if (ts == null) return tasks;
            foreach (var item in ts.Items)
            {
                if (!(item is YamlMapping tm)) continue;
                var task = new AbilityTaskDefinition
                {
                    Type = Str(tm.Get("Type")),
                    TickInterval = F(tm, "TickInterval"),
                    Priority = I(tm, "Priority"),
                    Params = new List<TaskParam>()
                };
                if (tm.Get("Params") is YamlMapping pm)
                {
                    foreach (var key in pm.Keys)
                    {
                        var v = pm.Children[key];
                        string value;
                        if (key == "Tasks" && v is YamlSequence children)
                            value = AbilityTaskDefinition.EncodeTasks(Tasks(children));
                        else
                            // A list param (RequireTags, ExcludeTags) is kept as its items joined by ','.
                            value = v is YamlScalar sc ? sc.Raw
                                : v is YamlSequence seq ? string.Join(",", seq.Items.ConvertAll(i => (i as YamlScalar)?.Raw))
                                : v?.ToString();
                        task.Params.Add(new TaskParam { Key = key, Value = value });
                    }
                }
                tasks.Add(task);
            }
            return tasks;
        }

        public static void PopulateAbility(GameplayAbilityDefinition so, YamlMapping m)
        {
            var tagSet = new AbilityTagSet
            {
                AbilityTags = new List<string>(),
                BlockedByTags = new List<string>(),
                BlockAbilitiesWithTags = new List<string>(),
                CancelAbilitiesWithTags = new List<string>(),
                ActivationRequiredTags = new List<string>(),
                ActivationBlockedTags = new List<string>(),
                ActivationOwnedTags = new List<string>()
            };
            if (m.Get("Tags") is YamlMapping t)
            {
                tagSet.AbilityTags = StrList(t.Get("AbilityTags"));
                tagSet.BlockedByTags = StrList(t.Get("BlockedByTags"));
                tagSet.BlockAbilitiesWithTags = StrList(t.Get("BlockAbilitiesWithTags"));
                tagSet.CancelAbilitiesWithTags = StrList(t.Get("CancelAbilitiesWithTags"));
                tagSet.ActivationRequiredTags = StrList(t.Get("ActivationRequiredTags"));
                tagSet.ActivationBlockedTags = StrList(t.Get("ActivationBlockedTags"));
                tagSet.ActivationOwnedTags = StrList(t.Get("ActivationOwnedTags"));
            }

            var tasks = Tasks(m.Get("Tasks") as YamlSequence);

            string display = null, desc = null;
            if (m.Get("Metadata") is YamlMapping meta)
            {
                display = Str(meta.Get("DisplayName"));
                desc = Str(meta.Get("Description"));
            }

            so.Populate(Str(m.Get("Name")), tagSet, tasks, Str(m.Get("Cost")), Str(m.Get("Cooldown")), display, desc);
            so.SetMaxRange(F(m, "MaxRange"));
        }

        // ---- Gameplay tag registry ----

        public static void PopulateTagRegistry(GameplayTagRegistry so, YamlMapping m)
        {
            var entries = new List<GameplayTagRegistry.Entry>();
            if (m.Get("Tags") is YamlSequence seq)
            {
                foreach (var item in seq.Items)
                {
                    if (EntryMapping(item, "Tag") is YamlMapping tm)
                    {
                        entries.Add(new GameplayTagRegistry.Entry
                        {
                            Tag = Str(tm.Get("Tag")),
                            Description = Str(tm.Get("Description")),
                            AllowMultiple = B(tm.Get("AllowMultiple"))
                        });
                    }
                }
            }
            so.SetEntries(entries);
        }

        // ---- Input mapping ----

        /// <summary>
        /// Fills an input mapping (§11.5). Binding <c>Modifiers</c> are resolved by name, and the binding kind
        /// (chord or axis) is chosen from the Action's value type, through <paramref name="pack"/>; validate first
        /// with <see cref="ValidateInputMapping(YamlMapping, InputPackContext)"/>.
        /// </summary>
        public static void PopulateInputMapping(InputMappingDefinition so, YamlMapping m, InputPackContext pack = null)
        {
            pack ??= InputPackContext.Empty;
            var bindings = new List<InputBinding>();
            if (m.Get("Bindings") is YamlSequence seq)
            {
                foreach (var item in seq.Items)
                {
                    if (!(item is YamlMapping bm)) continue;
                    var b = new InputBinding
                    {
                        Action = Str(bm.Get("Action")),
                        Priority = I(bm, "Priority"),
                        Rebindable = B(bm.Get("bIsRebindable"), true),
                        HoldThreshold = F(bm, "HoldThreshold"),
                        RequiredTags = bm.Get("Tags") is YamlMapping tm ? StrList(tm.Get("RequiredTags")) : new List<string>()
                    };
                    if (bm.Get("CompositeInputs") is YamlMapping cm)
                    {
                        b.Kind = BindingKind.Composite;
                        b.Up = MapDeviceInput(cm.Get("Up"));
                        b.Down = MapDeviceInput(cm.Get("Down"));
                        b.Left = MapDeviceInput(cm.Get("Left"));
                        b.Right = MapDeviceInput(cm.Get("Right"));
                        b.Forward = MapDeviceInput(cm.Get("Forward"));
                        b.Backward = MapDeviceInput(cm.Get("Backward"));
                    }
                    else if (bm.Get("Inputs") is YamlSequence inputs)
                    {
                        foreach (var i in inputs.Items) b.Inputs.Add(MapDeviceInput(i));
                        b.Kind = KindOf(b.Action, inputs, pack);
                    }
                    foreach (var name in StrList(bm.Get("Modifiers")))
                        if (pack.TryGetModifier(name, out var mod, out _)) b.Modifiers.Add(mod);
                    bindings.Add(b);
                }
            }
            so.Populate(Str(m.Get("ActionSet")), Str(m.Get("Platform")), bindings);
        }

        private static DeviceInput MapDeviceInput(YamlNode n)
            => n is YamlMapping m ? new DeviceInput(Str(m.Get("Device")), Str(m.Get("Input"))) : default;

        // §11.5 binding types. A Digital action makes several Inputs a chord; an Axis2D/Axis3D action makes them
        // the X, Y, Z components. When the pack does not declare the action, the inputs decide: catalogued analog
        // inputs form an axis binding, buttons a chord. A lone catalogued 2D input (whole stick, Mouse.Axis), or a lone
        // uncatalogued input of a declared Axis2D/Axis3D action, is read as a vector.
        private static BindingKind KindOf(string action, YamlSequence inputs, InputPackContext pack)
        {
            bool declared = pack.TryGetActionValueType(action, out var vt);
            if (inputs.Items.Count == 1)
                return SingleInputKind(declared, vt, Classify(inputs.Items[0]), out _) ?? BindingKind.Simple;
            if (declared)
                return vt == InputValueType.Digital ? BindingKind.Chord : BindingKind.Axis;
            return inputs.Items.All(IsAnalog) ? BindingKind.Axis : BindingKind.Chord;
        }

        // §11.5, one entry of 'Inputs': declared ValueType x input class -> binding kind, or null with the error.
        // Digital / Axis1D / undeclared: a scalar (key, button, analog axis) or uncatalogued input is Simple, a 2D input
        // a vector. Axis2D: a 2D input or an uncatalogued input (assumed to report a vector). Axis3D: only an
        // uncatalogued input; a catalogued 2D input lacks Z. A scalar never feeds an Axis2D/Axis3D action alone.
        private static BindingKind? SingleInputKind(bool declared, InputValueType vt, InputClass? c, out string error)
        {
            error = null;
            bool vector = declared && (vt == InputValueType.Axis2D || vt == InputValueType.Axis3D);
            if (c == null) return vector ? BindingKind.Axis : BindingKind.Simple;
            if (c == InputClass.Axis2D)
            {
                if (declared && vt == InputValueType.Axis3D)
                {
                    error = "an Axis3D action needs three single-axis Inputs or one 3D input; a 2D input supplies only X and Y (§11.5).";
                    return null;
                }
                return BindingKind.Axis;
            }
            if (vector)
            {
                error = vt == InputValueType.Axis2D
                    ? "an Axis2D action needs two single-axis Inputs (X, Y) or one 2D input (e.g. a whole stick or Mouse.Axis); " +
                      $"a single {(c == InputClass.Button ? "digital" : "single-axis")} input supplies only one component (§11.5)."
                    : "an Axis3D action needs three single-axis Inputs (X, Y, Z) or one 3D input; " +
                      $"a single {(c == InputClass.Button ? "digital" : "single-axis")} input supplies only one component (§11.5).";
                return null;
            }
            return BindingKind.Simple;
        }

        /// <summary>
        /// The errors of an input mapping: a <c>Keyboard</c>, <c>Mouse</c>, <c>Gamepad</c> or <c>Gyro</c> input
        /// must be a name of the closed catalogue (<see cref="DeviceInputCatalogue"/>), an axis binding must have one
        /// entry per component or a single vector input (§11.5), and every <c>Modifiers</c> name must resolve to a
        /// valid Input Modifier of <paramref name="pack"/> (§11.6). Empty when every binding is valid.
        /// </summary>
        public static List<string> ValidateInputMapping(YamlMapping m, InputPackContext pack = null)
        {
            pack ??= InputPackContext.Empty;
            var errors = new List<string>();
            if (!(m.Get("Bindings") is YamlSequence seq) || seq.Items.Count == 0)
            {
                errors.Add("'Bindings' (§11.5) must be a non-empty sequence of bindings.");
                return errors;
            }
            for (int index = 0; index < seq.Items.Count; index++)
            {
                if (!(seq.Items[index] is YamlMapping bm))
                {
                    errors.Add($"binding #{index}: expected a mapping with 'Action' and 'Inputs' or 'CompositeInputs' (§11.5).");
                    continue;
                }
                string action = Str(bm.Get("Action"));
                if (action == null)
                {
                    errors.Add($"binding #{index}: missing 'Action' (§11.5).");
                    action = "#" + index;
                }
                foreach (var key in bm.Keys)
                    if (Array.IndexOf(BindingFields, key) < 0)
                        errors.Add($"binding '{action}': unknown field '{key}' (§11.5). Allowed fields: {string.Join(", ", BindingFields)}.");
                bool hasInputs = bm.Has("Inputs"), hasComposite = bm.Has("CompositeInputs");
                if (hasInputs == hasComposite)
                    errors.Add($"binding '{action}': exactly one of 'Inputs' or 'CompositeInputs' is required (§11.5).");
                if (hasInputs && !(bm.Get("Inputs") is YamlSequence s0 && s0.Items.Count > 0))
                    errors.Add($"binding '{action}': 'Inputs' must be a non-empty sequence of {{Device, Input}} mappings (§11.5).");
                if (hasComposite && !(bm.Get("CompositeInputs") is YamlMapping))
                    errors.Add($"binding '{action}': 'CompositeInputs' must be a mapping of slots ({string.Join(", ", CompositeSlots)}) " +
                               "to {Device, Input} mappings (§11.5).");
                CheckHoldAndTags(bm, action, errors);
                CheckModifiers(bm, action, pack, errors);
                if (bm.Get("Inputs") is YamlSequence inputs && inputs.Items.Count > 0)
                {
                    for (int k = 0; k < inputs.Items.Count; k++) CheckDeviceInput(inputs.Items[k], action, $"Inputs[{k}]", errors);
                    CheckInputsShape(inputs, action, pack, errors);
                }
                if (bm.Get("CompositeInputs") is YamlMapping cm)
                    foreach (var key in cm.Keys)
                    {
                        if (Array.IndexOf(CompositeSlots, key) < 0)
                            errors.Add($"binding '{action}': unknown CompositeInputs slot '{key}' (§11.5). " +
                                       $"Allowed slots: {string.Join(", ", CompositeSlots)}.");
                        else
                        {
                            CheckDeviceInput(cm.Get(key), action, $"CompositeInputs.{key}", errors);
                            if (Classify(cm.Get(key)) is InputClass c && c != InputClass.Button)
                                errors.Add($"binding '{action}': 'CompositeInputs.{key}' is an analog input (§11.4 Axis); a CompositeInputs slot takes " +
                                           "a digital input (§11.5). Bind a key or button, or bind the analog input under 'Inputs'.");
                        }
                    }
            }
            return errors;
        }

        private static void CheckHoldAndTags(YamlMapping bm, string action, List<string> errors)
        {
            if (bm.Has("HoldThreshold") &&
                !(float.TryParse(Str(bm.Get("HoldThreshold")), NumberStyles.Float, CultureInfo.InvariantCulture, out var hold) &&
                  hold >= 0f && !float.IsInfinity(hold)))
                errors.Add($"binding '{action}': 'HoldThreshold' must be a number of seconds >= 0 (§11.5).");
            if (!bm.Has("Tags")) return;
            if (!(bm.Get("Tags") is YamlMapping tm))
            {
                errors.Add($"binding '{action}': 'Tags' must be a mapping with 'RequiredTags' (§11.5).");
                return;
            }
            foreach (var key in tm.Keys)
                if (key != "RequiredTags")
                    errors.Add($"binding '{action}': unknown Tags field '{key}' (§11.5). Allowed fields: RequiredTags.");
            if (tm.Has("RequiredTags") && !(tm.Get("RequiredTags") is YamlSequence))
                errors.Add($"binding '{action}': 'Tags.RequiredTags' must be a sequence of tag names (§11.5).");
        }

        private static void CheckModifiers(YamlMapping bm, string action, InputPackContext pack, List<string> errors)
        {
            if (!bm.Has("Modifiers")) return;
            if (!(bm.Get("Modifiers") is YamlSequence ms))
            {
                errors.Add($"binding '{action}': 'Modifiers' must be a sequence of Input Modifier names (§11.6).");
                return;
            }
            foreach (var n in ms.Items)
            {
                string name = Str(n);
                if (!pack.TryGetModifier(name, out _, out var why))
                    errors.Add($"binding '{action}': modifier '{name}': {why}.");
            }
        }

        // §11.5: several Inputs are a chord (Digital action) or an axis binding (Axis2D/Axis3D: one entry per
        // component, each a single-axis input, or exactly one entry reporting a vector of that size).
        private static void CheckInputsShape(YamlSequence inputs, string action, InputPackContext pack, List<string> errors)
        {
            int count = inputs.Items.Count;
            bool known = pack.TryGetActionValueType(action, out var vt);
            var classes = inputs.Items.Select(Classify).ToList();
            if (count == 1)
            {
                if (SingleInputKind(known, vt, classes[0], out var why) == null)
                    errors.Add($"binding '{action}': {why}");
                return;
            }
            if (known && vt == InputValueType.Axis1D)
            {
                errors.Add($"binding '{action}': an Axis1D action takes its value from a single entry of 'Inputs' (§11.5); got {count}.");
                return;
            }
            if (known && vt == InputValueType.Digital) return; // chord: every input must be active (non-zero)
            if (classes.Any(c => c == InputClass.Axis2D))
            {
                errors.Add($"binding '{action}': a 2D input (§11.4, e.g. a whole stick or Mouse.Axis) must be the only entry of " +
                           "an axis binding's 'Inputs' (§11.5); bind its X/Y components instead to list several.");
                return;
            }
            if (known)
            {
                int want = vt == InputValueType.Axis2D ? 2 : 3;
                if (count != want)
                    errors.Add($"binding '{action}': an {vt} action's axis binding needs {want} 'Inputs' (X, Y{(want == 3 ? ", Z" : "")}) " +
                               $"or one input reporting a vector (§11.5); got {count}.");
                return;
            }
            // Action not declared in the pack: the inputs must say whether this is a chord or an axis binding.
            int unknown = classes.IndexOf(null);
            if (unknown >= 0)
                errors.Add($"binding '{action}': several 'Inputs' including '{Str((inputs.Items[unknown] as YamlMapping)?.Get("Input"))}', " +
                           "outside the closed catalogue (e.g. Touch or Custom), " +
                           "and the pack does not declare the action's ValueType (§11.2), so a chord cannot be told from an " +
                           "axis binding (§11.5). Add the action to the pack's input_actions file.");
            else if (classes.Any(c => c == InputClass.Button) && classes.Any(c => c == InputClass.Axis))
                errors.Add($"binding '{action}': 'Inputs' mixes buttons and analog (§11.4 Axis) inputs, and the pack does not declare " +
                           "the action's ValueType (§11.2), so a chord cannot be told from an axis binding (§11.5).");
            else if (classes.All(c => c == InputClass.Axis) && count > 3)
                errors.Add($"binding '{action}': an axis binding has at most 3 'Inputs' (X, Y, Z) (§11.5); got {count}.");
        }

        private static readonly string[] BindingFields =
            { "Action", "Inputs", "CompositeInputs", "Modifiers", "Priority", "HoldThreshold", "bIsRebindable", "Tags" };

        private static readonly string[] CompositeSlots = { "Up", "Down", "Left", "Right", "Forward", "Backward" };

        private static readonly string[] DeviceInputFields = { "Device", "Input", "CustomDeviceName" };

        private static bool IsAnalog(YamlNode n)
            => Classify(n) is InputClass c && (c == InputClass.Axis || c == InputClass.Axis2D);

        private static InputClass? Classify(YamlNode n)
            => n is YamlMapping m ? DeviceInputCatalogue.Classify(Str(m.Get("Device")), Str(m.Get("Input"))) : null;

        private static void CheckDeviceInput(YamlNode n, string action, string slot, List<string> errors)
        {
            if (!(n is YamlMapping m))
            {
                errors.Add($"binding '{action}': '{slot}' must be a mapping of shape {{Device, Input}} (§11.5), " +
                           $"e.g. {{Device: Keyboard, Input: Key.W}}; got {Describe(n)}.");
                return;
            }
            foreach (var key in m.Keys)
                if (Array.IndexOf(DeviceInputFields, key) < 0)
                    errors.Add($"binding '{action}': '{slot}' has unknown field '{key}' (§11.5). " +
                               $"Allowed fields: {string.Join(", ", DeviceInputFields)}.");
            if (m.Has("CustomDeviceName"))
                errors.Add($"binding '{action}': 'CustomDeviceName' (§11.5) is not supported yet by the Unity runtime.");
            string device = Str(m.Get("Device"));
            string input = Str(m.Get("Input"));
            if (!DeviceInputCatalogue.IsKnownDevice(device))
            {
                errors.Add($"binding '{action}': '{slot}' " + (device == null ? "missing 'Device'" : $"unknown Device '{device}'") +
                           " (§11.5). Allowed devices (case-sensitive): " + string.Join(", ", DeviceInputCatalogue.Devices) + ".");
                return;
            }
            if (input == null)
            {
                errors.Add($"binding '{action}': '{slot}' missing 'Input' for Device '{device}' (§11.5).");
                return;
            }
            if (DeviceInputCatalogue.IsAllowed(device, input)) return;
            errors.Add($"binding '{action}': '{input}' is not a {device} input in the closed catalogue of " +
                       $"{DeviceInputCatalogue.Source}. Allowed {device} inputs: " +
                       string.Join(", ", DeviceInputCatalogue.NamesOf(device)) +
                       ". Use Device: Custom for other hardware or keys.");
        }

        private static string Describe(YamlNode n)
            => n == null ? "nothing" : n is YamlSequence ? "a sequence" : $"the scalar '{Str(n)}'";

        // ---- Gameplay controller config ----

        public static void PopulateController(GameplayControllerConfig so, YamlMapping m)
        {
            var startingValues = new List<GameplayControllerConfig.StartingAttribute>();
            if (m.Get("AttributeSets") is YamlSequence sets)
            {
                foreach (var item in sets.Items)
                {
                    if (EntryMapping(item, "Name") is YamlMapping sm)
                    {
                        string setName = Str(sm.Get("Name"));
                        if (sm.Get("Attributes") is YamlSequence attrs)
                        {
                            foreach (var a in attrs.Items)
                            {
                                // BaseValue overrides the attribute's DefaultBaseValue; when absent the
                                // set's default applies, so no starting value is recorded.
                                if (a is YamlMapping am && am.Has("BaseValue"))
                                {
                                    startingValues.Add(new GameplayControllerConfig.StartingAttribute
                                    {
                                        SetName = setName,
                                        AttributeName = Str(am.Get("Name")),
                                        BaseValue = F(am, "BaseValue")
                                    });
                                }
                            }
                        }
                    }
                }
            }

            string display = null;
            if (m.Get("Metadata") is YamlMapping meta) display = Str(meta.Get("DisplayName"));

            so.Populate(StrList(m.Get("OwnedTags")), startingValues,
                ParseControllerReplication(Str(m.Get("ReplicationMode"))), display);
            so.SetTeam(Str(m.Get("Team"))); // §4.6 / §17.2: the team every GC created from this configuration is on

            // §4.3 step 6 / §4.6: StartupEffects, by name and Level; the runtime resolves them through RegisterEffect.
            // A controller definition is configuration only (draft.20): saved state such as CurrentValue, grant
            // handles or active flags is not read from it.
            var startup = new List<StartupEffectConfig>();
            if (m.Get("StartupEffects") is YamlSequence active)
            {
                foreach (var item in active.Items)
                {
                    if (!(EntryMapping(item, "EffectClass") is YamlMapping em)) continue;
                    string effectClass = Str(em.Get("EffectClass"));
                    if (string.IsNullOrEmpty(effectClass)) continue;
                    startup.Add(new StartupEffectConfig { EffectClass = effectClass, Level = Mathf.Max(1, I(em, "Level", 1)) });
                }
            }
            so.SetStartupEffects(startup);
        }

        // ---- Scalar helpers ----

        private static string Str(YamlNode n) => YamlParser.AsString(n);
        // Numeric fields are read strictly: an omitted (or null) field takes its schema default, and any other value
        // that is not a finite number (a word, a quoted string, .nan, .inf) is recorded as an import error instead
        // of silently becoming a default. UgasSpecImporter.Build collects them with TakeNumberErrors.
        [ThreadStatic] private static List<string> _numberErrors;

        /// <summary>Clears the numeric field errors recorded on this thread.</summary>
        public static void ResetNumberErrors() => _numberErrors?.Clear();

        /// <summary>Returns and clears the numeric field errors recorded on this thread since the last reset.</summary>
        public static List<string> TakeNumberErrors()
        {
            var taken = _numberErrors ?? new List<string>();
            _numberErrors = null;
            return taken;
        }

        private static void NumberError(string key, YamlNode n, string what)
            => (_numberErrors ??= new List<string>()).Add($"'{key}' is {DescribeNode(n)}; it must be {what}");

        private static string DescribeNode(YamlNode n)
            => n is YamlScalar s ? $"'{s.Raw}'" : n is YamlMapping ? "a mapping" : "a sequence";

        private static double D(YamlMapping m, string key, double fb = 0.0)
        {
            var n = m.Get(key);
            if (YamlParser.IsAbsent(n)) return fb;
            if (YamlParser.TryParseNumber(n, out double v) && !double.IsNaN(v) && !double.IsInfinity(v)) return v;
            NumberError(key, n, "a finite number");
            return fb;
        }

        private static float F(YamlMapping m, string key, float fb = 0f)
        {
            var n = m.Get(key);
            if (YamlParser.IsAbsent(n)) return fb;
            if (YamlParser.TryParseNumber(n, out double v) && !double.IsNaN(v) && !double.IsInfinity((float)v)) return (float)v;
            NumberError(key, n, "a finite number");
            return fb;
        }

        private static int I(YamlMapping m, string key, int fb = 0)
        {
            var n = m.Get(key);
            if (YamlParser.IsAbsent(n)) return fb;
            if (YamlParser.TryParseNumber(n, out double v) && v == Math.Floor(v) && v >= int.MinValue && v <= int.MaxValue) return (int)v;
            NumberError(key, n, "an integer");
            return fb;
        }

        // §9.4.2: a curve point value that is absent or not a number reads as NaN, so the curve is refused (with
        // its point named) by CurveDefinition.Validate like any other non-finite point, and is never imported as 0.
        private static float PointValue(YamlNode n)
            => YamlParser.TryParseNumber(n, out double v) ? (float)v : float.NaN;
        private static bool B(YamlNode n, bool fb = false) => YamlParser.AsBool(n, fb);
        private static List<string> StrList(YamlNode n) => YamlParser.AsStringList(n);

        // ---- Enum parsers (verbatim spec strings) ----

        private static AttributeCategory ParseCategory(string s) => s switch
        {
            "Resource" => AttributeCategory.Resource,
            "Meta" => AttributeCategory.Meta,
            _ => AttributeCategory.Statistic
        };

        private static AttributeReplication ParseReplication(string s) => s switch
        {
            "None" => AttributeReplication.None,
            "OwnerOnly" => AttributeReplication.OwnerOnly,
            _ => AttributeReplication.All
        };

        private static DurationPolicy ParseDuration(string s) => s switch
        {
            "Instant" => DurationPolicy.Instant,
            "Infinite" => DurationPolicy.Infinite,
            _ => DurationPolicy.HasDuration
        };

        private static ExecutionPolicy ParseExecution(string s) => s switch
        {
            "RunInSequence" => ExecutionPolicy.RunInSequence,
            "RunInMerge" => ExecutionPolicy.RunInMerge,
            _ => ExecutionPolicy.RunInParallel
        };

        private static MagnitudeType ParseMagnitudeType(string s) => s switch
        {
            "AttributeBased" => MagnitudeType.AttributeBased,
            "CustomCalculation" => MagnitudeType.CustomCalculation,
            "SetByCaller" => MagnitudeType.SetByCaller,
            _ => MagnitudeType.ScalableFloat
        };

        private static MagnitudeSource ParseSource(string s) => s == "Target" ? MagnitudeSource.Target : MagnitudeSource.Source;

        private static ModifierOp ParseOp(string s) => s switch
        {
            "AddPost" => ModifierOp.AddPost,
            "Multiply" => ModifierOp.Multiply,
            "Override" => ModifierOp.Override,
            _ => ModifierOp.Add
        };

        private static ControllerReplication ParseControllerReplication(string s) => s switch
        {
            "Minimal" => ControllerReplication.Minimal,
            "Full" => ControllerReplication.Full,
            "None" => ControllerReplication.None,
            _ => ControllerReplication.Mixed
        };
    }
}
