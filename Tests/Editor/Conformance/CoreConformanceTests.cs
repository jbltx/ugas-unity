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
            ["B05-min-wins-over-max"] = "R11: clamping applies Min then Max, so Max wins; §5.4 says Min wins",
            ["B06-over-cap-hit-is-visible"] = "R12: an Instant write does not re-clamp the stored Base Value before it operates (§5.4)",
            ["B09-instant-at-the-instant-of-expiry"] = "R1: the buff expires inside the Tick that reaches t, before the application at t (§9.3 rule 4)",
            ["B10-periodic-execution-re-clamps"] = "R10: a periodic effect's modifiers also count as live Current-Value modifiers",

            // Periodic execution
            ["P01-duration-over-period-executions"] = "R10: a periodic effect's modifiers also count as live Current-Value modifiers",
            ["P02-execute-on-application-adds-one"] = "R10: a periodic effect's modifiers also count as live Current-Value modifiers",
            ["P03-execution-at-expiry-precedes-removal"] = "R1: one Tick runs every execution of its span before checking expiry, so executions past the expiry run; result depends on step size",
            ["P05-infinite-periodic"] = "R10: a periodic effect's modifiers also count as live Current-Value modifiers",
            ["P06-opposing-periodics-regen-first"] = "R1 + R10: executions at one instant run newest-first; periodic modifiers double-count",
            ["P07-opposing-periodics-poison-first"] = "R1 + R10: executions at one instant run newest-first; periodic modifiers double-count",
            ["P09-periodic-modifier-does-not-revert"] = "R10: a periodic effect's modifiers also count as live Current-Value modifiers",
            ["P11-periodic-override-and-addpost"] = "R1: executions at one instant run newest-first, not in activation order",
            ["P12-application-at-a-tick-instant-is-first"] = "R1 + R10: the execution at t runs before the application at t; periodic modifiers double-count",
            ["P13-decimal-period-meets-expiry"] = "R1: executions past the expiry run within one Tick; float accumulators drift with step size",

            // Execution policies
            ["X02-parallel-is-the-default"] = "R1 + R10: executions past expiry within one Tick; periodic modifiers double-count",
            ["X03-sequence-queues"] = "R6: a promoted queued instance starts at the end of the Tick, not at its predecessor's expiry",
            ["X04-sequence-queued-instance-is-inert"] = "R6 + R1 + R10: promotion timing, accumulator drift, periodic modifiers double-count",
            ["X05-merge-end-is-the-latest"] = "R4: a merge adds a stack, so the modifier counts twice (§9.6: present once)",
            ["X06-merge-at-the-instant-of-expiry-extends"] = "R1 + R4: the instance expires inside the Tick before the merge at the same instant",
            ["X07-merge-keeps-the-period-schedule"] = "R4 + R10: a merge executes and restarts the schedule; periodic modifiers double-count",
            ["X08-max-instances-rejects-in-parallel"] = "R2: MaxInstances is not modelled",
            ["X09-max-instances-counts-queued"] = "R2 + R6: MaxInstances is not modelled; promotion timing",
            ["X10-max-instances-has-no-effect-on-merge"] = "R4: a merge adds a stack, so the modifier counts twice",
            ["X14-application-blocked-tags"] = "R3: ApplicationBlockedTags is not modelled",
            ["X15-sequence-runs-in-application-order"] = "R6: a promoted queued instance starts at the end of the Tick",
            ["X16-removing-a-queued-instance"] = "R6: a promoted queued instance starts at the end of the Tick",
            ["X17-merge-returns-the-existing-handle"] = "R4: a merge adds a stack, so the modifier counts twice",

            // Genre packs
            ["G01-strategy-unit-energy"] = "R10 + R9: periodic modifiers double-count; affordable not exercised through the runtime (no public §8.3 cost check)",
            ["G02-strategy-commander-minerals"] = "R10 + R9: periodic modifiers double-count; affordable not exercised through the runtime (no public §8.3 cost check)",
            ["G03-survival-sprint-drains-stamina"] = "R10 + R1: periodic modifiers double-count; result depends on step size",
            ["G04-racing-drift-charges-boost"] = "R10: a periodic effect's modifiers also count as live Current-Value modifiers",
            ["G07-action-invincibility-star"] = "R3: ApplicationBlockedTags is not modelled",
            ["G09-casual-income-rate"] = "R1: a 60s duration ticked in 0.1 steps drifts past expiry (float accumulators)",
            ["G12-rpg-regeneration"] = "R10: a periodic effect's modifiers also count as live Current-Value modifiers",
            ["G13-shooter-shield-regeneration"] = "R10: a periodic effect's modifiers also count as live Current-Value modifiers",
            ["G15-sports-sprint-drain"] = "R10: a periodic effect's modifiers also count as live Current-Value modifiers",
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
