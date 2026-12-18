# <a id="Jbltx_Ugas_Tags_GameplayTagContainer"></a> Class GameplayTagContainer

Namespace: [Jbltx.Ugas.Tags](Jbltx.Ugas.Tags.md)  

A reference-counted hierarchical tag container over interned [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)
handles (SPEC §7). Re-homes the validated spec query semantics onto integer handles for fast,
allocation-light queries.

```csharp
public sealed class GameplayTagContainer
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GameplayTagContainer](Jbltx.Ugas.Tags.GameplayTagContainer.md)

## Remarks

Two count maps are maintained (both keyed by interned id):

<ul><li><code>explicit</code> — grant counts for tags added directly;</li><li><code>all</code> — cumulative counts for each explicit tag <i>and</i> its registry-declared
ancestors, so [HasTag(GameplayTag)](Jbltx.Ugas.Tags.GameplayTagContainer.md#Jbltx_Ugas_Tags_GameplayTagContainer_HasTag_Jbltx_Ugas_Tags_GameplayTag_) is O(1).</li></ul>
[OnTagChanged](Jbltx.Ugas.Tags.GameplayTagContainer.md#Jbltx_Ugas_Tags_GameplayTagContainer_OnTagChanged) fires only on 0→1 and 1→0 transitions of an explicit tag.

## Constructors

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer__ctor_Jbltx_Ugas_Tags_GameplayTagRegistryRuntime_"></a> GameplayTagContainer\(GameplayTagRegistryRuntime\)

```csharp
public GameplayTagContainer(GameplayTagRegistryRuntime registry)
```

#### Parameters

`registry` [GameplayTagRegistryRuntime](Jbltx.Ugas.Tags.GameplayTagRegistryRuntime.md)

## Properties

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_Count"></a> Count

Number of distinct explicit tags currently present.

```csharp
public int Count { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_ExplicitTags"></a> ExplicitTags

All explicit tags currently present.

```csharp
public IEnumerable<GameplayTag> ExplicitTags { get; }
```

#### Property Value

 [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)\>

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_IsEmpty"></a> IsEmpty

True when no explicit tags are present.

```csharp
public bool IsEmpty { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_Registry"></a> Registry

The registry whose handles this container uses.

```csharp
public GameplayTagRegistryRuntime Registry { get; }
```

#### Property Value

 [GameplayTagRegistryRuntime](Jbltx.Ugas.Tags.GameplayTagRegistryRuntime.md)

## Methods

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_AddTag_Jbltx_Ugas_Tags_GameplayTag_"></a> AddTag\(GameplayTag\)

Adds one grant of <code class="paramref">tag</code>; increments self + ancestor "all" counts.

```csharp
public void AddTag(GameplayTag tag)
```

#### Parameters

`tag` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_AddTag_System_String_"></a> AddTag\(string\)

Convenience: resolve <code class="paramref">name</code> against the registry and add it.

```csharp
public void AddTag(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_Clear"></a> Clear\(\)

Resets all counts. Teardown only.

```csharp
public void Clear()
```

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_GetAllTagCount_Jbltx_Ugas_Tags_GameplayTag_"></a> GetAllTagCount\(GameplayTag\)

Hierarchical count for <code class="paramref">tag</code>: its own grants plus every descendant's (§7.2
AllTagCounts). 0 if absent.

```csharp
public int GetAllTagCount(GameplayTag tag)
```

#### Parameters

`tag` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_GetAllTagCount_System_String_"></a> GetAllTagCount\(string\)

Hierarchical count by name (0 if absent or unknown).

```csharp
public int GetAllTagCount(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_GetTagCount_Jbltx_Ugas_Tags_GameplayTag_"></a> GetTagCount\(GameplayTag\)

Explicit grant count for <code class="paramref">tag</code> (0 if absent).

```csharp
public int GetTagCount(GameplayTag tag)
```

#### Parameters

`tag` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_GetTagCount_System_String_"></a> GetTagCount\(string\)

Explicit grant count by name (0 if absent or unknown).

```csharp
public int GetTagCount(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_HasAll_System_Collections_Generic_IReadOnlyList_Jbltx_Ugas_Tags_GameplayTag__"></a> HasAll\(IReadOnlyList<GameplayTag\>\)

True if <i>every</i> tag is present (hierarchical).

```csharp
public bool HasAll(IReadOnlyList<GameplayTag> tags)
```

#### Parameters

`tags` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_HasAllNamed_System_Collections_Generic_IReadOnlyList_System_String__"></a> HasAllNamed\(IReadOnlyList<string\>\)

True if <i>every</i> named tag is present (hierarchical), resolved against this container's registry.

```csharp
public bool HasAllNamed(IReadOnlyList<string> names)
```

#### Parameters

`names` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_HasAny_System_Collections_Generic_IReadOnlyList_Jbltx_Ugas_Tags_GameplayTag__"></a> HasAny\(IReadOnlyList<GameplayTag\>\)

True if <i>any</i> tag is present (hierarchical).

```csharp
public bool HasAny(IReadOnlyList<GameplayTag> tags)
```

#### Parameters

`tags` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_HasAnyNamed_System_Collections_Generic_IReadOnlyList_System_String__"></a> HasAnyNamed\(IReadOnlyList<string\>\)

True if <i>any</i> of the named tags is present (hierarchical). Each name is resolved against
THIS container's own registry, so the check is sound regardless of which registry produced the
list — unlike the handle overloads, whose ids are only meaningful within a single registry.

```csharp
public bool HasAnyNamed(IReadOnlyList<string> names)
```

#### Parameters

`names` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_HasNone_System_Collections_Generic_IReadOnlyList_Jbltx_Ugas_Tags_GameplayTag__"></a> HasNone\(IReadOnlyList<GameplayTag\>\)

True if <i>no</i> tag is present (hierarchical).

```csharp
public bool HasNone(IReadOnlyList<GameplayTag> tags)
```

#### Parameters

`tags` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)\>

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_HasTag_Jbltx_Ugas_Tags_GameplayTag_"></a> HasTag\(GameplayTag\)

Hierarchical match: true if <code class="paramref">tag</code> or any descendant is present.

```csharp
public bool HasTag(GameplayTag tag)
```

#### Parameters

`tag` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_HasTag_System_String_"></a> HasTag\(string\)

Hierarchical match by name.

```csharp
public bool HasTag(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_HasTagExact_Jbltx_Ugas_Tags_GameplayTag_"></a> HasTagExact\(GameplayTag\)

Exact match: true only if the exact <code class="paramref">tag</code> is explicitly present.

```csharp
public bool HasTagExact(GameplayTag tag)
```

#### Parameters

`tag` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_HasTagExact_System_String_"></a> HasTagExact\(string\)

Exact match by name.

```csharp
public bool HasTagExact(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_RemoveTag_Jbltx_Ugas_Tags_GameplayTag_"></a> RemoveTag\(GameplayTag\)

Removes one grant of <code class="paramref">tag</code>; counts never go below zero.

```csharp
public void RemoveTag(GameplayTag tag)
```

#### Parameters

`tag` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_RemoveTag_System_String_"></a> RemoveTag\(string\)

Convenience: resolve <code class="paramref">name</code> against the registry and remove it.

```csharp
public void RemoveTag(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Tags_GameplayTagContainer_OnTagChanged"></a> OnTagChanged

Raised when an explicit tag transitions present↔absent. (tag, isPresent).

```csharp
public event Action<GameplayTag, bool> OnTagChanged
```

#### Event Type

 [Action](https://learn.microsoft.com/dotnet/api/system.action-2)<[GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md), [bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>
