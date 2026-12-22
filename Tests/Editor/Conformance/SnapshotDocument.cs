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
    /// can restore. An effect or ability name the data does not have is refused as <c>unknown-reference</c> (§14.4.1),
    /// since the in-memory snapshot holds definitions, not names; the runtime makes every other check. A document it
    /// cannot otherwise express in the runtime's snapshot (a missing field) is reported as refused with no reason.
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

        /// <param name="idOf">The scenario id of a controller, in a scenario with several (README "World saves");
        /// null for one controller, which is <see cref="Owner"/>.</param>
        /// <param name="inWorldSave">The snapshot of a world save (§14.6): its owner and instigators are the InstanceIds
        /// the runtime wrote, and every running record carries its ActivationOrder (§14.3.5).</param>
        /// <param name="activationOrder">A lone snapshot whose running records carry their ActivationOrder: a document
        /// written in the scenario with them, or advanced from one (§14.3.5, §14.5). A lone capture writes none.</param>
        public static Dictionary<string, object> Write(UgasController gc, GCSnapshot snap, Func<UgasController, string> idOf = null, bool inWorldSave = false,
            bool activationOrder = false)
        {
            var doc = new Dictionary<string, object>
            {
                ["Version"] = DocumentVersion,
                ["OwnerActorID"] = inWorldSave ? snap.OwnerActorId : idOf?.Invoke(gc) ?? Owner,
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
                var attr = new Dictionary<string, object> { ["Name"] = a.Name, ["BaseValue"] = (double)a.BaseValue };
                // The CurrentValue copy a capture writes (§14.2), unless an advance removed it (§14.5).
                if (a.CurrentValue is float current) attr["CurrentValue"] = (double)current;
                attrs.Add(attr);
            }
            doc["AttributeSets"] = sets;

            var records = new List<object>();
            for (int i = 0; i < snap.ActiveEffects.Count; i++)
            {
                var r = snap.ActiveEffects[i];
                var d = new Dictionary<string, object>
                {
                    ["Handle"] = r.Handle.ToString(CultureInfo.InvariantCulture),
                    ["EffectClass"] = r.Effect.EffectName,
                    ["DurationPolicy"] = r.HasDuration ? "HasDuration" : "Infinite",
                    ["Level"] = Math.Max(1, r.Level),
                };
                // §14.3.2: another GC is named while it exists; one that no longer exists is not named. A region's
                // instance has no instigator unless another application (the owner's or another GC's) has since merged into it.
                if (inWorldSave)
                {
                    // The runtime names the instigator by its InstanceId; one that no longer exists is not named.
                    if (!r.NoInstigator && r.InstigatorInstanceId != null) d["InstigatorGC"] = r.InstigatorInstanceId;
                }
                else if (r.InstigatorIsOther)
                {
                    if (r.Source is UgasController other && other != null) d["InstigatorGC"] = idOf?.Invoke(other) ?? other.name;
                }
                else if (r.NoInstigator) { }
                else if (r.Source == null || ReferenceEquals(r.Source, gc)) d["InstigatorGC"] = idOf?.Invoke(gc) ?? Owner;
                else if (r.Source is UgasController other) d["InstigatorGC"] = idOf?.Invoke(other) ?? other.name;
                // §14.3.2: the ability that applied the instance, whenever one did.
                if (r.SourceAbility != null) d["SourceAbility"] = r.SourceAbility;
                if (r.SourceLastValues != null && r.SourceLastValues.Count > 0)
                {
                    var kept = new Dictionary<string, object>();
                    foreach (var kv in r.SourceLastValues) kept[kv.Key] = (double)kv.Value;
                    d["SourceLastValues"] = kept;
                }
                if ((inWorldSave || activationOrder) && r.ActivationOrder is long order && (!r.ExecutionPolicyState.HasValue || r.ExecutionPolicyState.Value.QueueIndex == 0))
                    d["ActivationOrder"] = order;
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
                // §9.8 / §14.3: the handles of the grants a running instance holds.
                if (r.GrantHandles != null && r.GrantHandles.Count > 0)
                {
                    var held = new List<object>();
                    foreach (var h in r.GrantHandles) held.Add(h.Value.ToString(CultureInfo.InvariantCulture));
                    d["GrantHandles"] = held;
                }
                // §14.3.6: the instance's effect stream, exactly when its effect has an execution.
                if (r.Stream is Jbltx.Ugas.Prediction.StreamState recordStream) d["Stream"] = WriteStream(recordStream);
                // §14.3 CapturedAttributes: the value each Snapshot AttributeBased magnitude read, by side then name.
                var captured = WriteCaptured(r);
                if (captured != null) d["CapturedAttributes"] = captured;
                records.Add(d);
            }
            doc["ActiveEffects"] = records;

            // The grants no instance holds, in grant order, with the handles the runtime issued (§8.1, §14.2).
            var grants = new List<object>();
            for (int i = 0; i < snap.GrantedAbilities.Count; i++)
            {
                var g = snap.GrantedAbilities[i];
                if (g.Ability == null) continue;
                var gd = new Dictionary<string, object>
                {
                    ["AbilityClass"] = g.Ability.AbilityName,
                    ["Level"] = Math.Max(1, g.Level),
                    ["Handle"] = g.Handle.Value.ToString(CultureInfo.InvariantCulture),
                };
                if (!string.IsNullOrEmpty(g.InputID)) gd["InputID"] = g.InputID;
                grants.Add(gd);
            }
            doc["GrantedAbilities"] = grants;
            // §14.2 region memberships, by region Name (§17.4).
            if (snap.Regions.Count > 0)
            {
                var regions = new List<object>();
                foreach (var m in snap.Regions)
                {
                    var applied = new List<object>();
                    if (m.AppliedEffects != null) foreach (var h in m.AppliedEffects) applied.Add(h.ToString(CultureInfo.InvariantCulture));
                    regions.Add(new Dictionary<string, object> { ["Region"] = m.Region.Definition.RegionName, ["AppliedEffects"] = applied });
                }
                doc["Regions"] = regions;
            }
            // §14.3.6: the controller stream.
            if (snap.Stream is Jbltx.Ugas.Prediction.StreamState controllerStream) doc["Stream"] = WriteStream(controllerStream);
            if (snap.CaptureTimestamp is double timestamp) doc["CaptureTimestamp"] = timestamp;
            if (snap.LastEffectHandle != 0) doc["LastEffectHandle"] = snap.LastEffectHandle.ToString(CultureInfo.InvariantCulture);
            if (snap.LastGrantHandle != 0) doc["LastGrantHandle"] = snap.LastGrantHandle.ToString(CultureInfo.InvariantCulture);
            return doc;
        }

        // §14.3 CapturedAttributes: the Current Value each Snapshot AttributeBased magnitude read, as the record kept it
        // (§14.3.2). A record that kept none (built in code) falls back to inverting its captured magnitude,
        // (value + PreMultiplyAdditive) × Coefficient + PostMultiplyAdditive (§9.4.2). A capture frozen from a live
        // magnitude is not one (its values are SourceLastValues, §14.3.2).
        private static Dictionary<string, object> WriteCaptured(ActiveEffectRecord r)
        {
            if (r.CapturedMagnitudes == null && r.CapturedValues == null) return null;
            var mods = r.Effect.Modifiers;
            Dictionary<string, object> source = null, target = null;
            for (int m = 0; m < mods.Count; m++)
            {
                var mag = mods[m].Magnitude;
                if (mag.Type != MagnitudeType.AttributeBased || !mag.Snapshot) continue;
                double value;
                if (r.CapturedValues != null && m < r.CapturedValues.Length && !float.IsNaN(r.CapturedValues[m]))
                    value = r.CapturedValues[m];
                else if (r.CapturedMagnitudes != null && m < r.CapturedMagnitudes.Length && !float.IsNaN(r.CapturedMagnitudes[m]))
                {
                    float coeff = mag.Coefficient == 0f ? 1f : mag.Coefficient;
                    value = (r.CapturedMagnitudes[m] - mag.PostMultiplyAdditive) / (double)coeff - mag.PreMultiplyAdditive;
                }
                else continue;
                var side = mag.Source == MagnitudeSource.Source ? (source ??= new Dictionary<string, object>()) : (target ??= new Dictionary<string, object>());
                side[mag.BackingAttribute] = value;
            }
            if (source == null && target == null) return null;
            var d = new Dictionary<string, object>();
            if (source != null) d["Source"] = source;
            if (target != null) d["Target"] = target;
            return d;
        }

        // The captured magnitudes a record's CapturedAttributes give: each Snapshot AttributeBased magnitude the
        // instance holds is evaluated on the saved value of its side (§9.4.2, §14.4).
        private static float[] ReadCaptured(GameplayEffectDefinition effect, Dictionary<string, object> captured, string where, out float[] values)
        {
            var mods = effect.Modifiers;
            var magnitudes = new float[mods.Count];
            values = new float[mods.Count];
            bool any = false;
            for (int m = 0; m < mods.Count; m++)
            {
                magnitudes[m] = float.NaN;
                values[m] = float.NaN;
                var mag = mods[m].Magnitude;
                if (mag.Type != MagnitudeType.AttributeBased || !mag.Snapshot
                    || (effect.IsPeriodic && mods[m].Operation != Jbltx.Ugas.Kernel.ModifierOp.Multiply)) continue; // held as a Current-Value modifier
                if (!(captured.TryGetValue(mag.Source == MagnitudeSource.Source ? "Source" : "Target", out var so) && so is Dictionary<string, object> side)
                    || !side.TryGetValue(mag.BackingAttribute, out var v) || v == null) continue;
                float coeff = mag.Coefficient == 0f ? 1f : mag.Coefficient;
                values[m] = (float)Scenario.Num(v);
                magnitudes[m] = (values[m] + mag.PreMultiplyAdditive) * coeff + mag.PostMultiplyAdditive;
                any = true;
            }
            if (!any) values = null;
            return any ? magnitudes : null;
        }

        // §9.5.1 StreamState: State and Increment as unsigned decimal text, never JSON numbers.
        private static Dictionary<string, object> WriteStream(Jbltx.Ugas.Prediction.StreamState stream) => new Dictionary<string, object>
        {
            ["Profile"] = stream.Profile,
            ["State"] = stream.State.ToString(CultureInfo.InvariantCulture),
            ["Increment"] = stream.Increment.ToString(CultureInfo.InvariantCulture),
            ["Draws"] = (long)stream.Draws,
        };

        // A document's StreamState. A State or Increment that is not unsigned 64-bit decimal text (above 2^64 − 1, say) is
        // malformed (§14.4.1); the runtime checks the profile and the increment's parity.
        private static Jbltx.Ugas.Prediction.StreamState ReadStream(object o, string where)
        {
            var d = o as Dictionary<string, object> ?? throw new SnapshotRefusedException("malformed", $"{where} is not an object (§9.5.1)");
            ulong U64(string key)
            {
                var text = Required(d, key, where) as string;
                if (text == null || !ulong.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out var v))
                    throw new SnapshotRefusedException("malformed", $"{where} {key} is not an unsigned 64-bit decimal (§9.5.1, §14.4.1)");
                return v;
            }
            string profile = Required(d, "Profile", where) as string ?? throw new SnapshotRefusedException("malformed", $"{where} Profile is not text");
            ulong state = U64("State");
            ulong increment = U64("Increment");
            double draws = Scenario.Num(Required(d, "Draws", where));
            if (draws < 0 || draws != Math.Floor(draws)) throw new SnapshotRefusedException("malformed", $"{where} Draws is not a count");
            return new Jbltx.Ugas.Prediction.StreamState(profile, state, increment, (ulong)draws);
        }

        // A document's grant handle (decimal text, §14.2) as the runtime's handle; its constructor is internal.
        private static readonly ConstructorInfo GrantHandleCtor = typeof(AbilitySpecHandle).GetConstructor(
            BindingFlags.Instance | BindingFlags.NonPublic, null, new[] { typeof(ulong) }, null);

        private static ulong HandleNumber(object text) =>
            text is string str ? ulong.Parse(str, CultureInfo.InvariantCulture) : (ulong)Scenario.Num(text);

        private static AbilitySpecHandle GrantHandle(object text) =>
            (AbilitySpecHandle)GrantHandleCtor.Invoke(new object[] { HandleNumber(text) });

        /// <param name="controllerById">The live controller a document's <c>InstigatorGC</c> names, or null when it names
        /// none (§14.3.2); null for a world of one controller.</param>
        /// <param name="regionByName">The live region a document's <c>Regions</c> entry names (§17.4); a document with
        /// memberships and no resolver is unmappable rather than read without them.</param>
        /// <param name="inWorldSave">A snapshot of a world save (§14.6): <paramref name="gc"/> is null, instigators are kept
        /// as InstanceIds for the runtime to resolve, ActivationOrder is read, and a region the resolver does not know is
        /// passed on as none for the runtime to refuse (unknown-reference).</param>
        public static GCSnapshot Read(Dictionary<string, object> doc, World world, UgasController gc,
            Func<string, UgasController> controllerById = null, Func<string, Jbltx.Ugas.Spatial.SpatialRegion> regionByName = null,
            bool inWorldSave = false)
        {
            // §14.2: a document without a field the schema gc_snapshot requires is refused as malformed (§14.4.1).
            foreach (var field in RequiredFields)
                if (!doc.TryGetValue(field, out var v) || v == null)
                    throw new SnapshotRefusedException("malformed", $"the document has no {field} (§14.2)");
            int version = (int)Scenario.Num(Required(doc, "Version", "the document"));
            string owner = Required(doc, "OwnerActorID", "the document") as string;
            // The document names the controller by its scenario id; the runtime knows it by its own identity.
            var ownerGc = gc != null ? controllerById?.Invoke(owner) : null;
            bool ofGc = gc != null && (ownerGc != null ? ownerGc == gc : owner == Owner);
            var snap = new GCSnapshot
            {
                // The runtime numbers its own in-memory format: this specification's Version 1 is the one it reads
                // now; any other is passed on, and the runtime refuses what it does not read.
                Version = version == DocumentVersion ? GCSnapshot.CurrentVersion : version,
                OwnerActorId = ofGc ? gc.name : owner,
                AttributeSets = new List<string>(),
            };

            foreach (var o in List(Required(doc, "AttributeSets", "the document")))
            {
                var set = (Dictionary<string, object>)o;
                string setName = (string)Required(set, "Name", "an AttributeSets entry");
                snap.AttributeSets.Add(setName);
                foreach (var a in List(Required(set, "Attributes", $"set '{setName}'")))
                {
                    var am = (Dictionary<string, object>)a;
                    snap.Attributes.Add(new AttributeState
                    {
                        Set = setName,
                        Name = (string)Required(am, "Name", $"an attribute of set '{setName}'"),
                        BaseValue = (float)Scenario.Num(Required(am, "BaseValue", $"an attribute of set '{setName}'")),
                        CurrentValue = am.TryGetValue("CurrentValue", out var cv) && cv != null ? (float)Scenario.Num(cv) : (float?)null,
                    });
                }
            }

            int instigator = gc != null ? InstanceId(gc) : 0;
            foreach (var o in List(Required(doc, "ActiveEffects", "the document")))
            {
                var r = (Dictionary<string, object>)o;
                string name = (string)Required(r, "EffectClass", "a record");
                var effect = world.Effects.TryGetValue(name, out var def) ? def : gc?.ResolveEffect(name);
                // The document names an effect the data does not have (§14.4.1).
                if (effect == null) throw new SnapshotRefusedException("unknown-reference", $"no effect named '{name}'");
                var record = new ActiveEffectRecord
                {
                    Handle = (int)HandleNumber(Required(r, "Handle", $"record '{name}'")),
                    Effect = effect,
                    Level = (int)Scenario.Num(Required(r, "Level", $"record '{name}'")),
                    HasDuration = (string)Required(r, "DurationPolicy", $"record '{name}'") == "HasDuration",
                    RemainingDuration = r.TryGetValue("RemainingDuration", out var rd) ? Scenario.Num(rd) : 0.0,
                    InstanceCount = 1,
                    InstigatorId = instigator,
                };
                if (inWorldSave && r.TryGetValue("InstigatorGC", out var named) && named is string namedGc) record.InstigatorInstanceId = namedGc;
                // §14.3.5: optional in a lone snapshot, for all its running records or none; a restore of one does not read it.
                if (r.TryGetValue("ActivationOrder", out var ao) && ao != null) record.ActivationOrder = (long)Scenario.Num(ao);
                // §14.3.2: InstigatorGC names the owner (self-applied) or another GC, which is bound when it exists.
                if (r.TryGetValue("InstigatorGC", out var ig) && ig is string instigatorGc && instigatorGc != owner)
                {
                    record.InstigatorIsOther = true;
                    var other = controllerById?.Invoke(instigatorGc);
                    if (other != null && other != gc) record.Source = other;
                }
                if (r.TryGetValue("SourceAbility", out var sa) && sa is string sourceAbility) record.SourceAbility = sourceAbility;
                if (r.TryGetValue("SourceLastValues", out var sl) && sl is Dictionary<string, object> lastValues && lastValues.Count > 0)
                {
                    var values = new Dictionary<string, float>();
                    foreach (var kv in lastValues) values[kv.Key] = (float)Scenario.Num(kv.Value);
                    record.SourceLastValues = values;
                    // An instigator that no longer exists is not named (Write): kept values still mark another GC.
                    if (!r.ContainsKey("InstigatorGC")) record.InstigatorIsOther = true;
                }
                // §14.3.2: absent InstigatorGC with no kept values: the instance has none, never read as self-applied.
                else if (!r.ContainsKey("InstigatorGC")) record.NoInstigator = true;
                record.HasPeriodicState = r.ContainsKey("PeriodicState");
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
                if (r.TryGetValue("CapturedAttributes", out var ca) && ca is Dictionary<string, object> capturedAttributes)
                {
                    record.CapturedMagnitudes = ReadCaptured(effect, capturedAttributes, $"record '{name}'", out var capturedValues);
                    record.CapturedValues = capturedValues;
                }
                // §14.3.6: the record's stream; the runtime refuses a record of an effect with an execution without one.
                record.HasStream = r.ContainsKey("Stream");
                if (r.TryGetValue("Stream", out var st) && st != null) record.Stream = ReadStream(st, $"record '{name}' Stream");
                if (r.TryGetValue("GrantHandles", out var gh) && gh is List<object> held)
                {
                    record.GrantHandles = new List<AbilitySpecHandle>();
                    foreach (var h in held) record.GrantHandles.Add(GrantHandle(h));
                }
                snap.ActiveEffects.Add(record);
            }

            foreach (var o in List(Required(doc, "GrantedAbilities", "the document")))
            {
                var g = (Dictionary<string, object>)o;
                string name = (string)Required(g, "AbilityClass", "a grant");
                if (!world.Abilities.TryGetValue(name, out var ability)) throw new SnapshotRefusedException("unknown-reference", $"no ability named '{name}'");
                snap.GrantedAbilities.Add(new AbilityGrant
                {
                    Ability = ability,
                    Level = (int)Scenario.Num(Required(g, "Level", $"grant '{name}'")),
                    InputID = g.TryGetValue("InputID", out var input) ? (string)input : null,
                    Handle = g.TryGetValue("Handle", out var gh) ? GrantHandle(gh) : AbilitySpecHandle.Invalid,
                });
            }
            // §14.2 region memberships, by region Name (§17.4).
            if (doc.TryGetValue("Regions", out var rg) && rg is List<object> memberships && memberships.Count > 0)
            {
                if (regionByName == null) throw new Unmappable("the document lists region memberships and no region resolver was given");
                foreach (var o in memberships)
                {
                    var m = (Dictionary<string, object>)o;
                    string regionName = (string)Required(m, "Region", "a Regions entry");
                    var region = regionByName(regionName);
                    if (region == null && !inWorldSave) throw new Unmappable($"no region named '{regionName}'");
                    var applied = new List<int>();
                    foreach (var h in List(Required(m, "AppliedEffects", $"region '{regionName}'"))) applied.Add((int)HandleNumber(h));
                    snap.Regions.Add(new RegionMembership { Region = region, AppliedEffects = applied });
                }
            }
            if (doc.TryGetValue("Stream", out var cs) && cs != null) snap.Stream = ReadStream(cs, "the document's Stream");
            if (doc.TryGetValue("CaptureTimestamp", out var ts) && ts != null) snap.CaptureTimestamp = Scenario.Num(ts);
            if (doc.TryGetValue("LastGrantHandle", out var last) && last != null) snap.LastGrantHandle = HandleNumber(last);
            if (doc.TryGetValue("LastEffectHandle", out var lastEffect) && lastEffect != null) snap.LastEffectHandle = (int)HandleNumber(lastEffect);
            return snap;
        }

        private static readonly string[] RequiredFields = { "Version", "OwnerActorID", "AttributeSets", "ActiveEffects", "GrantedAbilities" };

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
            // A scene scenario's save is a world save (§14.6): a check reads it whole, or one instance's snapshot.
            if (doc.ContainsKey("Instances")) { WorldSaveDocument.Compare(x, doc, where, failures); return; }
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
            if (x.TryGetValue("copies", out var cp))
            {
                // Whether the document holds CurrentValue copies (14.2, 14.5).
                bool copies = false;
                foreach (var s in (List<object>)doc["AttributeSets"])
                    foreach (var a in (List<object>)((Dictionary<string, object>)s)["Attributes"])
                        copies |= ((Dictionary<string, object>)a).ContainsKey("CurrentValue");
                if (!(cp is bool wc) || wc != copies) failures.Add($"{where} copies: expected {MiniJson.Write(cp)}, got {copies}");
            }
            if (x.TryGetValue("activation_order", out var ao))
            {
                // Every running record carries an ActivationOrder, or none does (14.3.5).
                bool any = false, all = true;
                foreach (Dictionary<string, object> r in (List<object>)doc["ActiveEffects"])
                {
                    if (QueueIndex(r) != 0) continue;
                    any = true;
                    all &= r.ContainsKey("ActivationOrder");
                }
                bool given = any && all;
                if (!(ao is bool wa) || wa != given) failures.Add($"{where} activation_order: expected {MiniJson.Write(ao)}, got {given}");
            }
            if (x.TryGetValue("last_handles", out var lh))
            {
                // LastEffectHandle and LastGrantHandle; null means absent (14.5).
                var wantHandles = (Dictionary<string, object>)lh;
                foreach (var (key, member) in new[] { ("effect", "LastEffectHandle"), ("grant", "LastGrantHandle") })
                {
                    if (!wantHandles.TryGetValue(key, out var wv)) continue;
                    doc.TryGetValue(member, out var hv);
                    bool ok = wv == null ? hv == null
                        : hv != null && decimal.TryParse(Convert.ToString(hv, CultureInfo.InvariantCulture), NumberStyles.Any, CultureInfo.InvariantCulture, out var hd)
                          && hd == Convert.ToDecimal(wv, CultureInfo.InvariantCulture);
                    if (!ok) failures.Add($"{where} last_handles: expected {member} {MiniJson.Write(wv)}, got {(hv == null ? "none" : MiniJson.Write(hv))}");
                }
            }
            if (x.TryGetValue("capture_timestamp", out var ct))
            {
                doc.TryGetValue("CaptureTimestamp", out var hc);
                if ((ct == null) != (hc == null) || (ct != null && !ObservationCompare.NumberEquals(ct, hc, ObservationCompare.Tolerance)))
                    failures.Add($"{where} capture_timestamp: expected {MiniJson.Write(ct)}, got {(hc == null ? "none" : MiniJson.Write(hc))}");
            }
            if (x.TryGetValue("stream", out var st))
            {
                doc.TryGetValue("Stream", out var hs);
                StreamCheck(st, hs, $"{where} stream", failures);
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
                "PeriodicState", "ExecutionPolicyState", "CapturedAttributes", "SetByCallerMagnitudes", "Stream", "GrantHandles", "SourceLastValues" };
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
                    if (f == "Stream")
                    {
                        // Left out asserts nothing; null asserts the record has none.
                        if (hasW) StreamCheck(wv, gv, $"{where} effects[{i}].Stream", failures);
                        continue;
                    }
                    // SourceLastValues left out asserts nothing (core README `saved`).
                    if (f == "SourceLastValues" && !hasW) continue;
                    if (!hasW && !hasG) continue;
                    bool differs = hasW != hasG;
                    if (!differs && f == "GrantHandles")
                        // A count: the handle numbers are the runtime's.
                        differs = !(gv is List<object> held) || !ObservationCompare.NumberEquals(wv, held.Count, 0);
                    else if (!differs)
                        differs = ObservationCompare.Diff(wv, gv, "." + f, IntegerFields) != null;
                    if (differs)
                        failures.Add($"{where} effects[{i}].{f}: expected {(hasW ? MiniJson.Write(wv) : "none")}, got {(hasG ? MiniJson.Write(gv) : "none")}");
                }
            }
        }

        // Record fields that are integers, compared exactly as the spec's runner does; every other number within the tolerance.
        private static readonly HashSet<string> IntegerFields = new HashSet<string> { "Level", "ExecutionCount", "QueueIndex" };

        // A Stream check: null asserts there is none; an object its State (decimal text) and Draws, exactly.
        private static void StreamCheck(object want, object have, string where, List<string> failures)
        {
            if (want == null)
            {
                if (have != null) failures.Add($"{where}: expected none, got {MiniJson.Write(have)}");
                return;
            }
            var w = (Dictionary<string, object>)want;
            if (!(have is Dictionary<string, object> h)) { failures.Add($"{where}: missing, expected {MiniJson.Write(want)}"); return; }
            h.TryGetValue("State", out var hs);
            if (!Equals(hs as string, w["State"] as string))
                failures.Add($"{where}.State: expected {MiniJson.Write(w["State"])}, got {(hs == null ? "none" : MiniJson.Write(hs))}");
            h.TryGetValue("Draws", out var hd);
            if (hd == null || !ObservationCompare.NumberEquals(w["Draws"], hd, 0))
                failures.Add($"{where}.Draws: expected {MiniJson.Write(w["Draws"])}, got {(hd == null ? "none" : MiniJson.Write(hd))}");
        }

        private static double QueueIndex(Dictionary<string, object> record) =>
            record.TryGetValue("ExecutionPolicyState", out var p) && p is Dictionary<string, object> d && d.TryGetValue("QueueIndex", out var q) && q != null
                ? Convert.ToDouble(q, CultureInfo.InvariantCulture) : 0;
    }
}
