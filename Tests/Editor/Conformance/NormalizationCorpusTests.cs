using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Jbltx.Ugas.Editor;
using Jbltx.Ugas.Editor.Yaml;
using NUnit.Framework;

namespace Jbltx.Ugas.Tests.Editor.Conformance
{
    /// <summary>
    /// The spec's normalization corpus (<c>conformance/normalization</c>): each case's <c>input</c> is run through
    /// <see cref="SpecEntityMapper.ReadShortForms"/> and compared to <c>expected</c> as JSON values (numbers by value,
    /// key order ignored, list order kept); <c>expected</c> must also be a fixed point.
    /// </summary>
    [TestFixture]
    [Category("Conformance")]
    public class NormalizationCorpusTests
    {
        /// <summary>
        /// Cases whose form the mapper reads while building entities, not in <c>ReadShortForms</c>, so the rewritten
        /// document keeps the short form → why. They are not comparable at the document level.
        /// </summary>
        internal static readonly Dictionary<string, string> NotComparable = new Dictionary<string, string>
        {
            ["F01-number-modifier-magnitude"] = "a number for a ScalableFloat is read by the mapper",
            ["F02-number-duration"] = "a number for a ScalableFloat is read by the mapper",
            ["F03-number-period"] = "a number for a period is read by the mapper",
            ["F04-inferred-has-duration"] = "an inferred durationPolicy is read by the mapper",
            ["F05-inferred-instant"] = "an inferred durationPolicy is read by the mapper",
            ["F06-controller-attribute-set-name"] = "a plain-name entry is read by the mapper",
            ["F07-controller-ability-name"] = "a plain-name entry is read by the mapper",
            ["F08-controller-startup-effect-name"] = "a plain-name entry is read by the mapper",
            ["F09-registry-tag-name"] = "a plain-name entry is read by the mapper",
            ["F10-placement-startup-effect-name"] = "a scene: the importer does not build scenes",
            ["F11-ability-effects-name"] = "an ability's effects list is read by the mapper as apply tasks",
            ["F12-ability-effects-target"] = "an ability's effects list is read by the mapper as apply tasks",
            ["F13-ability-effects-self"] = "an ability's effects list is read by the mapper as apply tasks",
            ["F22-qualified-attribute-override"] = "a scene: the importer does not build scenes",
            ["F23-kind-effect"] = "a kind alias is read by Detect, not rewritten",
            ["F24-kind-ability"] = "a kind alias is read by Detect, not rewritten",
            ["F25-kind-controller"] = "a kind alias is read by Detect, not rewritten",
            ["F26-number-area-radius"] = "a number for a ScalableFloat is read by the mapper",
            ["T18-duration-group"] = "the group's seconds become a number duration, a number for a ScalableFloat is read by the mapper",
            ["T20-duration-group-seconds"] = "an inferred durationPolicy is read by the mapper",
            ["C01-effect-tolerated-and-short"] = "a number for a ScalableFloat is read by the mapper",
            ["C02-effect-format-forms"] = "an inferred durationPolicy is read by the mapper; also number magnitudes",
            ["C04-controller-mixed"] = "a kind alias is read by Detect, not rewritten; also plain-name entries",
            ["C05-ability-mixed"] = "an ability's effects list is read by the mapper as apply tasks",
            ["C06-registry-mixed"] = "a plain-name entry is read by the mapper",
        };

        /// <summary>Comparable cases the runtime gets wrong today → why. Remove an entry when it passes.</summary>
        internal static readonly Dictionary<string, string> KnownGaps = new Dictionary<string, string>
        {
            ["F15-ability-description-beside-metadata"] = "Detect does not see an ability with only name, description and metadata, so the root description is not moved",
        };

        private static string Dir => Path.Combine(CorpusPaths.SpecRoot, "conformance", "normalization");

        private static IEnumerable<string> Cases()
        {
            string manifest = Path.Combine(Dir, "manifest.json");
            if (!File.Exists(manifest)) return Enumerable.Empty<string>();
            var m = (Dictionary<string, object>)MiniJson.Parse(File.ReadAllText(manifest));
            return ((List<object>)m["cases"]).Cast<string>();
        }

        [TestCaseSource(nameof(Cases))]
        public void Case(string id)
        {
            var c = (Dictionary<string, object>)MiniJson.Parse(File.ReadAllText(Path.Combine(Dir, id + ".json")));
            if (NotComparable.TryGetValue(id, out var why)) Assert.Ignore("not comparable at the document level: " + why);
            if (KnownGaps.TryGetValue(id, out var gap)) Assert.Ignore("known gap: " + gap);
            var expected = c["expected"];

            string diff = Diff(Normalize(c["input"], out var err), expected, "");
            Assert.That(err, Is.Null, $"{id}: input refused: {err}");
            Assert.That(diff, Is.Null, $"{id}: input → {diff}");

            string fixedDiff = Diff(Normalize(expected, out var err2), expected, "");
            Assert.That(err2, Is.Null, $"{id}: expected refused: {err2}");
            Assert.That(fixedDiff, Is.Null, $"{id}: expected is not a fixed point → {fixedDiff}");
        }

        private static object Normalize(object doc, out string error)
        {
            var node = YamlParser.Parse(SchemaCorpusTests.ToBlockYaml(doc));
            error = node is YamlMapping m ? SpecEntityMapper.ReadShortForms(m) : null;
            return ToJson(node);
        }

        private static object ToJson(YamlNode n)
        {
            switch (n)
            {
                case YamlMapping m:
                    var d = new Dictionary<string, object>();
                    foreach (var k in m.Keys) d[k] = ToJson(m.Get(k));
                    return d;
                case YamlSequence s: return s.Items.Select(ToJson).ToList();
                case YamlScalar sc:
                    if (sc.WasQuoted) return sc.Raw;
                    if (sc.Raw == "null" || sc.Raw == "~" || sc.Raw == "") return null;
                    if (sc.Raw == "true") return true;
                    if (sc.Raw == "false") return false;
                    if (double.TryParse(sc.Raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var v)) return v;
                    return sc.Raw;
                default: return null;
            }
        }

        private static string Show(object v) => v == null ? "null" : MiniJson.Write(v);

        /// <summary>The first difference as <c>path: got X, expected Y</c>, or null when equal.</summary>
        private static string Diff(object got, object exp, string path)
        {
            string at = path.Length == 0 ? "(root)" : path;
            if (got is Dictionary<string, object> gm && exp is Dictionary<string, object> em)
            {
                foreach (var k in em.Keys)
                    if (!gm.ContainsKey(k)) return $"{at}: missing {k} (expected {Show(em[k])})";
                foreach (var k in gm.Keys)
                    if (!em.ContainsKey(k)) return $"{at}: extra {k} = {Show(gm[k])}";
                foreach (var k in em.Keys)
                    if (Diff(gm[k], em[k], path + "/" + k) is string d) return d;
                return null;
            }
            if (got is List<object> gl && exp is List<object> el)
            {
                if (gl.Count != el.Count) return $"{at}: got {Show(got)}, expected {Show(exp)}";
                for (int i = 0; i < gl.Count; i++)
                    if (Diff(gl[i], el[i], path + "/" + i) is string d) return d;
                return null;
            }
            if (got is double gd && exp is double ed) return gd == ed ? null : $"{at}: got {gd}, expected {ed}";
            return Equals(got, exp) ? null : $"{at}: got {Show(got)}, expected {Show(exp)}";
        }
    }
}
