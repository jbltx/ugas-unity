# <a id="Jbltx_Ugas_Editor_SpecPackImportMenu"></a> Class SpecPackImportMenu

Namespace: [Jbltx.Ugas.Editor](Jbltx.Ugas.Editor.md)  

Editor menu helpers for bringing UGAS spec packs into a project. A spec pack ships its
entities as plain <code>.yaml</code>; since the [UgasSpecImporter](Jbltx.Ugas.Editor.UgasSpecImporter.md) binds the dedicated
<code>.ugasentity</code> extension (to avoid hijacking all YAML), this command copies a chosen
folder's entity files into the project under that extension, where they import into SO assets.

```csharp
public static class SpecPackImportMenu
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpecPackImportMenu](Jbltx.Ugas.Editor.SpecPackImportMenu.md)

## Methods

### <a id="Jbltx_Ugas_Editor_SpecPackImportMenu_ImportSpecPack"></a> ImportSpecPack\(\)

```csharp
[MenuItem("Assets/UGAS/Import Spec Pack…", false, 2000)]
public static void ImportSpecPack()
```

### <a id="Jbltx_Ugas_Editor_SpecPackImportMenu_IsInputPackContext_System_String_System_String_"></a> IsInputPackContext\(string, string\)

Whether an input-layer file the menu does not import holds Input Modifiers (§11.6) or Input Actions
(§11.2): an input mapping in the same folder resolves its modifier names and its actions' value types
from such files, so the menu copies them as plain <code>.yaml</code>.

```csharp
public static bool IsInputPackContext(string fileName, string text)
```

#### Parameters

`fileName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_SpecPackImportMenu_PlanCopy_System_String_System_String_System_String_"></a> PlanCopy\(string, string, string\)

Destination path for copying <code class="paramref">sourcePath</code> into <code class="paramref">destDir</code> with
<code class="paramref">extension</code>, or <code>null</code> when the destination is the source file itself
(paths compared after normalization, case-insensitively on Windows and macOS).

```csharp
public static string PlanCopy(string sourcePath, string destDir, string extension)
```

#### Parameters

`sourcePath` [string](https://learn.microsoft.com/dotnet/api/system.string)

`destDir` [string](https://learn.microsoft.com/dotnet/api/system.string)

`extension` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Editor_SpecPackImportMenu_ShouldImport_System_String_System_String_"></a> ShouldImport\(string, string\)

Whether a spec pack entity file is copied in. Input-layer files (<code>input_*</code>) are admitted
only when they hold an input mapping, detected by content; action sets, actions and modifiers
have no importer yet and are skipped. Other files are always admitted.

```csharp
public static bool ShouldImport(string fileName, string text)
```

#### Parameters

`fileName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`text` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
