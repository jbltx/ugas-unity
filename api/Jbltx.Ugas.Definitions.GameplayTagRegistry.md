# <a id="Jbltx_Ugas_Definitions_GameplayTagRegistry"></a> Class GameplayTagRegistry

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

A declared gameplay-tag vocabulary, authored as a Unity asset (SPEC §7). Serialized to
<code>.asset</code> YAML with a free inspector; imported from a spec <code>tag_registry.yaml</code> by the
editor <code>GameplayTagRegistryImporter</code>. Call [BuildRuntime()](Jbltx.Ugas.Definitions.GameplayTagRegistry.md#Jbltx_Ugas_Definitions_GameplayTagRegistry_BuildRuntime) to intern the tags
into a [GameplayTagRegistryRuntime](Jbltx.Ugas.Tags.GameplayTagRegistryRuntime.md) for fast handle-based queries at runtime.

```csharp
[CreateAssetMenu(menuName = "UGAS/Gameplay Tag Registry", fileName = "GameplayTagRegistry")]
public sealed class GameplayTagRegistry : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[GameplayTagRegistry](Jbltx.Ugas.Definitions.GameplayTagRegistry.md)

## Properties

### <a id="Jbltx_Ugas_Definitions_GameplayTagRegistry_Tags"></a> Tags

The declared tag entries.

```csharp
public IReadOnlyList<GameplayTagRegistry.Entry> Tags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[GameplayTagRegistry](Jbltx.Ugas.Definitions.GameplayTagRegistry.md).[Entry](Jbltx.Ugas.Definitions.GameplayTagRegistry.Entry.md)\>

## Methods

### <a id="Jbltx_Ugas_Definitions_GameplayTagRegistry_BuildRuntime"></a> BuildRuntime\(\)

Interns every declared tag (and its ancestors) into a runtime registry.

```csharp
public GameplayTagRegistryRuntime BuildRuntime()
```

#### Returns

 [GameplayTagRegistryRuntime](Jbltx.Ugas.Tags.GameplayTagRegistryRuntime.md)

### <a id="Jbltx_Ugas_Definitions_GameplayTagRegistry_SetEntries_System_Collections_Generic_List_Jbltx_Ugas_Definitions_GameplayTagRegistry_Entry__"></a> SetEntries\(List<Entry\>\)

Replaces the entry list (used by the editor importer).

```csharp
public void SetEntries(List<GameplayTagRegistry.Entry> entries)
```

#### Parameters

`entries` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[GameplayTagRegistry](Jbltx.Ugas.Definitions.GameplayTagRegistry.md).[Entry](Jbltx.Ugas.Definitions.GameplayTagRegistry.Entry.md)\>
