# <a id="Jbltx_Ugas_Spatial"></a> Namespace Jbltx.Ugas.Spatial

### Classes

 [DefaultTeamModel](Jbltx.Ugas.Spatial.DefaultTeamModel.md)

The default team model every runtime provides (SPEC §17.2): two controllers are Allied when both have a
[Team](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_Team) and the two are equal (compared exactly), Hostile when both have one and
they differ, and Neutral when at least one has none.

 [GridSpatialProvider](Jbltx.Ugas.Spatial.GridSpatialProvider.md)

A uniform-grid [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md) (SPEC §17.6): anchors are bucketed by
<code>floor(position / cellSize)</code> at [Rebuild()](Jbltx.Ugas.Spatial.GridSpatialProvider.md#Jbltx_Ugas_Spatial_GridSpatialProvider_Rebuild) time, so radius queries scan only the
cells overlapping the query bounds rather than every anchor — the sub-linear acceleration §17.6
recommends, behind the same §17.2 interface as [SimpleSpatialProvider](Jbltx.Ugas.Spatial.SimpleSpatialProvider.md).

 [Perception](Jbltx.Ugas.Spatial.Perception.md)

An observer's perception (SPEC §17.5): composes a §17.2 range query (narrowed to a cone when a
field-of-view is set) with an optional line-of-sight test to decide which GCs the observer
senses. Awareness is expressed as tags on the observer — the definition's <code>PerceivingTags</code>
are granted while it perceives at least one target and removed when it perceives none — never as
hidden state (§17.5). Perception is per-observer: A perceiving B does not imply B perceives A.

 [SimpleSpatialProvider](Jbltx.Ugas.Spatial.SimpleSpatialProvider.md)

The baseline [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md) (SPEC §17.2): a correct O(n) linear scan over
registered controllers. Positions are read live from each controller's transform at query time,
so it never holds stale coordinates. Results are ordered nearest-first with a deterministic
tie-break by controller creation order ([CreationOrder](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_CreationOrder)) — reproducible across runs, satisfying §17.7's stability
requirement for predicted target selection.

 [SpatialRegion](Jbltx.Ugas.Spatial.SpatialRegion.md)

A placed region (SPEC §17.4): binds a [RegionDefinition](Jbltx.Ugas.Definitions.RegionDefinition.md) to a world origin and
tracks occupancy. Occupancy is a standing §17.2 query: the anchors inside the shape (surface
included) that match the region's <code>RequireTags</code>/<code>ExcludeTags</code> filter. A GC that entered
gets each of the region's <code>AppliedEffects</code>, in listed order, then the region's own generated
Infinite effect for <code>GrantedTags</code> (§9.7). A GC that left loses exactly the instances this
region applied to it, not other instances of the same effects. Tags follow the §7.2
reference-counted container, so a GC inside two overlapping regions granting the same tag holds
it once per region and keeps it until it leaves both.

 [UgasSpatialWorld](Jbltx.Ugas.Spatial.UgasSpatialWorld.md)

The engine binding for the World &amp; Spatial pillar (SPEC §17): a single turnkey object that
owns a query provider, tracks the spatially-present controllers, and drives the standing spatial
systems (zones §17.4 and perception §17.5). Register controllers as they spawn, add regions and
observers as authored, then call [Tick()](Jbltx.Ugas.Spatial.UgasSpatialWorld.md#Jbltx_Ugas_Spatial_UgasSpatialWorld_Tick) on the ambient §10.6 cadence to reconcile
occupancy and awareness; query the [Provider](Jbltx.Ugas.Spatial.UgasSpatialWorld.md#Jbltx_Ugas_Spatial_UgasSpatialWorld_Provider) (or the AoE helper) for point-in-time
spatial gameplay (§17.2/§17.3).

### Structs

 [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md)

Restricts a spatial query's candidate set before distance tests are applied (SPEC §17.2). Tag
tests use the hierarchical semantics of §7 via [GameplayTagContainer](Jbltx.Ugas.Tags.GameplayTagContainer.md).

### Interfaces

 [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

The spatial query contract (SPEC §17.2): the engine seam that answers distance / overlap /
nearest queries over the spatially-present controllers registered with it. UGAS defines this
contract; the implementation supplies the index. This package ships a baseline
[SimpleSpatialProvider](Jbltx.Ugas.Spatial.SimpleSpatialProvider.md); a uniform-grid / DOTS-accelerated provider is the optional
follow-up (§17.6), swappable behind this interface.

 [ITeamModel](Jbltx.Ugas.Spatial.ITeamModel.md)

The team model that answers <code>Allied</code>, <code>Hostile</code> and <code>Neutral</code> (SPEC §17.2). This is the §15.5
"Spatial queries and affiliation" seam: a title whose relations are not a partition into teams installs its
own through [TeamModel](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_TeamModel). It is only asked about two <i>different</i> controllers;
self handling stays with the filter and is not the model's to change.

### Enums

 [Affiliation](Jbltx.Ugas.Spatial.Affiliation.md)

The affiliation a [SpatialFilter](Jbltx.Ugas.Spatial.SpatialFilter.md) asks for, relative to the querying controller (SPEC §17.2).

 [TeamRelation](Jbltx.Ugas.Spatial.TeamRelation.md)

How two different controllers relate (SPEC §17.2 Relation).
