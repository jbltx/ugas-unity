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
            ["E04-ability-hits-the-target-it-was-given"] =
                "§4.5/§10.8: TryActivateAbility takes no target, so the supplied target cannot be the only candidate; " +
                "§17.2: no team model (Team, Allied/Hostile/Neutral), so ApplyEffectToTarget ignores Affiliation and its " +
                "nearest-in-range query can return the instigator; the rival is never hit",
            ["E07-executions-of-every-controller-precede-expiries"] =
                "§9.3 rule 4 (draft.17): each UgasController ticks its own effects, so an expiry on one controller is " +
                "processed before a periodic execution due at the same instant on another, which then misses the buff",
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
