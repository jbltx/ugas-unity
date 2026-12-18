using System;
using System.IO;
using System.Linq;
using Jbltx.Ugas.Editor.Yaml;
using UnityEditor;
using UnityEngine;

namespace Jbltx.Ugas.Editor
{
    /// <summary>
    /// Editor menu helpers for bringing UGAS spec packs into a project. A spec pack ships its
    /// entities as plain <c>.yaml</c>; since the <see cref="UgasSpecImporter"/> binds the dedicated
    /// <c>.ugasentity</c> extension (to avoid hijacking all YAML), this command copies a chosen
    /// folder's entity files into the project under that extension, where they import into SO assets.
    /// </summary>
    public static class SpecPackImportMenu
    {
        [MenuItem("Assets/UGAS/Import Spec Pack…", false, 2000)]
        public static void ImportSpecPack()
        {
            string sourceDir = EditorUtility.OpenFolderPanel(
                "Select a UGAS spec pack folder (containing entities/*.yaml)", "", "");
            if (string.IsNullOrEmpty(sourceDir)) return;

            // Accept either the pack root or its entities/ subfolder.
            string entitiesDir = Directory.Exists(Path.Combine(sourceDir, "entities"))
                ? Path.Combine(sourceDir, "entities")
                : sourceDir;

            string destDir = ResolveSelectedProjectFolder();
            int imported = 0;

            foreach (string yaml in Directory.GetFiles(entitiesDir, "*.yaml"))
            {
                string text = File.ReadAllText(yaml);
                string baseName = Path.GetFileNameWithoutExtension(yaml);
                if (!ShouldImport(Path.GetFileName(yaml), text))
                {
                    // Modifiers and actions are kept as plain .yaml beside the mappings, which read them (§11.5, §11.6).
                    if (IsInputPackContext(Path.GetFileName(yaml), text))
                        File.Copy(yaml, Path.Combine(destDir, baseName + ".yaml"), overwrite: true);
                    continue;
                }

                string destPath = Path.Combine(destDir, baseName + ".ugasentity");
                File.Copy(yaml, destPath, overwrite: true);
                imported++;
            }

            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("UGAS Spec Pack Import",
                $"Imported {imported} entity file(s) into '{destDir}'.\n\n" +
                "Each was copied as a .ugasentity asset. Every entity in it (a file may hold several, " +
                "separated by ---) becomes a ScriptableObject definition.",
                "OK");
        }

        /// <summary>
        /// Whether a spec pack entity file is copied in. Input-layer files (<c>input_*</c>) are admitted
        /// only when they hold an input mapping, detected by content; action sets, actions and modifiers
        /// have no importer yet and are skipped. Other files are always admitted.
        /// </summary>
        public static bool ShouldImport(string fileName, string text)
        {
            if (!fileName.StartsWith("input_", StringComparison.Ordinal)) return true;
            try
            {
                return YamlParser.ParseAll(text).Any(d =>
                    d is YamlMapping m && SpecEntityMapper.Detect(m) == SpecEntityKind.InputMapping);
            }
            catch (YamlParseException)
            {
                return false;
            }
        }

        /// <summary>
        /// Whether an input-layer file the menu does not import holds Input Modifiers (§11.6) or Input Actions
        /// (§11.2): an input mapping in the same folder resolves its modifier names and its actions' value types
        /// from such files, so the menu copies them as plain <c>.yaml</c>.
        /// </summary>
        public static bool IsInputPackContext(string fileName, string text)
        {
            if (!fileName.StartsWith("input_", StringComparison.Ordinal)) return false;
            try
            {
                return YamlParser.ParseAll(text).Any(d => d is YamlMapping m && (InputPackContext.IsModifier(m) || m.Has("ValueType")));
            }
            catch (YamlParseException)
            {
                return false;
            }
        }

        // Returns the currently-selected project folder, or Assets/ if none.
        private static string ResolveSelectedProjectFolder()
        {
            foreach (var obj in Selection.GetFiltered<UnityEngine.Object>(SelectionMode.Assets))
            {
                string path = AssetDatabase.GetAssetPath(obj);
                if (!string.IsNullOrEmpty(path))
                {
                    if (Directory.Exists(path)) return path;
                    string dir = Path.GetDirectoryName(path);
                    if (!string.IsNullOrEmpty(dir)) return dir;
                }
            }
            return "Assets";
        }
    }
}
