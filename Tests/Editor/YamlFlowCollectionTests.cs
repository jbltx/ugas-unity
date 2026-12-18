using Jbltx.Ugas.Definitions;
using Jbltx.Ugas.Editor;
using Jbltx.Ugas.Editor.Yaml;
using NUnit.Framework;
using UnityEngine;

namespace Jbltx.Ugas.Tests.Editor
{
    /// <summary>
    /// Flow mappings and sequences are valid YAML in pack entity files. The parser reads them, nested
    /// and across lines, and rejects constructs it does not support instead of losing their values.
    /// </summary>
    public class YamlFlowCollectionTests
    {
        private static YamlMapping Map(string yaml) => (YamlMapping)YamlParser.Parse(yaml);

        [Test]
        public void FlowMappingAsValue()
        {
            var m = Map("Magnitude: {Type: ScalableFloat, Value: -30}\n");
            var mag = m.Get("Magnitude").AsMapping;
            Assert.That(mag, Is.Not.Null);
            Assert.That(YamlParser.AsString(mag.Get("Type")), Is.EqualTo("ScalableFloat"));
            Assert.That(YamlParser.AsFloat(mag.Get("Value")), Is.EqualTo(-30f));
        }

        [Test]
        public void FlowMappingsAsSequenceItems()
        {
            var m = Map("Attributes:\n  - {Name: Health, BaseValue: 100}\n  - {Name: Mana}\n");
            var items = m.Get("Attributes").AsSequence.Items;
            Assert.That(items, Has.Count.EqualTo(2));
            Assert.That(YamlParser.AsString(items[0].AsMapping.Get("Name")), Is.EqualTo("Health"));
            Assert.That(YamlParser.AsFloat(items[0].AsMapping.Get("BaseValue")), Is.EqualTo(100f));
            Assert.That(items[1].AsMapping.Has("BaseValue"), Is.False);
        }

        [Test]
        public void FlowSequences_IncludingEmptyAndNested()
        {
            var m = Map("Tags: [A.B, C]\nNone: []\nGrid: [[1, 2], [3]]\nEmpty: {}\n");
            Assert.That(YamlParser.AsStringList(m.Get("Tags")), Is.EqualTo(new[] { "A.B", "C" }));
            Assert.That(m.Get("None").AsSequence.Items, Is.Empty);
            var grid = m.Get("Grid").AsSequence.Items;
            Assert.That(grid[0].AsSequence.Items, Has.Count.EqualTo(2));
            Assert.That(YamlParser.AsInt(grid[1].AsSequence.Items[0]), Is.EqualTo(3));
            Assert.That(m.Get("Empty").AsMapping.Keys, Is.Empty);
        }

        [Test]
        public void NestedFlowInFlow_AndInlineMapItem()
        {
            var m = Map("Modifiers:\n  - Attribute: Health\n    Magnitude: {Type: ScalableFloat, Curve: {Name: C, Points: [0, 1]}}\n");
            var mod = m.Get("Modifiers").AsSequence.Items[0].AsMapping;
            var curve = mod.Get("Magnitude").AsMapping.Get("Curve").AsMapping;
            Assert.That(YamlParser.AsString(curve.Get("Name")), Is.EqualTo("C"));
            Assert.That(curve.Get("Points").AsSequence.Items, Has.Count.EqualTo(2));
        }

        [Test]
        public void QuotedScalars_KeepCommasBracketsAndColons()
        {
            var m = Map("X: {A: \"a, b}\", 'B': 'it''s [x]', C: \"k: v\", D: \"q\\\"\"}  # trailing\n");
            var x = m.Get("X").AsMapping;
            Assert.That(YamlParser.AsString(x.Get("A")), Is.EqualTo("a, b}"));
            Assert.That(YamlParser.AsString(x.Get("B")), Is.EqualTo("it's [x]"));
            Assert.That(YamlParser.AsString(x.Get("C")), Is.EqualTo("k: v"));
            Assert.That(YamlParser.AsString(x.Get("D")), Is.EqualTo("q\""));
            Assert.That(x.Get("A").AsScalar.WasQuoted, Is.True);
        }

        [Test]
        public void FlowCollectionSpanningLines_WithTrailingComma()
        {
            var m = Map("X: {\n  A: 1,  # one\n  B: [2,\n     3],\n}\nY: 4\n");
            var x = m.Get("X").AsMapping;
            Assert.That(YamlParser.AsInt(x.Get("A")), Is.EqualTo(1));
            Assert.That(x.Get("B").AsSequence.Items, Has.Count.EqualTo(2));
            Assert.That(YamlParser.AsInt(m.Get("Y")), Is.EqualTo(4));
        }

        [Test]
        public void PlainScalarsWithColonsAndEmptyValues()
        {
            var m = Map("X: {Url: a:b, Empty: , Last:}\n");
            var x = m.Get("X").AsMapping;
            Assert.That(YamlParser.AsString(x.Get("Url")), Is.EqualTo("a:b"));
            Assert.That(YamlParser.AsString(x.Get("Empty")), Is.Null);
            Assert.That(x.Has("Last"), Is.True);
        }

        [Test]
        public void ApostropheInsidePlainScalar_IsText()
        {
            var m = Map("Metadata: {Description: Hero's attack, Tags: [It's, ok]}  # note\nNote: Hero's # gone\n");
            var meta = m.Get("Metadata").AsMapping;
            Assert.That(YamlParser.AsString(meta.Get("Description")), Is.EqualTo("Hero's attack"));
            Assert.That(YamlParser.AsStringList(meta.Get("Tags")), Is.EqualTo(new[] { "It's", "ok" }));
            Assert.That(YamlParser.AsString(m.Get("Note")), Is.EqualTo("Hero's"));
        }

        [Test]
        public void QuotedScalarSpanningLines_KeepsHashAndStripsLaterComment()
        {
            var m = Map("X: {A: \"hello\n  # world\", B: 'x\n  y'}  # c\nY: [\"a\n  b\" # c\n  ]\n");
            var x = m.Get("X").AsMapping;
            Assert.That(YamlParser.AsString(x.Get("A")), Is.EqualTo("hello # world"));
            Assert.That(YamlParser.AsString(x.Get("B")), Is.EqualTo("x y"));
            Assert.That(YamlParser.AsStringList(m.Get("Y")), Is.EqualTo(new[] { "a b" }));
        }

        [Test]
        public void PlainScalarContinuingWithApostrophe_IsText()
        {
            var m = Map("X: {Description: The\n  '80s hero, Tags: [a\n  'b]}\n");
            var x = m.Get("X").AsMapping;
            Assert.That(YamlParser.AsString(x.Get("Description")), Is.EqualTo("The '80s hero"));
            Assert.That(YamlParser.AsStringList(x.Get("Tags")), Is.EqualTo(new[] { "a 'b" }));
        }

        [TestCase("X: {A: \"GE_Fire\\\n  ball\"}\n")]
        [TestCase("X: {A: \"a\n\n  b\"}\n")]
        [TestCase("X: {A: 'a\n\n  b'}\n")]
        public void UnsupportedQuotedFolding_Throws(string yaml)
        {
            Assert.Throws<YamlParseException>(() => YamlParser.Parse(yaml));
        }

        [Test]
        public void TwoRootFlowMappingsWithoutSeparator_Throws()
        {
            Assert.Throws<YamlParseException>(() => YamlParser.ParseAll("{Name: A}\n{Name: B}\n"));
            Assert.That(YamlParser.ParseAll("{Name: A}\n---\n{Name: B}\n"), Has.Count.EqualTo(2));
        }

        [TestCase("Tags: [A\n---\nB]\n")]
        [TestCase("Tags: {A: 1,\n...\n}\n")]
        [TestCase("X: {A: 1\n")]
        [TestCase("X: [1, 2\n")]
        [TestCase("X: {A: 1} junk\n")]
        [TestCase("X: {A: 1 B: 2}\n")]
        [TestCase("X: [a: 1]\n")]
        [TestCase("X: [1, , 2]\n")]
        [TestCase("X: {A: \"open}\n")]
        [TestCase("X: &anchor 1\n")]
        [TestCase("X: *alias\n")]
        [TestCase("X: |\n  text\n")]
        [TestCase("X: {A: *alias}\n")]
        public void UnsupportedOrMalformed_Throws(string yaml)
        {
            Assert.Throws<YamlParseException>(() => YamlParser.Parse(yaml));
        }

        [Test]
        public void Importer_ReadsFlowMagnitude()
        {
            var so = ScriptableObject.CreateInstance<GameplayEffectDefinition>();
            SpecEntityMapper.PopulateEffect(so, Map(
                "Name: GE_Fireball\nDurationPolicy: Instant\nModifiers:\n" +
                "  - {Attribute: Health, Operation: Add, Magnitude: {Type: ScalableFloat, Value: -30}}\n"));
            Assert.That(so.Modifiers, Has.Count.EqualTo(1));
            Assert.That(so.Modifiers[0].Attribute, Is.EqualTo("Health"));
            Object.DestroyImmediate(so);
        }

        [Test]
        public void ControllerAttributeWithoutBaseValue_KeepsSetDefault()
        {
            var so = ScriptableObject.CreateInstance<GameplayControllerConfig>();
            SpecEntityMapper.PopulateController(so, Map(
                "Name: Hero\nAttributeSets:\n  - Name: Vitals\n    Attributes:\n" +
                "      - Name: Health\n      - {Name: Armor, BaseValue: 25}\n"));
            Assert.That(so.StartingAttributeValues, Has.Count.EqualTo(1),
                "an attribute without BaseValue records no override, so the set's DefaultBaseValue applies");
            Assert.That(so.StartingAttributeValues[0].AttributeName, Is.EqualTo("Armor"));
            Assert.That(so.StartingAttributeValues[0].BaseValue, Is.EqualTo(25f));
            Object.DestroyImmediate(so);
        }

        [Test]
        public void TabInFlowContinuationLine_IsRejected()
        {
            Assert.Throws<YamlParseException>(() =>
                YamlParser.Parse("Magnitude: {\n Type:\tScalableFloat,\n Value:\t-30\n}\n"));
        }

        [Test]
        public void PlainScalarAcrossBlankLine_IsRejected()
        {
            Assert.Throws<YamlParseException>(() => YamlParser.Parse("X: {Description: first\n\n second}\n"));
        }

        [Test]
        public void PlainScalarAfterComment_IsRejected()
        {
            Assert.Throws<YamlParseException>(() => YamlParser.Parse("X: [A # note\n B]\n"));
            Assert.Throws<YamlParseException>(() => YamlParser.Parse("X: [\n A\n # note\n B]\n"));
        }

        [Test]
        public void BlankAndCommentLinesBetweenFlowEntries_AreAccepted()
        {
            var m = Map("X: [A, # note\n\n # more\n B\n # c\n , C]\n");
            var items = m.Get("X").AsSequence.Items;
            Assert.That(items, Has.Count.EqualTo(3));
            Assert.That(YamlParser.AsString(items[1]), Is.EqualTo("B"));
        }

        [Test]
        public void PlainScalarAcrossLines_FoldsWithSpace()
        {
            var m = Map("X: {Description: first\n second}\n");
            Assert.That(YamlParser.AsString(m.Get("X").AsMapping.Get("Description")), Is.EqualTo("first second"));
        }

        [Test]
        public void KeyColonDirectlyFollowedByFlowCollection_IsRejected()
        {
            Assert.Throws<YamlParseException>(() => YamlParser.Parse("X: {Tags:[A, B]}\n"));
            Assert.Throws<YamlParseException>(() => YamlParser.Parse("X: {Magnitude:{Type: ScalableFloat, Value: -30}}\n"));
        
        }
    }
}
