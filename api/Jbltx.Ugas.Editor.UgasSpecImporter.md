# <a id="Jbltx_Ugas_Editor_UgasSpecImporter"></a> Class UgasSpecImporter

Namespace: [Jbltx.Ugas.Editor](Jbltx.Ugas.Editor.md)  

A [ScriptedImporter](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/assetimporters/scriptedimporter) that converts a UGAS spec entity file into the matching
runtime ScriptableObject definition at import time (SPEC packs are an import source only).

```csharp
[ScriptedImporter(10, "ugasentity")]
public sealed class UgasSpecImporter : ScriptedImporter
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[AssetImporter](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/assetimporter) ← 
[ScriptedImporter](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/assetimporters/scriptedimporter) ← 
[UgasSpecImporter](Jbltx.Ugas.Editor.UgasSpecImporter.md)

## Remarks

<p>Bound to the <code>.ugasentity</code> extension. Because a ScriptedImporter claims an extension
project-wide, we use a dedicated extension rather than hijacking all <code>.yaml</code> files: copy
or rename a spec entity (e.g. <code>effect_regeneration.yaml</code>) to <code>*.ugasentity</code>, or use
the <code>Assets ▸ UGAS ▸ Import Spec Pack…</code> menu which does the copy for a whole folder.</p>
<p>A file may hold several entities as <code>---</code>-separated YAML documents (as some genre
pack files do); each becomes a sub-asset of the imported file, and the first is its main object.</p>
<p>The file's entity kind (attribute set / effect / ability / tag registry / controller / input mapping / curve) is
detected from its root <code>kind</code>, else its root keys, so one importer handles every UGAS entity type. YAML parsing and
mapping live entirely in this editor assembly — the runtime never parses YAML.</p>

## Fields

### <a id="Jbltx_Ugas_Editor_UgasSpecImporter_MainIdentifier"></a> MainIdentifier

The identifier the first (main) entity is imported under.

```csharp
public const string MainIdentifier = "main"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Remarks

Unchanged from single-document imports: Unity derives local file IDs from it, so
changing it would break existing references to the asset.

## Methods

### <a id="Jbltx_Ugas_Editor_UgasSpecImporter_Build_Jbltx_Ugas_Editor_Yaml_YamlMapping_Jbltx_Ugas_Editor_InputPackContext_"></a> Build\(YamlMapping, InputPackContext\)

Builds the definition for one entity document, or null if its kind is unknown.

```csharp
public static Object Build(YamlMapping root, InputPackContext pack = null)
```

#### Parameters

`root` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

`pack` [InputPackContext](Jbltx.Ugas.Editor.InputPackContext.md)

#### Returns

 Object

### <a id="Jbltx_Ugas_Editor_UgasSpecImporter_BuildAll_System_String_System_String_System_Collections_Generic_List_System_String___Jbltx_Ugas_Editor_InputPackContext_"></a> BuildAll\(string, string, out List<string\>, InputPackContext\)

Builds one definition per entity in a spec entity file. A file may hold several entities as
<code>---</code>-separated YAML documents; they come back in file order, the first being the
imported asset's main object. Documents that are not a known entity are reported in
<code class="paramref">errors</code> and skipped.

```csharp
public static List<Object> BuildAll(string text, string fileName, out List<string> errors, InputPackContext pack = null)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

`fileName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`errors` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`pack` [InputPackContext](Jbltx.Ugas.Editor.InputPackContext.md)

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<Object\>

### <a id="Jbltx_Ugas_Editor_UgasSpecImporter_ImportIdentifiers_System_Collections_Generic_IReadOnlyList_UnityEngine_Object__"></a> ImportIdentifiers\(IReadOnlyList<Object\>\)

Stable import identifiers for <code class="paramref">entities</code>, in order. The first keeps
[MainIdentifier](Jbltx.Ugas.Editor.UgasSpecImporter.md#Jbltx_Ugas_Editor_UgasSpecImporter_MainIdentifier); the others use their name, suffixed when it repeats or
collides with the main identifier.

```csharp
public static List<string> ImportIdentifiers(IReadOnlyList<Object> entities)
```

#### Parameters

`entities` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<Object\>

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Editor_UgasSpecImporter_NeedsInputPack_System_String_"></a> NeedsInputPack\(string\)

Whether a spec entity file's <code class="paramref">text</code> holds an input mapping, the only entity that reads
its pack's neighbouring files. Unparseable text returns false.

```csharp
public static bool NeedsInputPack(string text)
```

#### Parameters

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_UgasSpecImporter_OnImportAsset_UnityEditor_AssetImporters_AssetImportContext_"></a> OnImportAsset\(AssetImportContext\)

```csharp
public override void OnImportAsset(AssetImportContext ctx)
```

#### Parameters

`ctx` AssetImportContext
