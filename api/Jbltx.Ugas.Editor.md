# <a id="Jbltx_Ugas_Editor"></a> Namespace Jbltx.Ugas.Editor

### Namespaces

 [Jbltx.Ugas.Editor.Yaml](Jbltx.Ugas.Editor.Yaml.md)

### Classes

 [SpecEntityMapper](Jbltx.Ugas.Editor.SpecEntityMapper.md)

Editor-only conversion of parsed UGAS spec YAML into the runtime ScriptableObject definitions.
This is the re-homed deserialization logic (formerly a runtime layer): the runtime never parses
YAML; it consumes the <code>.asset</code> definitions this mapper produces at import time.

 [SpecPackImportMenu](Jbltx.Ugas.Editor.SpecPackImportMenu.md)

Editor menu helpers for bringing UGAS spec packs into a project. A spec pack ships its
entities as plain <code>.yaml</code>; since the [UgasSpecImporter](Jbltx.Ugas.Editor.UgasSpecImporter.md) binds the dedicated
<code>.ugasentity</code> extension (to avoid hijacking all YAML), this command copies a chosen
folder's entity files into the project under that extension, where they import into SO assets.

 [UgasSpecImporter](Jbltx.Ugas.Editor.UgasSpecImporter.md)

A [ScriptedImporter](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/assetimporters/scriptedimporter) that converts a UGAS spec entity file into the matching
runtime ScriptableObject definition at import time (SPEC packs are an import source only).

### Enums

 [SpecEntityKind](Jbltx.Ugas.Editor.SpecEntityKind.md)

The UGAS entity kind a spec YAML file describes, detected from its root keys.
