using System;
using System.Collections.Generic;

namespace Jbltx.Ugas.Tests.Editor.Conformance
{
    /// <summary>
    /// Places where the driver does a job the runtime should do. A scenario that passes only through
    /// one of these is not evidence about the runtime, so it is listed here and reported as a known
    /// failure. Remove a workaround, and its scenario ids, in the PR that fixes the runtime gap.
    /// Set <c>UGAS_DRIVER_WORKAROUNDS_OFF</c> (e.g. "R13") to run without them.
    /// </summary>
    internal static class DriverWorkarounds
    {
        /// <summary>R13: the importer's YamlParser merges `---` documents; the driver splits entity files itself.</summary>
        public const string SplitDocuments = "R13";

        /// <summary>Workaround → the scenarios that pass only because of it (measured by turning each off).</summary>
        public static readonly Dictionary<string, string[]> Dependents = new Dictionary<string, string[]>
        {
            [SplitDocuments] = new[]
            {
                "G06-action-super-mushroom", "G08-puzzle-combo-and-cascade",
                "G07-action-invincibility-star", // also a known failure (R3)
            },
        };

        public static bool Enabled(string workaround)
        {
            string off = Environment.GetEnvironmentVariable("UGAS_DRIVER_WORKAROUNDS_OFF");
            if (string.IsNullOrEmpty(off)) return true;
            foreach (var part in off.Split(',')) if (part.Trim() == workaround) return false;
            return true;
        }

        /// <summary>The workarounds a scenario passes through, or null.</summary>
        public static string ReasonFor(string id)
        {
            var hits = new List<string>();
            foreach (var kv in Dependents)
                if (Array.IndexOf(kv.Value, id) >= 0) hits.Add(kv.Key);
            return hits.Count == 0 ? null : $"passes through a driver workaround ({string.Join(", ", hits)})";
        }
    }
}
