# Spec conformance corpus (vendored)

`spec/` is a copy of `conformance/core/`, `conformance/behavior/` and the genre pack `entities/` from the
[UGAS spec](https://github.com/jbltx/ugas) at the tag in `SPEC_VERSION` (tag, then commit).
It must match `UgasSpec.Version`; `SpecVersionTests` checks this.

The folder name ends in `~`, so Unity does not import it into the package.

To move to a new spec release, run the sync script and bump `UgasSpec.Version` in the same PR:

```sh
ci/conformance~/sync.sh /path/to/ugas <tag>
```

## Running the corpus

```sh
ci/conformance~/run.sh --rel-tol 1e-6 --abs-tol 1e-6
```

It runs the EditMode `Conformance` category headless (`CoreConformanceTests`), which writes
`ci/conformance~/out/observed.json`, then checks it with the spec's
`scripts/run_core_conformance.py --results` (from `UGAS_SPEC_REPO`, default `~/dev/ugas`). Quote the
runner's summary line in any conformance claim.

- Each scenario runs at three step sizes; a difference between them fails the case.
- `observed.json` holds every scenario, known failures included, so the runner's report is the real status.
- `KnownFailures` in `CoreConformanceTests` lists what fails today and why. It only keeps the Unity
  suite green; a known failure that starts passing fails the suite until it is removed from the list.
- The tolerance is 1e-6: the runtime stores floats, and the largest float residue on the corpus is
  about 2.4e-8.
- `UGAS_SPEC_DIR=/path/to/ugas` replays a spec checkout instead of the vendored copy.

## Behaviour corpus

`run.sh` also runs `BehaviorConformanceTests`, which replays `conformance/behavior` (the `rng`, `async`
and `prediction` models) through an `IBehaviorAdapter` per model and writes
`ci/conformance~/out/behavior-observed.json`. It is checked with
`scripts/run_behavior_conformance.py --results`, which compares exactly (no tolerance) and stops at the
first failing scenario. All three adapters are stubs that report unsupported today, so every scenario is
in `KnownFailures` (baseline 0/83). `run.sh` fails if either runner or Unity fails.
