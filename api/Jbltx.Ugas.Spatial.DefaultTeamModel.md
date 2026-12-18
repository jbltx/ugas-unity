# <a id="Jbltx_Ugas_Spatial_DefaultTeamModel"></a> Class DefaultTeamModel

Namespace: [Jbltx.Ugas.Spatial](Jbltx.Ugas.Spatial.md)  

The default team model every runtime provides (SPEC §17.2): two controllers are Allied when both have a
[Team](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_Team) and the two are equal (compared exactly), Hostile when both have one and
they differ, and Neutral when at least one has none.

```csharp
public sealed class DefaultTeamModel : ITeamModel
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[DefaultTeamModel](Jbltx.Ugas.Spatial.DefaultTeamModel.md)

#### Implements

[ITeamModel](Jbltx.Ugas.Spatial.ITeamModel.md)

## Fields

### <a id="Jbltx_Ugas_Spatial_DefaultTeamModel_Instance"></a> Instance

```csharp
public static readonly DefaultTeamModel Instance
```

#### Field Value

 [DefaultTeamModel](Jbltx.Ugas.Spatial.DefaultTeamModel.md)

## Methods

### <a id="Jbltx_Ugas_Spatial_DefaultTeamModel_Relation_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Runtime_UgasController_"></a> Relation\(UgasController, UgasController\)

How <code class="paramref">other</code> relates to <code class="paramref">self</code>. Never called with the same controller twice.

```csharp
public TeamRelation Relation(UgasController self, UgasController other)
```

#### Parameters

`self` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`other` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

#### Returns

 [TeamRelation](Jbltx.Ugas.Spatial.TeamRelation.md)
