# <a id="Jbltx_Ugas_Spatial_Affiliation"></a> Enum Affiliation

Namespace: [Jbltx.Ugas.Spatial](Jbltx.Ugas.Spatial.md)  

The affiliation a [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md) asks for, relative to the querying controller (SPEC §17.2).

```csharp
public enum Affiliation
```

## Fields

<a id="Jbltx_Ugas_Spatial_Affiliation_ExcludeSelf"></a> `ExcludeSelf = 0` 

Every GC except the querier, whatever its team (§17.2 Self handling).

<a id="Jbltx_Ugas_Spatial_Affiliation_Any"></a> `Any = 1` 

Every GC, the querier included.

<a id="Jbltx_Ugas_Spatial_Affiliation_Allied"></a> `Allied = 2` 

GCs the team model calls Allied, and the querier (a GC is allied with itself).

<a id="Jbltx_Ugas_Spatial_Affiliation_Hostile"></a> `Hostile = 3` 

GCs the team model calls Hostile. Never the querier.

<a id="Jbltx_Ugas_Spatial_Affiliation_Neutral"></a> `Neutral = 4` 

GCs the team model calls Neutral. Never the querier.

<a id="Jbltx_Ugas_Spatial_Affiliation_SelfOnly"></a> `SelfOnly = 5` 

The querier only.

## Remarks

[ExcludeSelf](Jbltx.Ugas.Spatial.Affiliation.md#Jbltx_Ugas_Spatial_Affiliation_ExcludeSelf) is the zero value: it is the §10.8 and §17.3 default, and a filter with no
[Querier](Jbltx.Ugas.Spatial.SpatialFilter.md#Jbltx_Ugas_Spatial_SpatialFilter_Querier) admits every candidate, so a default filter behaves as before.
