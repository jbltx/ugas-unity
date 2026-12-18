using System.IO;
using System.Linq;
using Jbltx.Ugas.Editor;
using Jbltx.Ugas.Tests.Editor.Conformance;
using NUnit.Framework;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>The Import Spec Pack menu admits input mapping files and skips unsupported input entities.</summary>
    [TestFixture]
    public class SpecPackImportFilterTests
    {
        [Test]
        public void VendoredGenrePacks_AdmitInputMappingsOnly()
        {
            var files = Directory.GetDirectories(Path.Combine(CorpusPaths.SpecRoot, "genres"))
                .Select(g => Path.Combine(g, "entities"))
                .Where(Directory.Exists)
                .SelectMany(d => Directory.GetFiles(d, "*.yaml"))
                .ToList();
            Assert.That(files.Any(f => Path.GetFileName(f).StartsWith("input_mapping_")), Is.True);

            foreach (string f in files)
            {
                string name = Path.GetFileName(f);
                bool expected = !name.StartsWith("input_") || name.StartsWith("input_mapping_");
                Assert.That(SpecPackImportMenu.ShouldImport(name, File.ReadAllText(f)), Is.EqualTo(expected), name);
            }
        }

        [Test]
        public void InputFile_DetectedByContentNotName()
        {
            const string mapping = "ActionSet: OnFoot\nBindings:\n  - Action: Jump\n    Inputs:\n      - Device: Keyboard\n        Input: Key.Space\n";
            Assert.That(SpecPackImportMenu.ShouldImport("input_custom.yaml", mapping), Is.True);
            Assert.That(SpecPackImportMenu.ShouldImport("input_custom.yaml", "Actions:\n  - Name: Jump\n"), Is.False);
            Assert.That(SpecPackImportMenu.ShouldImport("input_bad.yaml", "a: [\n"), Is.False);
        }
    }
}
