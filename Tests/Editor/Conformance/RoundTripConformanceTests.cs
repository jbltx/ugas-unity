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
        /// (a scenario that fails plainly fails here too). Measured on a Unity run with spec 1.0.0-draft.24.
        /// </summary>
        internal static readonly Dictionary<string, string> KnownFailures = new Dictionary<string, string>
        {
            ["G18-rpg-the-sword-lends-its-skill"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed and the remove_at at 3 misses the restored sword, which keeps its grant and DamageBonuses (§14.4 handles preserved)",
            ["H01-an-effect-grants-while-it-runs"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed and the remove_at misses the restored instance, which keeps its grant (§14.4 handles preserved)",
            ["H02-the-grant-ends-with-the-expiry"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed, and the restore emits `removed` for the instance it replaces (§14.4)",
            ["H04-each-parallel-instance-holds-its-own"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed (§14.4 handles preserved)",
            ["H05-a-merge-makes-no-grant"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed (§14.4 handles preserved)",
            ["H06-a-queued-instance-grants-when-it-starts"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed (§14.4 handles preserved)",
            ["H07-a-queued-instance-removed-while-waiting-grants-nothing"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed, and the restore emits `removed` for the instances it replaces (§14.4)",
            ["H09-grants-are-ordered-by-when-they-were-made"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed and the remove_at misses the restored instance, which keeps its grant (§14.4 handles preserved)",
            ["H11-an-application-at-the-expiry-instant-comes-first"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed (§14.4 handles preserved)",
            ["H12-a-merge-at-the-expiry-instant-keeps-the-grant"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed (§14.4 handles preserved)",
            ["H13-the-cap-refuses-the-application-and-the-grant"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed (§14.4 handles preserved)",
            ["H14-a-title-grant-is-not-held"] = "RestoreSnapshot issues new effect handles (RestoreRecord), so after the inserted restore a grant's `held_by` is not observed (§14.4 handles preserved)",
            ["M07-duration-from-a-curve"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["M14-duration-that-evaluates-to-zero-fails"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["P14-removal-at-an-execution-instant-prevents-it"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X02-parallel-is-the-default"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X03-sequence-queues"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X04-sequence-queued-instance-is-inert"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X05-merge-end-is-the-latest"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X06-merge-at-the-instant-of-expiry-extends"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X15-sequence-runs-in-application-order"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X16-removing-a-queued-instance"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
            ["X17-merge-returns-the-existing-handle"] = "RestoreSnapshot emits `removed` for the instances it replaces, so the `events` sequence gains events (§14.4)",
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

        private const string NoCorpus = "no-round-trip-corpus";

        private static string Corpus => Environment.GetEnvironmentVariable("UGAS_ROUNDTRIP_CORPUS");

        public static IEnumerable<string> ScenarioIds()
        {
            string dir = Corpus;
            // NUnit fails a source with no case, so an unset corpus yields one case that is ignored.
            if (string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return new[] { NoCorpus };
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
            if (id == NoCorpus) Assert.Ignore("UGAS_ROUNDTRIP_CORPUS is not set; ci/conformance~/run.sh sets it when UGAS_ROUNDTRIP=1");
            var s = Conformance.Scenario.LoadFile(Path.Combine(Path.GetFullPath(Corpus), id + ".json"));
            var failures = new List<string>();
            List<object> observed;
            bool noWorldSaves;
            using (var world = WorldBuilder.Build(s))
            {
                observed = ScenarioDriver.Run(s, world, StepMode.Landing);
                noWorldSaves = world.Unsupported.Contains(ScenarioDriver.WorldSavesUnsupported);
                // Left out of the export, so the round-trip runner reports it as unobserved, never as a pass.
                if (!noWorldSaves) Observed[id] = observed;
            }
            // The driver skipped the inserted saves and restores, so nothing was round-tripped: never a pass.
            if (noWorldSaves) Assert.Ignore($"Round trip not exercised, unsupported: {ScenarioDriver.WorldSavesUnsupported}");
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
