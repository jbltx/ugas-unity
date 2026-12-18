using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Jbltx.Ugas.Tests.Editor.Conformance
{
    /// <summary>
    /// The UGAS core conformance corpus (spec <c>conformance/core</c>), one case per manifest id. Each
    /// scenario is replayed three times at different step sizes (§9.3 requires identical results),
    /// checked against its expectations, and its observations are written to <c>observed.json</c> for
    /// the spec's <c>run_core_conformance.py --results</c>. Every scenario is written, known failures
    /// included, so the spec runner's report is the honest status; <see cref="KnownFailures"/> only
    /// keeps this suite green while the runtime gaps are being fixed.
    /// </summary>
    [TestFixture]
    [Category("Conformance")]
    public class CoreConformanceTests
    {
        private static readonly SortedDictionary<string, object> Observed = new SortedDictionary<string, object>(StringComparer.Ordinal);

        /// <summary>Scenario id → why it fails today. Remove an entry when its fix lands.</summary>
        internal static readonly Dictionary<string, string> KnownFailures = new Dictionary<string, string>
        {
            // Clamping

            // Periodic execution

            // Execution policies

            // Genre packs

            // Curves (series M, draft.19)
            ["M09-merge-takes-the-latest-level"] = "§9.6: a merge keeps the instance's first Level; it must take the latest application's Level, which its curve magnitudes then read",
            ["M10-merge-level-changes-later-executions"] = "§9.6: a merge keeps the instance's first Level, so later periodic executions keep reading the curve at the old Level",
            ["M11-unresolved-curve-fails-the-application"] = "§9.4.2: a magnitude naming a curve that is not registered falls back to its flat Value; the application must fail as a whole",
            ["M12-a-refused-curve-resolves-nothing"] = "§9.4.2: the runtime does not validate curve data (points out of order, a duplicate Name) and cannot refuse a curve, so a magnitude reading one resolves instead of failing the application",
        };

        public static IEnumerable<string> ScenarioIds() => CorpusPaths.ManifestIds();

        /// <summary>Static state survives reruns without a domain reload; export only this run's observations.</summary>
        [OneTimeSetUp]
        public void ClearObserved() => Observed.Clear();

        [OneTimeTearDown]
        public void WriteObserved()
        {
            if (Observed.Count == 0) return;
            string file = CorpusPaths.ObservedOut;
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllText(file, MiniJson.Write(Observed.ToDictionary(kv => kv.Key, kv => kv.Value)));
            UnityEngine.Debug.Log($"[UGAS conformance] wrote {Observed.Count} scenarios to {file}");
        }

        [Test]
        public void Manifest_IsNotEmpty()
        {
            Assert.That(ScenarioIds(), Is.Not.Empty, $"no scenarios found under {CorpusPaths.CoreDir}");
        }

        [TestCaseSource(nameof(ScenarioIds))]
        public void Scenario(string id)
        {
            var s = Conformance.Scenario.Load(id);
            var failures = new List<string>();
            List<object> landing;
            var notes = new List<string>();
            using (var world = WorldBuilder.Build(s))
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
                foreach (var u in world.Unsupported) notes.Add($"dropped, not expressible in this runtime: {u}");
            }

            for (int i = 0; i < s.Expect.Count; i++)
                ObservationCompare.Expectation(s.Expect[i], landing[i], $"expect[{i}] {s.Expect[i]["check"]}", failures);

            failures.AddRange(failures.Count > 0 ? notes : new List<string>());
            string report = string.Join("\n", failures);
            // A pass that relies on the driver doing the runtime's job is not evidence: report it as known.
            string workaround = DriverWorkarounds.ReasonFor(id);
            if (workaround != null && !KnownFailures.ContainsKey(id))
            {
                if (failures.Count > 0) Assert.Fail(report);
                Assert.Ignore($"Known failure: {workaround}");
            }
            if (KnownFailures.TryGetValue(id, out var reason))
            {
                if (failures.Count == 0) Assert.Fail($"{id} passes now: remove it from KnownFailures ({reason})");
                Assert.Ignore($"Known failure: {reason}\n{report}");
            }
            if (failures.Count > 0) Assert.Fail(report);
        }
    }
}
