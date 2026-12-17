using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;

namespace Jbltx.Ugas.Tests.Editor.Conformance.Behavior
{
    /// <summary>
    /// The UGAS behaviour corpus (spec <c>conformance/behavior</c>), one case per <c>scenarios.txt</c> id.
    /// Each step runs through the model's <see cref="IBehaviorAdapter"/>, its observation (plus
    /// <c>error</c>) is compared strictly with the step's <c>expect</c>, and every scenario's observations
    /// are written to <c>behavior-observed.json</c> for the spec's <c>run_behavior_conformance.py --results</c>.
    /// </summary>
    [TestFixture]
    [Category("Conformance")]
    public class BehaviorConformanceTests
    {
        private static readonly SortedDictionary<string, object> Observed = new SortedDictionary<string, object>(StringComparer.Ordinal);

        private const string Rng = "rng model not implemented (UgasRandom is not ugas-pcg32-v1, §9.5.1)";
        private const string Async = "async model not implemented (no PendingConfirmation activation, §8.8)";
        private const string Prediction = "prediction model not implemented (no PredictionClient, §13.8)";

        /// <summary>Scenario id → why it fails today. Remove an entry when its fix lands.</summary>
        internal static readonly Dictionary<string, string> KnownFailures = new Dictionary<string, string>
        {
            { "A1-deadline-boundaries", Async },
            { "A1-failure-timeout", Async },
            { "A1-identity-reuse", Async },
            { "A1-success-duplicate", Async },
            { "A2-cancel-restart-stale-success", Async },
            { "A2-unknown-attempt", Async },
            { "A3-cancel-wins", Async },
            { "A3-deadline-before-timer", Async },
            { "A3-success-wins", Async },
            { "A3-timeouts-in-deadline-order", Async },
            { "A4-blocked", Async },
            { "A4-cooldown-reject-at-start", Async },
            { "A4-independent-requirements", Async },
            { "A4-pending-conflict", Async },
            { "A4-resource", Async },
            { "A4-sync-reject-at-start", Async },
            { "A4-ungrant", Async },
            { "A4-ungrant-retires-in-start-order", Async },
            { "A4-ungrant-retires-pending", Async },
            { "A5-commit-fails", Async },
            { "A5-competing-costs", Async },
            { "A6-ids-in-code-point-order", Async },
            { "A6-request-budget", Async },
            { "A6-request-budget-boundary", Async },
            { "A6-request-budget-counts-every-attempt", Async },
            { "N1-exact-balance", Prediction },
            { "N1-identity-reuse", Prediction },
            { "N1-rejected-cost", Prediction },
            { "N1-retransmit-with-explicit-defaults", Prediction },
            { "N2-already-incorporated", Prediction },
            { "N2-included-before-outcome", Prediction },
            { "N2-included-later-frame", Prediction },
            { "N2-overlap-server-effect", Prediction },
            { "N2-replay-unaffordable-root", Prediction },
            { "N3-child-failure", Prediction },
            { "N3-invalid-child-success", Prediction },
            { "N3-numeric-representation", Prediction },
            { "N3-replay-ineligible-branch", Prediction },
            { "N3-unknown-or-duplicate-group", Prediction },
            { "N4-clock-only-expiry", Prediction },
            { "N4-expiry-inside-multi-frame-advance", Prediction },
            { "N4-idle-step-opens-window", Prediction },
            { "N4-idle-window", Prediction },
            { "N4-survives-15-frames", Prediction },
            { "N4-survives-249ms", Prediction },
            { "N4-window-frames", Prediction },
            { "N4-window-slides-frames", Prediction },
            { "N4-window-slides-time", Prediction },
            { "N4-window-time", Prediction },
            { "N5-history-gap", Prediction },
            { "N5-late-duplicate-and-reconnect", Prediction },
            { "N5-reconnect-clears-identities", Prediction },
            { "N5-reconnect-keeps-owner", Prediction },
            { "N6-authoritative-only", Prediction },
            { "N6-cross-gc-overlay", Prediction },
            { "N6-overlay-retirement", Prediction },
            { "N6-overlays-in-numeric-order", Prediction },
            { "N7-checkpoint-timer-suffix", Prediction },
            { "N7-idle-periodic-replay", Prediction },
            { "N7-multi-frame-advance", Prediction },
            { "N7-multi-frame-uneven-split", Prediction },
            { "N7-paused-simulation-still-expires", Prediction },
            { "N7-scaled-simulation-replay", Prediction },
            { "N8-action-bound", Prediction },
            { "N8-clock-only-action-budget", Prediction },
            { "N8-default-limits", Prediction },
            { "N8-invalid-group-shape", Prediction },
            { "N8-invalid-parent", Prediction },
            { "N8-pending-budget", Prediction },
            { "N9-decreasing-watermark", Prediction },
            { "N9-future-watermark", Prediction },
            { "N9-local-failure-receipt", Prediction },
            { "N9-stale-update-is-not-validated", Prediction },
            { "N9-terminal-outcome-changed", Prediction },
            { "N9-watermark-pending", Prediction },
            { "N9-wrong-owner-or-epoch", Prediction },
            { "R1-float-and-integer", Rng },
            { "R1-raw-known-answer", Rng },
            { "R2-shared-cursor-replay", Rng },
            { "R3-child-stream", Rng },
            { "R3-numeric-representation", Rng },
            { "R4-authority-fallback", Prediction },
            { "R4-late-nonpredictable", Prediction },
            { "R5-default-integer-range", Rng },
            { "R5-integer-bounds", Rng },
            { "R5-integer-rejection", Rng },
            { "R5-threshold-equality", Rng },
            { "R6-default-stream-state", Rng },
            { "R6-state-encoding", Rng },
            { "R6-zero-seed-state", Rng },
        };

        public static IEnumerable<string> ScenarioIds() => BehaviorScenario.ManifestIds();

        [OneTimeSetUp]
        public void ClearObserved() => Observed.Clear();

        [OneTimeTearDown]
        public void WriteObserved()
        {
            if (Observed.Count == 0) return;
            string file = BehaviorScenario.ObservedOut;
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            File.WriteAllText(file, MiniJson.Write(Observed.ToDictionary(kv => kv.Key, kv => kv.Value)));
            UnityEngine.Debug.Log($"[UGAS conformance] wrote {Observed.Count} behaviour scenarios to {file}");
        }

        [Test]
        public void Manifest_IsNotEmpty()
        {
            Assert.That(ScenarioIds(), Is.Not.Empty, $"no scenarios found under {BehaviorScenario.Dir}");
        }

        [TestCaseSource(nameof(ScenarioIds))]
        public void Scenario(string id)
        {
            var s = BehaviorScenario.Load(id);
            var observations = new List<object>();
            var failures = new List<string>();
            var adapter = BehaviorAdapters.For(s.Model);
            string unsupported = null;
            try { adapter.Init(s.Initial); }
            catch (BehaviorUnsupported e) { unsupported = e.Message; }

            for (int i = 0; i < s.Steps.Count; i++)
            {
                var step = s.Steps[i];
                Dictionary<string, object> obs;
                if (unsupported != null)
                {
                    // One observation per step keeps the runner's count check; it fails on the first assertion.
                    obs = new Dictionary<string, object> { ["error"] = "unsupported: " + unsupported };
                }
                else
                {
                    string error = null;
                    try { adapter.Do(step.Op, step.Args); }
                    catch (BehaviorError e) { error = e.Message; }
                    obs = adapter.Observe();
                    obs["error"] = error;
                }
                observations.Add(obs);

                var expected = new Dictionary<string, object> { ["error"] = step.Error };
                if (step.Expect != null) foreach (var kv in step.Expect) expected[kv.Key] = kv.Value;
                foreach (var kv in expected)
                    if (!obs.TryGetValue(kv.Key, out var actual) || !BehaviorScenario.JsonEqual(actual, kv.Value))
                        failures.Add($"step {i + 1} ({step.Op}), {kv.Key}: expected {MiniJson.Write(kv.Value)}, got {(obs.ContainsKey(kv.Key) ? MiniJson.Write(actual) : "<missing>")}");
            }
            Observed[id] = observations;
            Assert.That(observations.Count, Is.EqualTo(s.Steps.Count));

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
