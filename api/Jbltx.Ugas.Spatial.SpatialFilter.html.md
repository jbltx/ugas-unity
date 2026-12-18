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
[Affiliation](Jbltx.Ugas.Spatial.SpatialFilter.md#Jbltx_Ugas_Spatial_SpatialFilter_Affiliation) is resolved relative to [Querier](Jbltx.Ugas.Spatial.SpatialFilter.md#Jbltx_Ugas_Spatial_SpatialFilter_Querier) by the querier's team model
(§17.2, [TeamModel](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_TeamModel)). Without a querier there is no one to be relative to, and
every candidate passes the affiliation test.
</p>

## Fields

### <a id="Jbltx_Ugas_Spatial_SpatialFilter_Affiliation"></a> Affiliation

The candidate's affiliation relative to [Querier](Jbltx.Ugas.Spatial.SpatialFilter.md#Jbltx_Ugas_Spatial_SpatialFilter_Querier) (§17.2). Default [ExcludeSelf](Jbltx.Ugas.Spatial.Affiliation.md#Jbltx_Ugas_Spatial_Affiliation_ExcludeSelf).

```csharp
public Affiliation Affiliation
```

#### Field Value

 [Affiliation](Jbltx.Ugas.Spatial.Affiliation.md)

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

### <a id="Jbltx_Ugas_Spatial_SpatialFilter_Querier"></a> Querier

The querying controller [Affiliation](Jbltx.Ugas.Spatial.SpatialFilter.md#Jbltx_Ugas_Spatial_SpatialFilter_Affiliation) is relative to. Null: affiliation admits everyone.

```csharp
public UgasController Querier
```

#### Field Value

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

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

### <a id="Jbltx_Ugas_Spatial_SpatialFilter_Admits_Jbltx_Ugas_Runtime_UgasController_"></a> Admits\(UgasController\)

Whether <code class="paramref">candidate</code> passes the tag and affiliation tests (not the shape or distance).
Every provider calls this, so the rules are the same whatever the index.

```csharp
public bool Admits(UgasController candidate)
```

#### Parameters

`candidate` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Spatial_SpatialFilter_ParseAffiliation_System_String_Jbltx_Ugas_Spatial_Affiliation_"></a> ParseAffiliation\(string, Affiliation\)

Parses a §17.2 affiliation name; unknown or empty gives <code class="paramref">fallback</code>.

```csharp
public static Affiliation ParseAffiliation(string name, Affiliation fallback = Affiliation.ExcludeSelf)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

`fallback` [Affiliation](Jbltx.Ugas.Spatial.Affiliation.md)

#### Returns

 [Affiliation](Jbltx.Ugas.Spatial.Affiliation.md)

### <a id="Jbltx_Ugas_Spatial_SpatialFilter_Require_System_String___"></a> Require\(params string\[\]\)

```csharp
public static SpatialFilter Require(params string[] tags)
```

#### Parameters

`tags` [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

#### Returns

 [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)
