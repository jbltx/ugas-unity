using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Editor;
using Jbltx.Ugas.Editor.Yaml;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// draft.31 short forms (§4.6, §7.6, §9.4.2, §18.2): each reads the same as its long form.
    /// </summary>
    [TestFixture]
    public class ShortFormImportTests
    {
        private static string Imported(string yaml)
        {
            var built = UgasSpecImporter.BuildAll(yaml, "doc.ugasentity", out var errors);
            Assert.That(errors, Is.Empty);
            Assert.That(built.Count, Is.EqualTo(1));
            string json = EditorJsonUtility.ToJson(built[0]);
            Object.DestroyImmediate(built[0]);
            return json;
        }

        private static void AssertSame(string shortForm, string longForm) =>
            Assert.That(Imported(shortForm), Is.EqualTo(Imported(longForm)));

        [Test]
        public void Effect_NumberMagnitudes_ReadAsScalableFloat()
        {
            AssertSame(
                "Name: GE_Haste\nDurationPolicy: HasDuration\nDuration: 5\nModifiers:\n  - Attribute: MoveSpeed\n    Operation: Multiply\n    Magnitude: 0.25\n",
                "Name: GE_Haste\nDurationPolicy: HasDuration\nDuration:\n  Type: ScalableFloat\n  Value: 5\nModifiers:\n  - Attribute: MoveSpeed\n    Operation: Multiply\n    Magnitude:\n      Type: ScalableFloat\n      Value: 0.25\n");
        }

        [TestCase("0")]
        [TestCase("-2")]
        [TestCase(".inf")]
        [TestCase("abc")]
        public void Effect_BadNumberDuration_IsRefused(string value)
        {
            var built = UgasSpecImporter.BuildAll("Name: GE_Blink\nDurationPolicy: HasDuration\nDuration: " + value + "\n",
                "bad.ugasentity", out var errors);
            Assert.That(built, Is.Empty);
            Assert.That(errors.Count, Is.EqualTo(1));
        }

        [Test]
        public void Effect_StringGrantedAbility_IsRefused()
        {
            var built = UgasSpecImporter.BuildAll("Name: GE_Blessing\nDurationPolicy: Infinite\nGrantedAbilities:\n  - GA_Smite\n",
                "bad.ugasentity", out var errors);
            Assert.That(built, Is.Empty);
            Assert.That(errors.Count, Is.EqualTo(1));
        }

        [Test]
        public void Controller_ShortForms_ReadAsLongForms()
        {
            AssertSame(
                "Name: GC_Slime\nAttributeSets:\n  - VitalsSet\n  - Name: MovementSet\n    Attributes:\n      - Name: MoveSpeed\n        BaseValue: 3\nStartupEffects:\n  - GE_Passive_Regen\n  - EffectClass: GE_Slime_Armor\n    Level: 1\n",
                "Name: GC_Slime\nOwnerActor: {}\nAttributeSets:\n  - Name: VitalsSet\n  - Name: MovementSet\n    Attributes:\n      - Name: MoveSpeed\n        BaseValue: 3\nStartupEffects:\n  - EffectClass: GE_Passive_Regen\n  - EffectClass: GE_Slime_Armor\n    Level: 1\n");
        }

        [Test]
        public void Controller_WithoutOwnerActorOrSets_IsDetected()
        {
            var root = (YamlMapping)YamlParser.Parse("Name: GC_Bare\nStartupEffects:\n  - GE_Regen\n");
            Assert.That(SpecEntityMapper.Detect(root), Is.EqualTo(SpecEntityKind.GameplayController));
            var config = ScriptableObject.CreateInstance<GameplayControllerConfig>();
            SpecEntityMapper.PopulateController(config, root);
            Assert.That(config.StartupEffects.Count, Is.EqualTo(1));
            Assert.That(config.StartupEffects[0].EffectClass, Is.EqualTo("GE_Regen"));
            Assert.That(config.StartupEffects[0].Level, Is.EqualTo(1));
            Object.DestroyImmediate(config);
        }

        [Test]
        public void Controller_StringGrantedAbility_ReadsAsAbilityClass()
        {
            var root = (YamlMapping)YamlParser.Parse("Name: GC\nGrantedAbilities:\n  - GA_Hop\n");
            var entry = SpecEntityMapper.EntryMapping(((YamlSequence)root.Get("GrantedAbilities")).Items[0], "AbilityClass");
            Assert.That(YamlParser.AsString(entry.Get("AbilityClass")), Is.EqualTo("GA_Hop"));
        }

        [Test]
        public void TagRegistry_StringEntries_ReadAsTag()
        {
            AssertSame(
                "Tags:\n  - State.Stunned\n  - Tag: State.Alive\n    Description: Entity is alive\n",
                "Tags:\n  - Tag: State.Stunned\n  - Tag: State.Alive\n    Description: Entity is alive\n");
        }
    }
}
