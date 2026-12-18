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
