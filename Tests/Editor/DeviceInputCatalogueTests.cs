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
        [TestCase("Mouse", "Mouse.Axis.X")]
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

        [TestCase("keyboard", "Key.E")]
        [TestCase("Keybaord", "Key.E")]
        [TestCase("Joystick", "Trigger")]
        [TestCase("touch", "Touch.Button.Hint")]
        [TestCase("custom", "Throttle")]
        public void UnknownDevice_IsImportError(string device, string input)
        {
            var built = UgasSpecImporter.BuildAll(Mapping(device, input), "input_mapping_test.yaml", out var errors);
            Assert.That(built, Is.Empty);
            Assert.That(errors.Single(), Does.Contain($"'{device}'").And.Contain("Keyboard, Mouse, Gamepad, Touch, Gyro, Custom"));
        }

        [Test]
        public void MissingDevice_IsImportError()
        {
            const string yaml = "ActionSet: OnFoot\nBindings:\n  - Action: Slot1\n    Inputs:\n      - Input: Key.E\n";
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            Assert.That(built, Is.Empty);
            Assert.That(errors.Single(), Does.Contain("missing 'Device'").And.Contain("Keyboard, Mouse, Gamepad, Touch, Gyro, Custom"));
        }

        [TestCase("Touch")]
        [TestCase("Custom")]
        public void MissingInput_IsImportError(string device)
        {
            string yaml = $"ActionSet: OnFoot\nBindings:\n  - Action: Slot1\n    Inputs:\n      - Device: {device}\n";
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            Assert.That(built, Is.Empty);
            Assert.That(errors.Single(), Does.Contain("missing 'Input'"));
        }

        private const string Head = "ActionSet: OnFoot\nBindings:\n  - Action: Move\n";

        [TestCase(Head + "    Inputs: [Key.Space]\n", "'Inputs[0]'", "{Device, Input}")]
        [TestCase(Head + "    Inputs:\n      - Key.Space\n", "'Inputs[0]'", "{Device, Input}")]
        [TestCase(Head + "    Inputs:\n      - [Keyboard, Key.Space]\n", "'Inputs[0]'", "{Device, Input}")]
        [TestCase(Head + "    CompositeInputs:\n      Up: Key.W\n", "'CompositeInputs.Up'", "{Device, Input}")]
        [TestCase(Head + "    CompositeInputs:\n      Up:\n", "'CompositeInputs.Up'", "{Device, Input}")]
        [TestCase(Head + "    Inputs: Key.Space\n", "'Inputs' must be a non-empty sequence", "Move")]
        [TestCase(Head + "    Inputs: []\n", "'Inputs' must be a non-empty sequence", "Move")]
        [TestCase(Head + "    CompositeInputs: [Key.W]\n", "'CompositeInputs' must be a mapping", "Move")]
        [TestCase(Head + "    CompositeInputs:\n      Jump:\n        Device: Keyboard\n        Input: Key.W\n", "unknown CompositeInputs slot 'Jump'", "Up, Down")]
        [TestCase(Head + "    Priority: 1\n", "exactly one of 'Inputs' or 'CompositeInputs'", "Move")]
        [TestCase(Head + "    Input: Key.W\n", "unknown field 'Input'", "Move")]
        [TestCase(Head + "    Inputs:\n      - Device: Keyboard\n        Input: Key.W\n        Key: W\n", "unknown field 'Key'", "'Inputs[0]'")]
        [TestCase("ActionSet: OnFoot\nBindings:\n  - Move\n", "binding #0", "expected a mapping")]
        [TestCase("ActionSet: OnFoot\nBindings:\n  - Inputs:\n      - Device: Keyboard\n        Input: Key.W\n", "missing 'Action'", "binding #0")]
        [TestCase("ActionSet: OnFoot\nBindings: []\n", "'Bindings'", "non-empty sequence")]
        public void MalformedShape_IsImportError(string yaml, string expected, string alsoExpected)
        {
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            try
            {
                Assert.That(built, Is.Empty);
                Assert.That(errors, Has.Some.Contains(expected).And.Contains(alsoExpected), string.Join("\n", errors));
            }
            finally
            {
                foreach (var o in built) Object.DestroyImmediate(o);
            }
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

        [TestCase("Gamepad", "Gamepad.LeftStick.X", "Gamepad", "Gamepad.LeftStick.Y")]
        [TestCase("Gamepad", "Gamepad.RightStick.X", "Gamepad", "Gamepad.RightStick.Y")]
        [TestCase("Gamepad", "Gamepad.LeftStick", "Gamepad", "Gamepad.FaceBottom")]
        [TestCase("Gamepad", "Gamepad.LeftTrigger", "Gamepad", "Gamepad.RightTrigger")]
        [TestCase("Gamepad", "Gamepad.FaceBottom", "Gamepad", "Gamepad.RightTrigger")]
        [TestCase("Mouse", "Mouse.Axis.X", "Mouse", "Mouse.Axis.Y")]
        [TestCase("Mouse", "Mouse.Axis", "Keyboard", "Key.LeftShift")]
        [TestCase("Keyboard", "Key.LeftCtrl", "Mouse", "Mouse.Scroll")]
        [TestCase("Gyro", "Gyro.Pitch", "Gyro", "Gyro.Yaw")]
        [TestCase("Gamepad", "Gamepad.LeftShoulder", "Gyro", "Gyro.Roll")]
        public void MultiInputWithAnalogInput_IsNotImportedAsChord(string d1, string i1, string d2, string i2)
        {
            string yaml =
                "ActionSet: OnFoot\n" +
                "Bindings:\n" +
                "  - Action: Move\n" +
                "    Inputs:\n" +
                $"      - Device: {d1}\n        Input: {i1}\n" +
                $"      - Device: {d2}\n        Input: {i2}\n";
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            try
            {
                Assert.That(built, Is.Empty, "an axis binding must not import as a digital chord");
                Assert.That(errors.Single(), Does.Contain("'Move'").And.Contain("not supported yet"));
            }
            finally
            {
                foreach (var o in built) Object.DestroyImmediate(o);
            }
        }

        [TestCase("Mouse", "Mouse.Axis")]
        [TestCase("Gamepad", "Gamepad.LeftStick")]
        [TestCase("Gamepad", "Gamepad.RightStick")]
        public void Single2DInput_IsNotImported(string device, string input)
        {
            string yaml = "ActionSet: OnFoot\nBindings:\n  - Action: Look\n    Inputs:\n" +
                          $"      - Device: {device}\n        Input: {input}\n";
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            try
            {
                Assert.That(built, Is.Empty, "a 2D input must not import as a scalar Simple binding");
                Assert.That(errors.Single(), Does.Contain("'Look'").And.Contain("not supported yet"));
            }
            finally
            {
                foreach (var o in built) Object.DestroyImmediate(o);
            }
        }

        [TestCase("Mouse", "Mouse.Axis", "2D input")]
        [TestCase("Gamepad", "Gamepad.LeftStick", "2D input")]
        [TestCase("Gamepad", "Gamepad.RightTrigger", "digital input")]
        [TestCase("Gamepad", "Gamepad.LeftStick.X", "digital input")]
        [TestCase("Mouse", "Mouse.Scroll", "digital input")]
        [TestCase("Gyro", "Gyro.Yaw", "digital input")]
        public void AnalogCompositeSlot_IsNotImported(string device, string input, string reason)
        {
            string yaml = "ActionSet: OnFoot\nBindings:\n  - Action: Move\n    CompositeInputs:\n" +
                          $"      Up:\n        Device: {device}\n        Input: {input}\n" +
                          "      Down:\n        Device: Keyboard\n        Input: Key.S\n";
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            try
            {
                Assert.That(built, Is.Empty, "a composite slot is read as one digital scalar");
                Assert.That(errors.Single(), Does.Contain("'CompositeInputs.Up'").And.Contain(reason));
            }
            finally
            {
                foreach (var o in built) Object.DestroyImmediate(o);
            }
        }

        [TestCase("Keyboard", "Key.W")]
        [TestCase("Gamepad", "Gamepad.DPad.Up")]
        [TestCase("Touch", "Touch.Button.Hint")]
        [TestCase("Custom", "PedalUp")]
        public void DigitalOrUncataloguedCompositeSlot_Imports(string device, string input)
        {
            string yaml = "ActionSet: OnFoot\nBindings:\n  - Action: Move\n    CompositeInputs:\n" +
                          $"      Up:\n        Device: {device}\n        Input: {input}\n";
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            try
            {
                Assert.That(errors, Is.Empty);
                Assert.That(built, Has.Count.EqualTo(1));
            }
            finally
            {
                foreach (var o in built) Object.DestroyImmediate(o);
            }
        }

        [TestCase("Gamepad", "Gamepad.RightTrigger")]
        [TestCase("Gamepad", "Gamepad.LeftStick.X")]
        [TestCase("Mouse", "Mouse.Axis.Y")]
        [TestCase("Mouse", "Mouse.Scroll")]
        [TestCase("Gyro", "Gyro.Yaw")]
        public void SingleScalarAxis_ImportsAsSimple(string device, string input)
        {
            string yaml = "ActionSet: OnFoot\nBindings:\n  - Action: Throttle\n    Inputs:\n" +
                          $"      - Device: {device}\n        Input: {input}\n";
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            try
            {
                Assert.That(errors, Is.Empty);
                Assert.That(((InputMappingDefinition)built.Single()).Bindings[0].Kind, Is.EqualTo(BindingKind.Simple));
            }
            finally
            {
                foreach (var o in built) Object.DestroyImmediate(o);
            }
        }

        [TestCase("Keyboard", "Key.LeftShift", "Keyboard", "Key.1")]
        [TestCase("Keyboard", "Key.X", "Keyboard", "Key.Y")]
        [TestCase("Gamepad", "Gamepad.LeftShoulder", "Gamepad", "Gamepad.FaceBottom")]
        [TestCase("Keyboard", "Key.LeftCtrl", "Mouse", "Mouse.LeftButton")]
        public void ButtonChord_StillImportsAsChord(string d1, string i1, string d2, string i2)
        {
            string yaml =
                "ActionSet: OnFoot\n" +
                "Bindings:\n" +
                "  - Action: AltSlot\n" +
                "    Inputs:\n" +
                $"      - Device: {d1}\n        Input: {i1}\n" +
                $"      - Device: {d2}\n        Input: {i2}\n";
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            try
            {
                Assert.That(errors, Is.Empty);
                Assert.That(((InputMappingDefinition)built.Single()).Bindings[0].Kind, Is.EqualTo(BindingKind.Chord));
            }
            finally
            {
                foreach (var o in built) Object.DestroyImmediate(o);
            }
        }

        [TestCase("Touch", "Touch.Region.Left.X", "Touch", "Touch.Region.Left.Y", "Touch.Region.Left.X")]
        [TestCase("Keyboard", "Key.LeftShift", "Custom", "Throttle", "Throttle")]
        public void MultiInputWithUncataloguedInput_IsRejected(string d1, string i1, string d2, string i2, string named)
        {
            string yaml =
                "ActionSet: OnFoot\n" +
                "Bindings:\n" +
                "  - Action: Move\n" +
                "    Inputs:\n" +
                $"      - Device: {d1}\n        Input: {i1}\n" +
                $"      - Device: {d2}\n        Input: {i2}\n";
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            try
            {
                Assert.That(built.OfType<InputMappingDefinition>(), Is.Empty);
                Assert.That(errors, Has.Some.Contains("not supported yet").And.Contains(named));
            }
            finally
            {
                foreach (var o in built) Object.DestroyImmediate(o);
            }
        }

        [TestCase("Touch", "Touch.Region.Left.X")]
        [TestCase("Custom", "Throttle")]
        public void SingleUncataloguedInput_ImportsAsSimple(string device, string input)
        {
            string yaml = "ActionSet: OnFoot\nBindings:\n  - Action: Throttle\n    Inputs:\n" +
                          $"      - Device: {device}\n        Input: {input}\n";
            var built = UgasSpecImporter.BuildAll(yaml, "input_mapping_test.yaml", out var errors);
            try
            {
                Assert.That(errors, Is.Empty);
                Assert.That(((InputMappingDefinition)built.Single()).Bindings[0].Kind, Is.EqualTo(BindingKind.Simple));
            }
            finally
            {
                foreach (var o in built) Object.DestroyImmediate(o);
            }
        }

        [Test]
        public void EveryCataloguedInput_HasAClass()
        {
            foreach (var device in new[] { "Keyboard", "Mouse", "Gamepad", "Gyro" })
            {
                Assert.That(DeviceInputCatalogue.NamesOf(device), Is.Not.Empty, device);
                foreach (var input in DeviceInputCatalogue.NamesOf(device))
                    Assert.That(DeviceInputCatalogue.Classify(device, input), Is.Not.Null, $"{device} {input}");
            }
            Assert.That(DeviceInputCatalogue.Classify("Custom", "Throttle"), Is.Null);
            Assert.That(DeviceInputCatalogue.Classify("Gamepad", "Gamepad.A"), Is.Null);
        }

        // §11.4 table rows: names in the "Axis" rows are analog, the rest are buttons.
        [TestCase("Mouse", "Mouse.Scroll", InputClass.Axis)]
        [TestCase("Mouse", "Mouse.Axis", InputClass.Axis2D)]
        [TestCase("Mouse", "Mouse.Axis.X", InputClass.Axis)]
        [TestCase("Gamepad", "Gamepad.LeftStick", InputClass.Axis2D)]
        [TestCase("Gamepad", "Gamepad.LeftStick.Y", InputClass.Axis)]
        [TestCase("Gamepad", "Gamepad.LeftTrigger", InputClass.Axis)]
        [TestCase("Gamepad", "Gamepad.RightStick", InputClass.Axis2D)]
        [TestCase("Gyro", "Gyro.Roll", InputClass.Axis)]
        [TestCase("Keyboard", "Key.X", InputClass.Button)]
        [TestCase("Gamepad", "Gamepad.LeftStickPress", InputClass.Button)]
        [TestCase("Gamepad", "Gamepad.DPad.Up", InputClass.Button)]
        [TestCase("Mouse", "Mouse.LeftButton", InputClass.Button)]
        public void Classify_FollowsSpecTableRows(string device, string input, InputClass expected)
            => Assert.That(DeviceInputCatalogue.Classify(device, input), Is.EqualTo(expected));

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
                // (survival-crafting PC, action PC and gamepad mappings at draft.17), and so are multi-input axis bindings
                // (§11.5 axis binding, e.g. shooter gamepad Move and mouse Look) until the runtime has an axis binding kind,
                // and so are single 2D inputs (racing gamepad Look on Gamepad.RightStick) until the runtime reads vectors.
                failures.AddRange(errors.Where(e => !e.Contains("could not determine entity kind") && !e.Contains("not supported yet"))
                    .Select(e => $"{file}: {e}"));
                foreach (var o in built) Object.DestroyImmediate(o);
            }
            Assert.That(failures, Is.Empty);
            Assert.That(mappings, Is.EqualTo(5), "the genre packs' input mappings without unsupported fields, axis bindings or single 2D inputs were imported: exactly 5 at draft.17 (racing gamepad dropped for its RightStick Look)");
        }
    }
}
