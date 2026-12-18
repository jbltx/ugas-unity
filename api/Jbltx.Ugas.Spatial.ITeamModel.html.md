# <a id="Jbltx_Ugas_Spatial_ITeamModel"></a> Interface ITeamModel

Namespace: [Jbltx.Ugas.Spatial](Jbltx.Ugas.Spatial.md)  

The team model that answers <code>Allied</code>, <code>Hostile</code> and <code>Neutral</code> (SPEC §17.2). This is the §15.5
"Spatial queries and affiliation" seam: a title whose relations are not a partition into teams installs its
own through [TeamModel](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_TeamModel). It is only asked about two <i>different</i> controllers;
self handling stays with the filter and is not the model's to change.

```csharp
public interface ITeamModel
```

## Methods

### <a id="Jbltx_Ugas_Spatial_ITeamModel_Relation_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Runtime_UgasController_"></a> Relation\(UgasController, UgasController\)

How <code class="paramref">other</code> relates to <code class="paramref">self</code>. Never called with the same controller twice.

```csharp
TeamRelation Relation(UgasController self, UgasController other)
```

#### Parameters

`self` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`other` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

#### Returns

 [TeamRelation](Jbltx.Ugas.Spatial.TeamRelation.md)
