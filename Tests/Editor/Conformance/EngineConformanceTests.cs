using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Jbltx.Ugas.Tests.Editor.Conformance
{
    /// <summary>
    /// The engine conformance scenarios (series E: several controllers, AttributeBased magnitudes read
    /// from another controller, ability activation), replayed from <c>UGAS_ENGINE_CORPUS</c>. The corpus is
    /// not vendored while its format is under review, so without the variable this fixture has no cases.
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
            ["E02-live-magnitude-follows-its-source"] =
                "§9.4.2: a live AttributeBased modifier is not re-evaluated when the source's attribute changes, and MagnitudeDefinition has no Snapshot",
            ["E03-activation-pays-the-cost-and-starts-the-cooldown"] =
                "§10.7 rule 2: tasks run only in a later Tick, one per update, so ApplyEffectToOwner does not run during the activation",
            ["E04-ability-hits-the-target-it-was-given"] =
                "§10.7 rule 2 (one task per update); §10.8: no supplied target, no Affiliation, and the nearest-target query hits the instigator itself",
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
    }
}
