#!/usr/bin/env bash
# Vendors the UGAS core, behaviour and engine (series E) conformance corpora (and the genre pack entities its G series loads),
# plus the authoring eval tasks (evals/authoring/tasks, replayed by the EngineEvals tests), from a tag of the spec repo into ci/conformance~/spec, and records the tag in SPEC_VERSION.
# The folder ends in "~" so Unity does not import it into the package.
# Usage: ci/conformance~/sync.sh <path-to-ugas-spec-repo> <tag>
set -euo pipefail
spec_repo="${1:?path to the jbltx/ugas checkout}"
tag="${2:?spec tag, e.g. 1.0.0-draft.12}"
here="$(cd "$(dirname "$0")" && pwd)"
dest="$here/spec"

commit="$(git -C "$spec_repo" rev-parse "${tag}^{commit}")"
rm -rf "$dest"
mkdir -p "$dest"
git -C "$spec_repo" archive "$commit" conformance/core conformance/behavior conformance/engine genres | tar -x -C "$dest"
# Authoring eval tasks: task.json, prompt.md, checks/ and reference/ of each task, under spec/evals.
mkdir -p "$dest/evals"
git -C "$spec_repo" archive "$commit" evals/authoring/tasks | tar -x -C "$dest/evals" --strip-components=2
# Keep only what the corpus reads: scenario files and each pack's entities.
find "$dest/genres" -mindepth 2 -maxdepth 2 ! -name entities -exec rm -rf {} +
find "$dest/genres" -mindepth 1 -maxdepth 1 -type f -delete
printf '%s\n%s\n' "$tag" "$commit" > "$here/SPEC_VERSION"
echo "Vendored $tag ($commit) into $dest"
