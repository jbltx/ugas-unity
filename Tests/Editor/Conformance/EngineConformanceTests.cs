using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Jbltx.Ugas.Tests.Editor.Conformance
{
    /// <summary>
    /// The engine conformance scenarios (series E: several controllers, AttributeBased magnitudes read
    /// from another controller, ability activation), replayed from the vendored corpus
    /// (<c>ci/conformance~/spec/conformance/engine</c>) or from <c>UGAS_ENGINE_CORPUS</c>. Each scenario runs with
    /// landing steps, then with small fixed steps and one large jump, which must observe the same.
    /// Observations go to <c>engine-observed.json</c> for the spec's <c>run_core_conformance.py --results</c>.
    /// </summary>
    [TestFixture]
    [Category("EngineConformance")]
    public class EngineConformanceTests
    {
        private static readonly SortedDictionary<string, object> Observed = new SortedDictionary<string, object>(StringComparer.Ordinal);

        /// <summary>Scenario id → why it fails today. Remove an entry when its fix lands.</summary>
        internal static readonly Dictionary<string, string> KnownFailures = new Dictionary<string, string>
        {
            // Effect grants (draft.21, §9.8): grant handles, InputID fan-out and RemoveAbility(handle) are in; effects grant nothing yet

            // Controller destruction (draft.22)
            ["E38-removal-cancels-the-activation-before-the-effect-tags-leave"] = "the runtime has no WaitAny task (§10.7), so Strike's wait on a delay or on Item.Sword leaving completes at once and Hit lands at 2",
            ["E53-a-destroyed-controller-removes-its-queue-and-starts-nothing"] = "the runtime has no §4.3 destruction request: a `destroy` entry is not made, so the controller keeps running and later calls on it are not rejected",
            ["E54-a-live-source-keeps-its-value-after-the-attempts-are-cancelled"] = "the runtime has no §4.3 destruction request: a `destroy` entry is not made, so the controller keeps running and later calls on it are not rejected",
            ["E55-a-supplied-target-that-no-longer-exists"] = "the runtime has no §4.3 destruction request: a `destroy` entry is not made, so the controller keeps running and later calls on it are not rejected",
            ["E56-calls-on-a-destroyed-controller-change-nothing"] = "the runtime has no §4.3 destruction request: a `destroy` entry is not made, so the controller keeps running and later calls on it are not rejected",
            ["E57-a-destruction-does-not-reorder-the-others"] = "the runtime has no §4.3 destruction request: a `destroy` entry is not made, so the controller keeps running and later calls on it are not rejected",

            // Kept source values (draft.22)
            ["E59-a-record-without-the-kept-source-value-is-refused"] = "the runtime's snapshot has no SourceLastValues (§14.3.2): the load is not refused for a missing one, and a refusal carries no §14.4.1 reason",
            ["E60-a-loaded-record-reads-the-kept-source-value"] = "the runtime's snapshot has no SourceLastValues (§14.3.2): a loaded record reads the live source, not the kept value",
            ["E61-an-advance-refuses-a-record-without-the-kept-source-value"] = "the runtime has no offline advance (§14.5) and no SourceLastValues (§14.3.2): no advance outcome is observed",

            // Random streams of several controllers and of activations, world saves (draft.24)
            ["E62-an-activation-seeds-its-effects"] = "the runtime has no per-controller or per-activation streams (§9.5, §9.5.1): it draws one stream per execution from RandomSeed",
            ["E63-an-activation-without-a-seed-takes-one-from-its-controller"] = "the runtime has no per-controller or per-activation streams (§9.5, §9.5.1): it draws one stream per execution from RandomSeed",
            ["E64-an-effect-on-another-controller-takes-its-seed-from-the-activation"] = "the runtime has no per-controller or per-activation streams (§9.5, §9.5.1): it draws one stream per execution from RandomSeed",
            ["E65-a-load-ends-the-ability-and-keeps-the-streams-of-its-effects"] = "a save holds no ability in progress (§14.2): the runtime's restore leaves the ability active, and it has no effect streams (§9.5)",
            ["E66-a-region-effect-takes-its-seed-from-the-controller-it-lands-on"] = "the runtime has no per-controller or per-activation streams (§9.5, §9.5.1): it draws one stream per execution from RandomSeed",
            ["E67-an-attempt-whose-commit-fails-draws-nothing"] = "the runtime has no per-controller or per-activation streams (§9.5, §9.5.1): it draws one stream per execution from RandomSeed",
            ["E69-a-saved-state-with-a-cycle-is-refused"] = "the runtime's load checks no dependency cycle across records (§9.4.2, §14.4.1): the document is loaded",
            ["E70-a-world-save-lists-every-instance-with-its-anchor-and-the-clock"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E71-a-restored-membership-holds-its-tag-and-the-exit-removes-its-instance"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E72-a-region-effect-that-expired-inside-stays-expired-after-a-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E73-a-failed-region-application-is-not-retried-by-a-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E74-a-region-effect-still-reads-its-target-after-a-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E75-a-world-load-ranks-the-instances-of-all-controllers-by-activation-order"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E76-source-and-target-captures-of-one-name-are-saved-apart"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E77-a-world-save-holds-the-whole-world-as-if-its-abilities-were-cancelled"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E78-a-world-save-holds-each-controllers-streams-and-a-load-continues-them"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E79-an-instance-loaded-without-a-stream-has-the-stream-of-its-seed"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E80-a-world-load-puts-a-played-world-back-at-its-save"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E81-a-load-creates-what-the-save-lists-and-nothing-else"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E82-an-entry-without-a-position-restores-an-instance-with-no-anchor"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E83-an-advance-removes-the-copies-of-every-snapshot"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E84-records-that-start-in-the-gap-rank-across-controllers-as-live"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E85-the-list-of-a-world-save-is-one-list-in-activation-order"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E86-a-region-effect-that-expires-in-the-gap-leaves-its-membership"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E87-an-instance-listed-twice-refuses-the-world-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E88-a-snapshot-of-another-owner-refuses-the-world-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E89-a-running-record-without-activation-order-refuses-the-world-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E90-an-activation-order-used-twice-refuses-the-world-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E91-a-negative-time-refuses-the-world-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E92-a-world-save-of-another-version-is-refused"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E93-a-scene-the-data-does-not-have-refuses-the-world-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E94-an-entry-that-names-no-placement-and-no-controller-refuses-the-world-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E95-a-controller-the-data-does-not-have-refuses-the-world-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E96-a-region-that-is-not-of-the-scene-refuses-the-world-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E97-a-cycle-across-two-controllers-refuses-the-world-load"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E98-the-copies-of-a-world-save-are-checked-once-the-world-is-restored"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E99-an-advance-of-a-world-save-checks-each-instance-against-its-configuration"] = "the runtime has no world save (§14.6): a scene scenario's `save`, `restore`, `load` and `advance` are not made",
            ["E101-a-restored-record-is-linked-to-the-instigator-that-exists"] = "the runtime's snapshot has no SourceLastValues (§14.3.2): the saved record does not keep the value it reads of its instigator",

            // Area applications, scene unload (draft.25)
            ["E102-an-area-application-is-made-target-by-target"] = "the runtime has no area application (§17.3, ApplyGameplayEffectInArea §4.5): an effect with an `Area` is applied as an ordinary application to its target",
            ["E103-an-area-application-with-no-target-is-made"] = "the runtime has no area application (§17.3, ApplyGameplayEffectInArea §4.5): an effect with an `Area` is applied as an ordinary application to its target",
            ["E104-each-target-is-hit-in-the-name-of-the-instigator"] = "the runtime has no area application (§17.3, ApplyGameplayEffectInArea §4.5): an effect with an `Area` is applied as an ordinary application to its target",
            ["E105-each-application-is-whole-before-the-next"] = "the runtime has no area application (§17.3, ApplyGameplayEffectInArea §4.5): an effect with an `Area` is applied as an ordinary application to its target",
            ["E106-the-origin-is-the-controller-the-effect-is-applied-to"] = "the runtime has no area application (§17.3, ApplyGameplayEffectInArea §4.5): an effect with an `Area` is applied as an ordinary application to its target",
            ["E107-no-anchor-no-area"] = "the runtime has no area application (§17.3, ApplyGameplayEffectInArea §4.5): an effect with an `Area` is applied as an ordinary application to its target",
            ["E108-a-radius-read-from-the-target-reads-the-controller-applied-to"] = "the runtime has no area application (§17.3, ApplyGameplayEffectInArea §4.5): an effect with an `Area` is applied as an ordinary application to its target",
            ["E109-a-startup-area-effect-sees-who-exists-then"] = "the runtime has no area application (§17.3): a startup effect with an `Area` is applied to its own controller only",
            ["E110-a-cost-or-cooldown-with-an-area-refuses-the-grant"] = "the runtime does not refuse a `Cost` or `Cooldown` effect with an `Area` (§17.3, authoring error since draft.25): the grant is made and activates",
            ["E111-a-region-that-applies-an-area-effect-refuses-the-scene"] = "the runtime does not refuse a region whose `AppliedEffects` names an effect with an `Area` (§17.3, authoring error since draft.25): the scene loads",
            ["E112-a-cone-points-where-the-instigator-faces"] = "the runtime has no area application (§17.3, ApplyGameplayEffectInArea §4.5): an effect with an `Area` is applied as an ordinary application to its target",
            ["E113-a-task-that-applies-an-area-effect-makes-one-area-application-per-controller"] = "the runtime has no area application (§17.3): a task's effect with an `Area` is applied once per selected controller, to it alone",
            ["E114-an-area-application-draws-one-seed-for-each-target-it-applies-to"] = "the runtime has no area application (§17.3) and no per-controller streams (§9.5 rule 4): seeds are not drawn per target",
            ["E115-an-activation-s-area-application-draws-its-seeds-in-target-order"] = "the runtime has no area application (§17.3) and no per-activation streams (§9.5 rule 4): seeds are not drawn per target in order",
            ["E116-the-controller-applied-to-is-not-tested"] = "the runtime has no area application (§17.3, ApplyGameplayEffectInArea §4.5): an effect with an `Area` is applied as an ordinary application to its target",
            ["E117-an-unload-destroys-the-instances-of-the-scene-s-placements"] = "the runtime has no scene unload or host detach (§18.3): an `unload` entry is not made, and a detached placement is not expressible",
            ["E118-a-world-load-brings-back-an-unloaded-scene"] = "the runtime has no scene unload (§18.3) and no world save (§14.6): the `unload` and the world load are not made",
        };

        public static IEnumerable<string> ScenarioIds() => CorpusPaths.ManifestIds(CorpusPaths.EngineDir);

        [OneTimeSetUp]
        public void ClearObserved() => Observed.Clear();

        [OneTimeTearDown]
        public void WriteObserved()
        {
            if (Observed.Count == 0) return;
            string file = CorpusPaths.EngineObservedOut;
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllText(file, MiniJson.Write(Observed.ToDictionary(kv => kv.Key, kv => kv.Value)));
            UnityEngine.Debug.Log($"[UGAS engine conformance] wrote {Observed.Count} scenarios to {file}");
        }

        [TestCaseSource(nameof(ScenarioIds))]
        public void Scenario(string id)
        {
            var s = Conformance.Scenario.LoadEngine(id);
            var failures = new List<string>();
            var notes = new List<string>();
            List<object> landing;
            try
            {
                using (var world = WorldBuilder.Build(s, CorpusPaths.EnginePackRoot))
                {
                    landing = ScenarioDriver.Run(s, world, StepMode.Landing);
                    Observed[id] = landing;
                    foreach (var mode in new[] { StepMode.Fixed, StepMode.Jump })
                    {
                        var other = ScenarioDriver.Run(s, world, mode);
                        for (int i = 0; i < s.Expect.Count; i++)
                        {
                            string diff = ObservationCompare.Diff(landing[i], other[i]);
                            if (diff != null) failures.Add($"expect[{i}] {mode} run differs from Landing{diff}");
                        }
                    }
                    foreach (var u in world.Unsupported) notes.Add($"not expressible in this runtime: {u}");
                }
            }
            catch (Exception e) when (KnownFailures.TryGetValue(id, out var thrown))
            {
                // The driver cannot run a scenario that needs a missing feature to the end (e.g. a world load that
                // creates a controller a later entry names). The runner still reads one observation per expectation.
                Observed[id] = new List<object>(new object[s.Expect.Count]);
                Assert.Ignore($"Known failure: {thrown}\n{e.Message}");
                return;
            }

            for (int i = 0; i < s.Expect.Count; i++)
                ObservationCompare.Expectation(s.Expect[i], landing[i], $"expect[{i}] {s.Expect[i]["check"]}", failures);

            if (failures.Count > 0) failures.AddRange(notes);
            string report = string.Join("\n", failures);
            if (KnownFailures.TryGetValue(id, out var reason))
            {
                if (failures.Count == 0) Assert.Fail($"{id} passes now: remove it from KnownFailures ({reason})");
                Assert.Ignore($"Known failure: {reason}\n{report}");
            }
            if (failures.Count > 0) Assert.Fail(report);
        }

        /// <summary>
        /// <c>cancel_at</c> cancels the attempt its entry started (README "Engine parts"): an attempt that ended
        /// and was followed by another activation is not cancelled through the later one.
        /// </summary>
        [Test]
        public void CancelAtIgnoresALaterAttempt()
        {
            string file = Path.Combine(Path.GetTempPath(), "ugas-cancel-at-later-attempt.json");
            File.WriteAllText(file, @"{
  ""id"": ""driver-cancel-at-later-attempt"",
  ""series"": ""E"",
  ""pack"": { ""name"": ""combat"", ""controller"": ""GC_PlayerCharacter"" },
  ""timeline"": [
    { ""id"": ""first"", ""at"": 1, ""activate"": ""GA_HeavyAttack"", ""cancel_at"": 3.1 },
    { ""id"": ""second"", ""at"": 3, ""activate"": ""GA_HeavyAttack"" }
  ],
  ""duration"": 4,
  ""expect"": [
    { ""check"": ""activation"", ""id"": ""second"", ""outcome"": ""activated"" },
    { ""check"": ""active"", ""at"": 3.2, ""ability"": ""GA_HeavyAttack"", ""active"": true }
  ]
}");
            try
            {
                var s = Conformance.Scenario.LoadFile(file);
                using (var world = WorldBuilder.Build(s, CorpusPaths.EnginePackRoot))
                {
                    var observed = ScenarioDriver.Run(s, world, StepMode.Landing);
                    var failures = new List<string>();
                    for (int i = 0; i < s.Expect.Count; i++)
                        ObservationCompare.Expectation(s.Expect[i], observed[i], $"expect[{i}]", failures);
                    Assert.IsEmpty(failures, string.Join("\n", failures));
                }
            }
            finally { File.Delete(file); }
        }

        /// <summary>
        /// A pack entry's <c>attributes</c> does not reach another controller: an unrestricted controller after a
        /// restricted one keeps its WeaponDamage startup modifiers (10 x 1.5 x 1.2 = 18), whatever the order.
        /// </summary>
        [TestCase("restricted-first")]
        [TestCase("unrestricted-first")]
        public void PackAttributesRestrictionDoesNotStripOtherControllers(string order)
        {
            string restricted = @"{ ""id"": ""small"", ""controller"": ""GC_PlayerCharacter"", ""attributes"": [""Health"", ""MaxHealth""] }";
            string full = @"{ ""id"": ""hero"", ""controller"": ""GC_PlayerCharacter"" }";
            string controllers = order == "restricted-first" ? restricted + ", " + full : full + ", " + restricted;
            string file = Path.Combine(Path.GetTempPath(), "ugas-pack-scope-" + order + ".json");
            File.WriteAllText(file, @"{
  ""id"": ""driver-pack-scope-" + order + @""",
  ""series"": ""E"",
  ""pack"": { ""name"": ""rpg"", ""controllers"": [ " + controllers + @" ] },
  ""timeline"": [],
  ""duration"": 1,
  ""expect"": [
    { ""check"": ""state"", ""at"": 0, ""controller"": ""hero"", ""current"": { ""WeaponDamage"": 18 } },
    { ""check"": ""state"", ""at"": 0, ""controller"": ""small"", ""current"": { ""Health"": 200 } }
  ]
}");
            try
            {
                var s = Conformance.Scenario.LoadFile(file);
                using (var world = WorldBuilder.Build(s, CorpusPaths.EnginePackRoot))
                {
                    var observed = ScenarioDriver.Run(s, world, StepMode.Landing);
                    var failures = new List<string>();
                    for (int i = 0; i < s.Expect.Count; i++)
                        ObservationCompare.Expectation(s.Expect[i], observed[i], $"expect[{i}]", failures);
                    Assert.IsEmpty(failures, string.Join("\n", failures));
                }
            }
            finally { File.Delete(file); }
        }
    }
}
