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

            // Saves and restores (series S, draft.20)
            ["S01-a-round-trip-mid-period"] = "RestoreSnapshot emits `removed` for the instance it replaces (ClearForRestore); a restore emits no effect event (§14.4)",
            ["S02-the-execution-on-application-is-neither-counted-nor-repeated"] = "RestoreSnapshot emits `removed` for the instance it replaces (ClearForRestore); a restore emits no effect event (§14.4)",
            ["S04-an-expiry-on-its-own-execution-survives"] = "RestoreSnapshot emits `removed` for the instance it replaces (ClearForRestore); a restore emits no effect event (§14.4)",
            ["S06-a-queue-comes-back-in-order-with-its-handles"] = "RestoreSnapshot emits `removed` for the instances it replaces, and RestoreRecord issues new handles, so the remove_at after the restore misses (§14.4 handles preserved)",
            ["S09-the-last-applied-override-still-wins"] = "RestoreSnapshot emits `removed` for the instances it replaces, and RestoreRecord issues new handles, so the remove_at after the restore misses (§14.4 handles preserved)",
            ["S13-a-written-snapshot-loads"] = "a load emits `removed` for the instance it replaces (ClearForRestore); a load emits no effect event (§14.4)",
            ["S20-another-version-is-refused"] = "the runtime refuses with an exception and no §14.4.1 reason, so no reason is observed (unsupported-version)",
            ["S21-a-gap-in-a-queue-is-refused"] = "the runtime refuses with an exception and no §14.4.1 reason, so no reason is observed (ValidateQueues; malformed)",
            ["S22-a-repeated-handle-is-refused"] = "the load is accepted: the runtime's snapshot has no Handle, so a repeated one is not seen (malformed)",
            ["S23-a-waiting-record-with-progress-is-refused"] = "the load is accepted: the runtime does not check period progress on a waiting record (malformed)",
            ["S24-an-unknown-effect-is-refused"] = "the harness cannot resolve the EffectClass and refuses with no reason: the runtime has no document loader (unknown-reference)",
            ["S25-an-unknown-attribute-is-refused"] = "the load is accepted: RestoreSnapshot skips an attribute it does not register (unknown-reference)",
            ["S26-a-changed-duration-policy-is-refused"] = "the load is accepted: the runtime does not compare a record's DurationPolicy with its effect (content-mismatch)",
            ["S27-a-period-that-is-gone-is-refused"] = "the load is accepted: the runtime does not check PeriodicState against the effect's Period (content-mismatch)",
            ["S28-a-period-elapsed-past-the-period-is-refused"] = "the load is accepted: the runtime does not check PeriodElapsed < Period (content-mismatch)",
            ["S29-a-missing-base-value-is-refused"] = "the load is accepted: the runtime does not require a Base Value for every registered attribute (content-mismatch)",
            ["S30-a-current-value-that-does-not-come-back-is-refused"] = "the load is accepted: the runtime does not check a written CurrentValue against the restored one (value-mismatch)",
            ["S31-a-last-handle-below-a-handle-is-refused"] = "the load is accepted: the runtime's snapshot has no LastEffectHandle or Handle (malformed)",
            ["S32-a-running-record-after-a-waiting-one-is-refused"] = "the load is accepted or refused by queue rules, with no §14.4.1 reason: record order is not checked (malformed)",
            ["S33-an-activation-order-on-some-records-is-refused"] = "the load is accepted: the runtime's snapshot has no ActivationOrder (malformed)",
            ["S34-an-activation-order-that-does-not-ascend-is-refused"] = "the load is accepted: the runtime's snapshot has no ActivationOrder (malformed)",
            ["S35-a-missing-required-field-is-refused"] = "no schema validation on load: refused only when the harness needs the missing field, and with no §14.4.1 reason (malformed)",
            ["S36-a-snapshot-of-another-controller-is-refused"] = "the load is accepted: the runtime does not check OwnerActorID (content-mismatch)",
            ["S37-an-unknown-attribute-set-is-refused"] = "the load is accepted: RestoreSnapshot looks attributes up by name and ignores the set (unknown-reference)",
            ["S38-an-unknown-ability-is-refused"] = "the harness cannot resolve the AbilityClass and refuses with no reason: the runtime has no document loader (unknown-reference)",
            ["S39-a-periodic-record-without-its-state-is-refused"] = "the load is accepted: the runtime does not require PeriodicState on a periodic record (malformed)",
            ["S40-a-queue-position-on-a-parallel-effect-is-refused"] = "the runtime refuses with an exception and no §14.4.1 reason, so no reason is observed (ValidateQueues; content-mismatch)",
            ["S41-a-sequence-record-without-its-position-is-refused"] = "the runtime refuses with an exception and no §14.4.1 reason, so no reason is observed (ValidateQueues; content-mismatch)",
            ["S42-two-records-of-a-merge-are-refused"] = "the load is accepted: the runtime does not check for two records of one merged instance (content-mismatch)",
            ["S43-a-magnitude-that-cannot-be-evaluated-is-refused"] = "the load is accepted: the runtime does not evaluate magnitudes before it changes state (value-mismatch)",
            ["S44-a-pack-world-saves-the-attributes-it-keeps"] = "the runtime's snapshot keeps no InputID on a grant, so the saved GrantedAbilities has none (§14.2)",
            ["S45-a-record-lists-the-grants-it-holds"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by); no grant handles, so no GrantHandles or LastGrantHandle in the snapshot (§14.2, §14.3)",
            ["S46-a-restore-keeps-grant-order"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by); no grant handles, so no GrantHandles or LastGrantHandle in the snapshot (§14.2, §14.3)",
            ["S47-a-waiting-record-holds-no-grant"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by); no grant handles, so no GrantHandles or LastGrantHandle in the snapshot (§14.2, §14.3)",
            ["S48-a-restored-grant-keeps-its-handle"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by); no grant handles, so no GrantHandles or LastGrantHandle in the snapshot (§14.2, §14.3)",
            ["S49-a-grant-made-after-a-restore-comes-last"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by); no grant handles, so no GrantHandles or LastGrantHandle in the snapshot (§14.2, §14.3)",
            ["S50-a-waiting-record-with-grant-handles-is-refused"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by); the load is not refused: the runtime's snapshot has no grant handles to check (§14.4.1)",
            ["S51-grant-handles-that-disagree-with-the-effect-are-refused"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by); the load is not refused: the runtime's snapshot has no grant handles to check (§14.4.1)",
            ["S52-a-grant-handle-used-twice-is-refused"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by); the load is not refused: the runtime's snapshot has no grant handles to check (§14.4.1)",
            ["S53-a-last-grant-handle-below-a-grant-handle-is-refused"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by); the load is not refused: the runtime's snapshot has no grant handles to check (§14.4.1)",

            // Configuration and effect grants (series G, draft.21)
            ["G17-rpg-the-configuration-grants-come-first"] = "one grant per ability name (a title grant of an ability the configuration grants replaces it) and no InputID on a grant (§8.1, §4.5)",
            ["G18-rpg-the-sword-lends-its-skill"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by); one grant per ability name (§8.1)",

            // Abilities granted by an effect (series H, draft.21)
            ["H01-an-effect-grants-while-it-runs"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H02-the-grant-ends-with-the-expiry"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H03-the-level-is-the-entrys"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H04-each-parallel-instance-holds-its-own"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H05-a-merge-makes-no-grant"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H06-a-queued-instance-grants-when-it-starts"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H07-a-queued-instance-removed-while-waiting-grants-nothing"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H09-grants-are-ordered-by-when-they-were-made"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H10-entries-are-granted-in-declaration-order"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H11-an-application-at-the-expiry-instant-comes-first"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H12-a-merge-at-the-expiry-instant-keeps-the-grant"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H13-the-cap-refuses-the-application-and-the-grant"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H14-a-title-grant-is-not-held"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",
            ["H15-an-execution-on-application-grants-before-it-executes"] = "the runtime's effects make no grants (§9.8): an effect's GrantedAbilities is dropped, so no grant is held by an instance (held_by)",

            // RNG streams and execution results (series D, draft.23)
            ["D01-an-instance-draws-from-its-own-stream"] = "the runtime seeds one (Seed, Sub) stream per execution from RandomSeed, not an effect stream per instance derived from the controller stream (§9.5 rules 3-5), so the rolls differ",
            ["D02-two-instances-do-not-share-a-cursor"] = "the runtime seeds one (Seed, Sub) stream per execution from RandomSeed, not an effect stream per instance derived from the controller stream (§9.5 rules 3-5), so the rolls differ",
            ["D03-a-failed-application-still-takes-its-seed"] = "the runtime seeds one (Seed, Sub) stream per execution from RandomSeed, not an effect stream per instance derived from the controller stream (§9.5 rules 3-5), so the rolls differ",
            ["D04-an-instant-effect-takes-a-seed-each-time"] = "the runtime seeds one (Seed, Sub) stream per execution from RandomSeed, not an effect stream per instance derived from the controller stream (§9.5 rules 3-5), so the rolls differ",
            ["D05-a-waiting-instance-keeps-its-seed"] = "the runtime seeds one (Seed, Sub) stream per execution from RandomSeed, not an effect stream per instance derived from the controller stream (§9.5 rules 3-5), so the rolls differ",
            ["D06-a-merge-keeps-the-first-stream"] = "the runtime seeds one (Seed, Sub) stream per execution from RandomSeed, not an effect stream per instance derived from the controller stream (§9.5 rules 3-5), so the rolls differ",
            ["D07-an-instant-execution-writes-modifiers-then-results"] = "the runtime seeds one (Seed, Sub) stream per execution from RandomSeed, not an effect stream per instance derived from the controller stream (§9.5 rules 3-5), so the rolls differ",
            ["D08-a-periodic-execution-writes-modifiers-then-results"] = "the runtime seeds one (Seed, Sub) stream per execution from RandomSeed, not an effect stream per instance derived from the controller stream (§9.5 rules 3-5), so the rolls differ",

            // Offline advance (series S, draft.22)
            ["S54-an-advance-by-zero-changes-nothing"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S55-an-advance-is-refused"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S56-an-advance-past-an-expiry-removes-the-copies"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S57-starts-at-one-instant-follow-their-predecessors"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S58-a-starter-executes-on-application"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S59-a-record-that-starts-and-expires-in-the-gap"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S60-executions-due-at-the-expiry-and-at-the-end-of-the-gap"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S61-an-infinite-periodic-effect-over-thirty-days"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S62-the-list-is-in-activation-order"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S63-a-starter-ranks-when-its-predecessor-did"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S64-the-advance-writes-the-clock-reading-it-is-given"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S65-an-advanced-save-goes-on-as-live-play"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S66-an-advance-writes-the-last-handles"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S67-an-advance-writes-no-last-grant-handle-of-0"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S68-the-advance-of-a-snapshot-of-another-controller"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",
            ["S69-a-roll-continues-after-a-load"] = "the runtime has no offline advance (§14.5): no advanced document, MissedExecutions list or advance outcome is observed",

            // Saved streams (series S, draft.23)
            ["S70-a-waiting-record-holds-its-seed"] = "the runtime's snapshot keeps no controller or effect Stream (§14.3.6): none is saved, checked or restored on load, and a refusal carries no §14.4.1 reason",
            ["S71-a-written-snapshot-with-streams-loads"] = "the runtime's snapshot keeps no controller or effect Stream (§14.3.6): none is saved, checked or restored on load, and a refusal carries no §14.4.1 reason",
            ["S72-a-record-without-its-stream-is-refused"] = "the runtime's snapshot keeps no controller or effect Stream (§14.3.6): none is saved, checked or restored on load, and a refusal carries no §14.4.1 reason",
            ["S73-a-stream-on-an-effect-that-does-not-draw-is-refused"] = "the runtime's snapshot keeps no controller or effect Stream (§14.3.6): none is saved, checked or restored on load, and a refusal carries no §14.4.1 reason",
            ["S74-an-unknown-profile-is-refused"] = "the runtime's snapshot keeps no controller or effect Stream (§14.3.6): none is saved, checked or restored on load, and a refusal carries no §14.4.1 reason",
            ["S75-a-stream-state-above-64-bits-is-refused"] = "the runtime's snapshot keeps no controller or effect Stream (§14.3.6): none is saved, checked or restored on load, and a refusal carries no §14.4.1 reason",
            ["S76-an-advance-leaves-every-stream-as-saved"] = "the runtime has no offline advance (§14.5), and its snapshot keeps no controller or effect Stream (§14.3.6)",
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
