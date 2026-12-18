# <a id="Jbltx_Ugas_Spatial_SpatialFilter"></a> Struct SpatialFilter

Namespace: [Jbltx.Ugas.Spatial](Jbltx.Ugas.Spatial.md)  

Restricts a spatial query's candidate set before distance tests are applied (SPEC §17.2). Tag
tests use the hierarchical semantics of §7 via [GameplayTagContainer](Jbltx.Ugas.Tags.GameplayTagContainer.md).

```csharp
public struct SpatialFilter
```


## Remarks

Tags are matched by <b>name</b>, not by interned handle, and are resolved against each
<i>candidate's own</i> registry at match time. This is deliberate: a <code>GameplayTag</code> handle is a
per-registry index (id N means the Nth tag interned into <i>that</i> registry), so a handle minted
in the querier's registry is meaningless against a candidate that owns a different registry — the
bug the shooter eval surfaced. Matching by name is sound across registries with no shared-registry
requirement.

<p>
Affiliation (Allied/Hostile/…) from §17.2 is deferred: it depends on a title's team model, which
this reference implementation does not prescribe. Express team membership as tags for now
(e.g. <code>Faction.Enemy</code> in [RequireTags](Jbltx.Ugas.Spatial.SpatialFilter.md#Jbltx_Ugas_Spatial_SpatialFilter_RequireTags)).
</p>

## Fields

### <a id="Jbltx_Ugas_Spatial_SpatialFilter_ExcludeTags"></a> ExcludeTags

Candidate must own NONE of these tags, by name.

```csharp
public IReadOnlyList<string> ExcludeTags
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Spatial_SpatialFilter_MaxResults"></a> MaxResults

Hard cap on results (0 = unbounded), applied after nearest-first ordering.

```csharp
public int MaxResults
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Spatial_SpatialFilter_RequireTags"></a> RequireTags

Candidate must own ALL of these tags, by name (§7, hierarchical). Null/empty = no requirement.

```csharp
public IReadOnlyList<string> RequireTags
```

#### Field Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Properties

### <a id="Jbltx_Ugas_Spatial_SpatialFilter_None"></a> None

An empty filter that matches every spatial candidate.

```csharp
public static SpatialFilter None { get; }
```

#### Property Value

 [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)

## Methods

### <a id="Jbltx_Ugas_Spatial_SpatialFilter_Require_System_String___"></a> Require\(params string\[\]\)

```csharp
public static SpatialFilter Require(params string[] tags)
```

#### Parameters

`tags` [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

#### Returns

 [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)
