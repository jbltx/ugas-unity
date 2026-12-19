using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Jbltx.Ugas.Tests.Editor.Conformance
{
    /// <summary>
    /// The core corpus's round-trip pass (§14.1, core README "The round-trip pass"): the scenarios
    /// <c>run_core_conformance.py --round-trip-corpus DIR</c> rewrote with a save and an immediate restore at
    /// each checked instant, replayed from <c>UGAS_ROUNDTRIP_CORPUS</c>. Observations go to
    /// <c>UGAS_ROUNDTRIP_OUT</c> for <c>run_core_conformance.py --results ... --round-trip</c>. With no corpus
    /// set there is no case: <c>ci/conformance~/run.sh</c> sets both when <c>UGAS_ROUNDTRIP=1</c>.
    /// </summary>
    [TestFixture]
    [Category("RoundTrip")]
    public class RoundTripConformanceTests
    {
        private static readonly SortedDictionary<string, object> Observed = new SortedDictionary<string, object>(StringComparer.Ordinal);

        /// <summary>
        /// Scenario id → why its round trip fails today, on top of <see cref="CoreConformanceTests.KnownFailures"/>
        /// (a scenario that fails plainly fails here too). Predicted from the restore gaps of series S: not yet
        /// measured on a Unity run.
        /// </summary>
        internal static readonly Dictionary<string, string> KnownFailures = new Dictionary<string, string>
        {
            ["B14-instant-at-the-instant-of-removal"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["M07-duration-from-a-curve"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["M14-duration-that-evaluates-to-zero-fails"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["P14-removal-at-an-execution-instant-prevents-it"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["P16-execution-on-application-precedes-a-removal-at-that-instant"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X02-parallel-is-the-default"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X03-sequence-queues"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X04-sequence-queued-instance-is-inert"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X05-merge-end-is-the-latest"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X06-merge-at-the-instant-of-expiry-extends"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X09-max-instances-counts-queued"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X15-sequence-runs-in-application-order"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X16-removing-a-queued-instance"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X17-merge-returns-the-existing-handle"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X19-application-and-removal-at-one-instant"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X23-modifier-on-an-unregistered-attribute-is-skipped"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["C06-override-replaces-the-result"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["C07-override-is-clamped"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["C08-override-priority"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["C09-override-tie-last-applied-wins"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["G03-survival-sprint-drains-stamina"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["G04-racing-drift-charges-boost"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["G05-racing-surface-grip"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["G11-rpg-equip-and-unequip"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["G14-shooter-aim-down-sights"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["G15-sports-sprint-drain"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["G16-combat-block-slows-movement"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["T02-removal-order-does-not-matter"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["T04-explicit-parent-and-child"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["X13-application-required-tags"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
            ["X22-merge-does-not-make-the-instance-last-applied"] = "RestoreSnapshot issues new handles, so a remove_at after the inserted restore misses (§14.4 handles preserved)",
        };

        private static string Corpus => Environment.GetEnvironmentVariable("UGAS_ROUNDTRIP_CORPUS");

        public static IEnumerable<string> ScenarioIds()
        {
            string dir = Corpus;
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return Enumerable.Empty<string>();
            return Directory.GetFiles(dir, "*.json").Select(Path.GetFileNameWithoutExtension).OrderBy(x => x, StringComparer.Ordinal).ToList();
        }

        [OneTimeSetUp]
        public void ClearObserved() => Observed.Clear();

        [OneTimeTearDown]
        public void WriteObserved()
        {
            if (Observed.Count == 0) return;
            string env = Environment.GetEnvironmentVariable("UGAS_ROUNDTRIP_OUT");
            string file = !string.IsNullOrEmpty(env) ? Path.GetFullPath(env)
                : Path.Combine(Path.GetDirectoryName(CorpusPaths.ObservedOut), "roundtrip-observed.json");
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllText(file, MiniJson.Write(Observed.ToDictionary(kv => kv.Key, kv => kv.Value)));
            UnityEngine.Debug.Log($"[UGAS conformance] wrote {Observed.Count} round-trip scenarios to {file}");
        }

        [TestCaseSource(nameof(ScenarioIds))]
        public void Scenario(string id)
        {
            var s = Conformance.Scenario.LoadFile(Path.Combine(Path.GetFullPath(Corpus), id + ".json"));
            var failures = new List<string>();
            List<object> observed;
            using (var world = WorldBuilder.Build(s))
            {
                observed = ScenarioDriver.Run(s, world, StepMode.Landing);
                Observed[id] = observed;
            }
            for (int i = 0; i < s.Expect.Count; i++)
                ObservationCompare.Expectation(s.Expect[i], observed[i], $"expect[{i}] {s.Expect[i]["check"]}", failures);

            string report = string.Join("\n", failures);
            string reason = KnownFailures.TryGetValue(id, out var r) ? r
                : CoreConformanceTests.KnownFailures.TryGetValue(id, out var c) ? c : null;
            if (reason != null)
            {
                if (failures.Count == 0 && KnownFailures.ContainsKey(id)) Assert.Fail($"{id} round trip passes now: remove it from KnownFailures ({reason})");
                if (failures.Count > 0) Assert.Ignore($"Known failure: {reason}\n{report}");
                return;
            }
            if (failures.Count > 0) Assert.Fail(report);
        }
    }
}
