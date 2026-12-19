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
            // Effect grants (draft.21): grant handles, InputID fan-out and RemoveAbility(handle) are PR #100
            ["E37-a-granted-ability-acts-at-the-level-of-its-grant"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted",
            ["E38-removal-cancels-the-activation-before-the-effect-tags-leave"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted",
            ["E39-a-wait-due-at-the-expiry-completes-first"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted",
            ["E40-a-removal-at-the-instant-of-the-wait-cancels"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted",
            ["E41-an-activation-at-the-expiry-instant-commits-then-is-cancelled"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted",
            ["E42-a-trigger-attempts-its-grants-in-grant-order"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted; a `trigger` is not delivered: no InputID fan-out over grants (§11.9 rule 4)",
            ["E43-an-ability-that-removes-its-own-effect-is-cancelled-at-that-task"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted",
            ["E44-a-trigger-attempts-the-grant-of-every-parallel-instance"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted; a `trigger` is not delivered: no InputID fan-out over grants (§11.9 rule 4)",
            ["E45-the-next-instance-of-a-sequence-grants-anew"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted",
            ["E46-a-merge-keeps-the-activation"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted",
            ["E47-a-refused-grant-does-not-fail-the-effect"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted; a refused grant (§9.8 rule 7) is not reported",
            ["E48-a-region-lends-an-ability-at-its-entrys-level"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted (a region's effect, §17.4)",
            ["E49-activation-by-name-takes-the-first-grant-that-activates"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted; one grant per ability name, so by-name activation has no second grant to try (§8.3)",
            ["E50-a-grant-an-instance-holds-is-not-removed-by-handle"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted; no grant handles, so `ungrant` names no grant and RemoveAbility is not called (§9.8 rule 5)",
            ["E51-a-title-grant-made-first-is-attempted-first"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted; a `trigger` is not delivered: no InputID fan-out over grants (§11.9 rule 4)",
            ["E52-activation-by-handle-runs-the-grant-it-names"] = "the runtime's effects make no grants (§9.8), so the ability an effect lends is never granted; no grant handles, so `activate` by handle {held_by} is not made (§4.5)",

            // Controller destruction (draft.22)
            ["E53-a-destroyed-controller-removes-its-queue-and-starts-nothing"] = "the runtime has no §4.3 destruction request: a `destroy` entry is not made, so the controller keeps running and later calls on it are not rejected",
            ["E54-a-live-source-keeps-its-value-after-the-attempts-are-cancelled"] = "the runtime has no §4.3 destruction request: a `destroy` entry is not made, so the controller keeps running and later calls on it are not rejected",
            ["E55-a-supplied-target-that-no-longer-exists"] = "the runtime has no §4.3 destruction request: a `destroy` entry is not made, so the controller keeps running and later calls on it are not rejected",
            ["E56-calls-on-a-destroyed-controller-change-nothing"] = "the runtime has no §4.3 destruction request: a `destroy` entry is not made, so the controller keeps running and later calls on it are not rejected",
            ["E57-a-destruction-does-not-reorder-the-others"] = "the runtime has no §4.3 destruction request: a `destroy` entry is not made, so the controller keeps running and later calls on it are not rejected",
            ["E58-an-effect-outlives-its-destroyed-instigator"] = "the runtime has no §4.3 destruction request: a `destroy` entry is not made, so the controller keeps running and later calls on it are not rejected",

            // Kept source values (draft.22)
            ["E59-a-record-without-the-kept-source-value-is-refused"] = "the runtime's snapshot has no SourceLastValues (§14.3.2): the load is not refused for a missing one, and a refusal carries no §14.4.1 reason",
            ["E60-a-loaded-record-reads-the-kept-source-value"] = "the runtime's snapshot has no SourceLastValues (§14.3.2): a loaded record reads the live source, not the kept value",
            ["E61-an-advance-refuses-a-record-without-the-kept-source-value"] = "the runtime has no offline advance (§14.5) and no SourceLastValues (§14.3.2): no advance outcome is observed",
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
