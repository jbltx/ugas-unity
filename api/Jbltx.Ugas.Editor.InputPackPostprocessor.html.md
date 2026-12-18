# <a id="Jbltx_Ugas_Editor_InputPackPostprocessor"></a> Class InputPackPostprocessor

Namespace: [Jbltx.Ugas.Editor](Jbltx.Ugas.Editor.md)  

Reimports the input mappings of a folder when one of its other pack files is added, deleted or moved.

```csharp
public sealed class InputPackPostprocessor : AssetPostprocessor
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AssetPostprocessor](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityeditor/assetpostprocessor) ← 
[InputPackPostprocessor](Jbltx.Ugas.Editor.InputPackPostprocessor.md)

## Remarks

<p>[UgasSpecImporter](Jbltx.Ugas.Editor.UgasSpecImporter.md) registers every existing candidate file of the folder as a source
dependency, which covers edits. A file that did not exist at import time cannot be a dependency, so
additions (and removals, moves) are caught here instead and the mappings reimported explicitly.</p>
<p>Only changes to files that are not themselves input mappings trigger a reimport, so the
reimported mappings do not trigger each other again.</p>

## Methods

### <a id="Jbltx_Ugas_Editor_InputPackPostprocessor_IsInputMappingFile_System_String_"></a> IsInputMappingFile\(string\)

Whether the file at <code class="paramref">path</code> holds an input mapping entity.

```csharp
public static bool IsInputMappingFile(string path)
```

#### Parameters

`path` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_InputPackPostprocessor_MappingsToReimport_System_Collections_Generic_IEnumerable_System_String__System_Collections_Generic_IEnumerable_System_String__System_Collections_Generic_IEnumerable_System_String__System_Collections_Generic_IEnumerable_System_String__System_Func_System_String_System_Collections_Generic_IEnumerable_System_String___System_Func_System_String_System_Boolean__"></a> MappingsToReimport\(IEnumerable<string\>, IEnumerable<string\>, IEnumerable<string\>, IEnumerable<string\>, Func<string, IEnumerable<string\>\>, Func<string, bool\>\)

The input mapping files (<code>*.ugasentity</code>) to reimport after an asset change. A changed pack file
(<code>*.yaml</code>/<code>*.ugasentity</code>) that is not an input mapping marks its folder; for moves both the old
and new folders. Mappings imported in the same batch are left out: they already saw the new state.

```csharp
public static List<string> MappingsToReimport(IEnumerable<string> imported, IEnumerable<string> deleted, IEnumerable<string> moved, IEnumerable<string> movedFrom, Func<string, IEnumerable<string>> listFolder, Func<string, bool> isInputMapping)
```

#### Parameters

`imported` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`deleted` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`moved` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`movedFrom` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`listFolder` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>\>

`isInputMapping` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>
