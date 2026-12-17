# Spec conformance corpus (vendored)

`spec/` is a copy of `conformance/core/` and the genre pack `entities/` from the
[UGAS spec](https://github.com/jbltx/ugas) at the tag in `SPEC_VERSION` (tag, then commit).
It must match `UgasSpec.Version`; `SpecVersionTests` checks this.

The folder name ends in `~`, so Unity does not import it into the package.

To move to a new spec release, run the sync script and bump `UgasSpec.Version` in the same PR:

```sh
ci/conformance~/sync.sh /path/to/ugas <tag>
```
