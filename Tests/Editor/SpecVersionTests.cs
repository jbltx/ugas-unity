using System.IO;
using System.Runtime.CompilerServices;
using Jbltx.Ugas.Runtime;
using NUnit.Framework;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// The pinned spec version and the vendored conformance corpus must name the same tag, so the
    /// constant cannot drift from what the conformance tests run against.
    /// </summary>
    public class SpecVersionTests
    {
        [Test]
        public void PinnedVersion_MatchesVendoredCorpus()
        {
            string file = Path.Combine(RepoRoot(), "ci", "conformance~", "SPEC_VERSION");
            Assert.That(File.Exists(file), Is.True, $"missing {file}; run ci/conformance~/sync.sh");
            string vendored = File.ReadAllLines(file)[0].Trim();
            // A corpus vendored from a bare commit is an unreleased spec under test: UgasSpec.Version stays on the last tag.
            if (System.Text.RegularExpressions.Regex.IsMatch(vendored, "^[0-9a-f]{40}$"))
                Assert.Ignore($"Vendored from unreleased spec commit {vendored}; UgasSpec.Version stays {UgasSpec.Version}.");
            Assert.That(vendored, Is.EqualTo(UgasSpec.Version));
        }

        private static string RepoRoot([CallerFilePath] string thisFile = "") =>
            Path.GetFullPath(Path.Combine(Path.GetDirectoryName(thisFile), "..", ".."));
    }
}
