# <a id="Jbltx_Ugas_Abilities_TargetSelection"></a> Class TargetSelection

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Anchor and range tests shared by §8.3 check 8 and §10.8 target selection.

```csharp
public static class TargetSelection
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[TargetSelection](Jbltx.Ugas.Abilities.TargetSelection.md)

## Methods

### <a id="Jbltx_Ugas_Abilities_TargetSelection_WithinRange_Jbltx_Ugas_Spatial_ISpatialQueryProvider_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Runtime_UgasController_System_Single_"></a> WithinRange\(ISpatialQueryProvider, UgasController, UgasController, float\)

Whether <code class="paramref">target</code>'s anchor is within <code class="paramref">range</code> of <code class="paramref">owner</code>'s
(§17.3, measured by the provider's §17.2 query, a distance equal to the range included). The owner's anchor
is its Avatar's world position (§17.1), here its transform, so an owner that queries through a provider
need not be registered with it; the target must be an anchor the provider returns.

```csharp
public static bool WithinRange(ISpatialQueryProvider provider, UgasController owner, UgasController target, float range)
```

#### Parameters

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)

`owner` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`target` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`range` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
