# <a id="Jbltx_Ugas_Dots_AttributeAggregationSystem"></a> Struct AttributeAggregationSystem

Namespace: [Jbltx.Ugas.Dots](Jbltx.Ugas.Dots.md)  

DOTS-accelerated, Burst-compiled batched evaluation of the SPEC §5 aggregation pipeline. For
every attribute entity it repacks its modifier buffer and calls the <i>same</i>
[AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md) the managed <code>UgasController</code> uses, so results are identical
— this path is just faster for large numbers of attributes/effects.

```csharp
[BurstCompile]
public struct AttributeAggregationSystem : ISystem
```

#### Implements

`ISystem`

## Remarks

This whole assembly is compiled only when <code>com.unity.entities</code> is installed (the asmdef
has <code>defineConstraints: ["UGAS_DOTS"]</code>, satisfied by its own versionDefine). When
Entities is absent the package falls back to the managed path with no compile errors.

## Methods

### <a id="Jbltx_Ugas_Dots_AttributeAggregationSystem_OnCreate_Unity_Entities_SystemState__"></a> OnCreate\(ref SystemState\)

```csharp
[BurstCompile]
public void OnCreate(ref SystemState state)
```

#### Parameters

`state` SystemState

### <a id="Jbltx_Ugas_Dots_AttributeAggregationSystem_OnUpdate_Unity_Entities_SystemState__"></a> OnUpdate\(ref SystemState\)

```csharp
[BurstCompile]
public void OnUpdate(ref SystemState state)
```

#### Parameters

`state` SystemState
