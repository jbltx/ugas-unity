using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Jbltx.Ugas.Editor;
using Jbltx.Ugas.Input;
using Jbltx.Ugas.Tests.Editor.Conformance;
using NUnit.Framework;
using Object = UnityEngine.Object;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// §11.4: Keyboard, Mouse, Gamepad and Gyro input names are a closed catalogue. The importer rejects an
    /// input mapping that binds a name outside it, and every vendored pack still imports.
    /// </summary>
    [TestFixture]
    public class DeviceInputCatalogueTests
    {
        private static string Mapping(string device, string input) =>
            "ActionSet: OnFoot\n" +
            "Bindings:\n" +
            "  - Action: Slot1\n" +
            "    Inputs:\n" +
            $"      - Device: {device}\n" +
            $"        Input: {input}\n";

        [TestCase("Keyboard", "Key.1")]
        [TestCase("Mouse", "Mouse.Axis")]
        [TestCase("Gamepad", "Gamepad.Start")]
        [TestCase("Gyro", "Gyro.Yaw")]
        [TestCase("Touch", "Touch.Button.Hint")]
        [TestCase("Custom", "Throttle")]
        public void CataloguedOrUncataloguedDevice_Imports(string device, string input)
        {
            var built = UgasSpecImporter.BuildAll(Mapping(device, input), "input_mapping_test.yaml", out var errors);
            try
            {
                Assert.That(errors, Is.Empty);
                Assert.That(built, Has.Count.EqualTo(1));
                var mapping = (InputMappingDefinition)built[0];
                Assert.That(mapping.ActionSet, Is.EqualTo("OnFoot"));
                Assert.That(mapping.Bindings[0].Inputs[0].Input, Is.EqualTo(input));
            }
            finally
            {
                foreach (var o in built) Object.DestroyImmediate(o);
            }
        }

        [TestCase("Keyboard", "Key.Digit1")]
        [TestCase("Mouse", "Mouse.LeftButton.Double")]
        [TestCase("Gamepad", "Gamepad.A")]
        public void NameOutsideCatalogue_IsImportError(string device, string input)
        {
            var built = UgasSpecImporter.BuildAll(Mapping(device, input), "input_mapping_test.yaml", out var errors);
            Assert.That(built, Is.Empty);
            Assert.That(errors, Has.Count.EqualTo(1));
            Assert.That(errors[0], Does.Contain($"'{input}'").And.Contain("§11.4").And.Contain(device));
        }

        [Test]
        public void CompositeSlotOutsideCatalogue_IsImportError()
        {
            const string yaml =
                "ActionSet: OnFoot\n" +
                "Bindings:\n" +
                "  - Action: Move\n" +
                "    CompositeInputs:\n" +
                "      Up:\n" +
                "        Device: Keyboard\n" +
                "        Input: Key.Up\n";
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            Assert.That(built, Is.Empty);
            Assert.That(errors.Single(), Does.Contain("'Key.Up'"));
        }

        [TestCase("    HoldThreshold: 0.25\n", "HoldThreshold")]
        [TestCase("    Tags:\n      RequiredTags:\n        - State.Airborne\n", "Tags")]
        [TestCase("        CustomDeviceName: FlightStick\n", "CustomDeviceName")]
        public void UnsupportedBindingField_IsImportError(string extra, string field)
        {
            string yaml = Mapping("Keyboard", "Key.E") + extra;
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            try
            {
                Assert.That(built, Is.Empty, "a binding using an unsupported field must not import with different behaviour");
                Assert.That(errors.Single(), Does.Contain($"'{field}'").And.Contain("not supported yet"));
            }
            finally
            {
                foreach (var o in built) Object.DestroyImmediate(o);
            }
        }

        private static IEnumerable<string> VendoredEntityFiles()
        {
            string root = CorpusPaths.SpecRoot;
            var dirs = new List<string>();
            dirs.AddRange(Directory.GetDirectories(Path.Combine(root, "genres")).Select(g => Path.Combine(g, "entities")));
            string tasks = Path.Combine(root, "evals", "tasks");
            if (Directory.Exists(tasks))
                dirs.AddRange(Directory.GetDirectories(tasks, "entities", SearchOption.AllDirectories)
                    .Where(d => d.Contains(Path.DirectorySeparatorChar + "reference" + Path.DirectorySeparatorChar)));
            return dirs.Where(Directory.Exists)
                .SelectMany(d => Directory.GetFiles(d, "*.yaml"))
                .OrderBy(f => f, StringComparer.Ordinal);
        }

        [Test]
        public void EveryVendoredPack_ImportsWithoutCatalogueErrors()
        {
            var failures = new List<string>();
            int mappings = 0;
            foreach (string file in VendoredEntityFiles())
            {
                var built = UgasSpecImporter.BuildAll(File.ReadAllText(file), Path.GetFileName(file), out var errors);
                mappings += built.Count(o => o is InputMappingDefinition);
                // Action sets, actions, modifiers and scenes are not imported yet; that error predates the catalogue.
                // Bindings using HoldThreshold or Tags are rejected on purpose until the runtime supports them
                // (survival-crafting PC, action PC and gamepad mappings at draft.17).
                failures.AddRange(errors.Where(e => !e.Contains("could not determine entity kind") && !e.Contains("not supported yet"))
                    .Select(e => $"{file}: {e}"));
                foreach (var o in built) Object.DestroyImmediate(o);
            }
            Assert.That(failures, Is.Empty);
            Assert.That(mappings, Is.GreaterThanOrEqualTo(12), "the genre packs' input mappings without unsupported fields were imported");
        }
    }
}
