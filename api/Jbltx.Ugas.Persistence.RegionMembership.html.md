# <a id="Jbltx_Ugas_Persistence_RegionMembership"></a> Struct RegionMembership

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

A region the controller is a member of, and the instances it applied to it (SPEC §14.2 <code>RegionMembership</code>).

```csharp
public struct RegionMembership
```


## Fields

### <a id="Jbltx_Ugas_Persistence_RegionMembership_AppliedEffects"></a> AppliedEffects

Handles of the saved instances the region applied that are still running or waiting, in the order it
applied them. The region's generated <code>GrantedTags</code> effect is not listed: it is regenerated (§14.2).

```csharp
public List<int> AppliedEffects
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="Jbltx_Ugas_Persistence_RegionMembership_Region"></a> Region

The region. This in-memory snapshot holds the live region; a document names it by <code>Name</code> (§17.4).

```csharp
public SpatialRegion Region
```

#### Field Value

 [SpatialRegion](Jbltx.Ugas.Spatial.SpatialRegion.md)
