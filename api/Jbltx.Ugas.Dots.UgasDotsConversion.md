# <a id="Jbltx_Ugas_Dots_UgasDotsConversion"></a> Class UgasDotsConversion

Namespace: [Jbltx.Ugas.Dots](Jbltx.Ugas.Dots.md)  

Materializes UGAS attribute state into ECS entities for the DOTS-accelerated backend — the
"baking" seed. It converts a base value plus already-resolved [ModifierSample](Jbltx.Ugas.Kernel.ModifierSample.md)s
(the same values the managed runtime feeds the shared [AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md)) into an
[AttributeValue](Jbltx.Ugas.Dots.AttributeValue.md) component and an [AttributeModifierElement](Jbltx.Ugas.Dots.AttributeModifierElement.md) buffer, so
[AttributeAggregationSystem](Jbltx.Ugas.Dots.AttributeAggregationSystem.md) recomputes [CurrentValue](Jbltx.Ugas.Dots.AttributeValue.md#Jbltx_Ugas_Dots_AttributeValue_CurrentValue)
identically to the managed path. Compiled only when <code>com.unity.entities</code> is installed.

```csharp
public static class UgasDotsConversion
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[UgasDotsConversion](Jbltx.Ugas.Dots.UgasDotsConversion.md)

## Methods

### <a id="Jbltx_Ugas_Dots_UgasDotsConversion_CreateAttributeEntity_Unity_Entities_EntityManager_System_Int32_System_Single_System_Collections_Generic_IReadOnlyList_Jbltx_Ugas_Kernel_ModifierSample__System_Boolean_System_Single_System_Boolean_System_Single_"></a> CreateAttributeEntity\(EntityManager, int, float, IReadOnlyList<ModifierSample\>, bool, float, bool, float\)

Creates an attribute entity: an [AttributeValue](Jbltx.Ugas.Dots.AttributeValue.md) (Current seeded to Base) plus a
modifier buffer populated from <code class="paramref">modifiers</code>. This performs a structural
change, so it MUST run on the main thread (not inside a job).

```csharp
public static Entity CreateAttributeEntity(EntityManager entityManager, int attributeId, float baseValue, IReadOnlyList<ModifierSample> modifiers = null, bool hasMin = false, float min = 0, bool hasMax = false, float max = 0)
```

#### Parameters

`entityManager` EntityManager

`attributeId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`baseValue` [float](https://learn.microsoft.com/dotnet/api/system.single)

`modifiers` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[ModifierSample](Jbltx.Ugas.Kernel.ModifierSample.md)\>

`hasMin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`min` [float](https://learn.microsoft.com/dotnet/api/system.single)

`hasMax` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`max` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 Entity
