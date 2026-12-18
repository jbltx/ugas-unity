# <a id="Jbltx_Ugas_Tags_GameplayTagRegistryRuntime"></a> Class GameplayTagRegistryRuntime

Namespace: [Jbltx.Ugas.Tags](Jbltx.Ugas.Tags.md)  

The runtime tag table that interns dot-notation tag strings to [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)
handles and precomputes each tag's ancestor chain (SPEC §7). Built once from a
[GameplayTagRegistry](Jbltx.Ugas.Definitions.GameplayTagRegistry.md) asset; thereafter all hierarchy
queries are integer operations.

```csharp
public sealed class GameplayTagRegistryRuntime
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GameplayTagRegistryRuntime](Jbltx.Ugas.Tags.GameplayTagRegistryRuntime.md)

## Remarks

Interning means <code>State.Debuff.Stunned</code> resolves to a stable int id, and the registry
records that its ancestors are <code>State.Debuff</code> and <code>State</code> (also interned). Ancestors
are registered transitively even if a parent was not explicitly declared, so hierarchy queries
are always well-formed.

## Properties

### <a id="Jbltx_Ugas_Tags_GameplayTagRegistryRuntime_Count"></a> Count

Number of interned tags.

```csharp
public int Count { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="Jbltx_Ugas_Tags_GameplayTagRegistryRuntime_Find_System_String_"></a> Find\(string\)

Resolves a name to a handle without interning; returns None if unknown.

```csharp
public GameplayTag Find(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

### <a id="Jbltx_Ugas_Tags_GameplayTagRegistryRuntime_GetAncestors_Jbltx_Ugas_Tags_GameplayTag_"></a> GetAncestors\(GameplayTag\)

The interned ancestor ids of a tag (parent → root), excluding the tag itself.

```csharp
public int[] GetAncestors(GameplayTag tag)
```

#### Parameters

`tag` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)\[\]

### <a id="Jbltx_Ugas_Tags_GameplayTagRegistryRuntime_GetName_Jbltx_Ugas_Tags_GameplayTag_"></a> GetName\(GameplayTag\)

The dot-notation name for a handle, or null for None/unknown.

```csharp
public string GetName(GameplayTag tag)
```

#### Parameters

`tag` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Tags_GameplayTagRegistryRuntime_Resolve_System_String_"></a> Resolve\(string\)

Resolves a tag name to a handle, interning it (and its ancestors) if new.

```csharp
public GameplayTag Resolve(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)
