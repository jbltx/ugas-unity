using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;

namespace Jbltx.Ugas.Tests.Editor.Conformance
{
    /// <summary>Where the core corpus is read from: <c>UGAS_SPEC_DIR</c>, else the vendored copy.</summary>
    internal static class CorpusPaths
    {
        public static string SpecRoot
        {
            get
            {
                string env = Environment.GetEnvironmentVariable("UGAS_SPEC_DIR");
                if (!string.IsNullOrEmpty(env)) return Path.GetFullPath(env);
                return Path.Combine(RepoRoot(), "ci", "conformance~", "spec");
            }
        }

        public static string CoreDir => Path.Combine(SpecRoot, "conformance", "core");

        public static string PackEntitiesDir(string pack) => Path.Combine(SpecRoot, "genres", pack, "entities");

        public static string ObservedOut
        {
            get
            {
                string env = Environment.GetEnvironmentVariable("UGAS_OBSERVED_OUT");
                if (!string.IsNullOrEmpty(env)) return Path.GetFullPath(env);
                return Path.Combine(RepoRoot(), "ci", "conformance~", "out", "observed.json");
            }
        }

        public static string RepoRoot([CallerFilePath] string thisFile = "") =>
            Path.GetFullPath(Path.Combine(Path.GetDirectoryName(thisFile), "..", "..", ".."));

        public static List<string> ManifestIds()
        {
            var ids = new List<string>();
            string file = Path.Combine(CoreDir, "manifest.json");
            if (!File.Exists(file)) return ids;
            var root = (Dictionary<string, object>)MiniJson.Parse(File.ReadAllText(file));
            foreach (var id in (List<object>)root["scenarios"]) ids.Add((string)id);
            return ids;
        }
    }

    /// <summary>A parsed scenario. Fields keep the corpus's JSON names; see the corpus README.</summary>
    internal sealed class Scenario
    {
        public string Id;
        public Dictionary<string, object> World;  // inline world, or null
        public Dictionary<string, object> Pack;   // pack world, or null
        public List<TimelineEntry> Timeline = new List<TimelineEntry>();
        public double Duration;
        public List<Dictionary<string, object>> Expect = new List<Dictionary<string, object>>();

        public static Scenario Load(string id) => LoadFile(Path.Combine(CorpusPaths.CoreDir, id + ".json"));

        /// <summary>Loads a scenario from any file in the corpus format (the authoring evals' <c>checks/</c> use it too).</summary>
        public static Scenario LoadFile(string path)
        {
            var d = (Dictionary<string, object>)MiniJson.Parse(File.ReadAllText(path));
            var s = new Scenario
            {
                Id = (string)d["id"],
                World = d.TryGetValue("world", out var w) ? (Dictionary<string, object>)w : null,
                Pack = d.TryGetValue("pack", out var p) ? (Dictionary<string, object>)p : null,
                Duration = Num(d["duration"]),
            };
            int index = 0;
            foreach (var o in (List<object>)d["timeline"])
            {
                var e = (Dictionary<string, object>)o;
                s.Timeline.Add(new TimelineEntry
                {
                    Index = index++,
                    At = Num(e["at"]),
                    Apply = (string)e["apply"],
                    Id = e.TryGetValue("id", out var tid) ? (string)tid : null,
                    RemoveAt = e.TryGetValue("remove_at", out var r) ? Num(r) : (double?)null,
                });
            }
            foreach (var o in (List<object>)d["expect"]) s.Expect.Add((Dictionary<string, object>)o);
            return s;
        }

        public static double Num(object o) => Convert.ToDouble(o, CultureInfo.InvariantCulture);

        public TimelineEntry Entry(string id)
        {
            foreach (var e in Timeline) if (e.Id == id) return e;
            throw new InvalidOperationException($"{Id}: no timeline entry with id '{id}'");
        }
    }

    internal sealed class TimelineEntry
    {
        public int Index;
        public double At;
        public string Apply;
        public string Id;
        public double? RemoveAt;
    }
}
