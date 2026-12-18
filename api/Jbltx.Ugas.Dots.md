# <a id="Jbltx_Ugas_Dots"></a> Namespace Jbltx.Ugas.Dots

### Classes

 [DotsSpatialProvider](Jbltx.Ugas.Dots.DotsSpatialProvider.md)

A Burst-accelerated [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md) (SPEC §17.6): anchor positions are packed
into a native array at [Rebuild()](Jbltx.Ugas.Dots.DotsSpatialProvider.md#Jbltx_Ugas_Dots_DotsSpatialProvider_Rebuild), and each overlap query runs a <code>[BurstCompile]</code>
job that culls them geometrically in tight, GC-free, vectorised code. A managed post-step then
applies the §7 tag filter and orders results — nearest-first with the same registration-order
tie-break as [SimpleSpatialProvider](Jbltx.Ugas.Spatial.SimpleSpatialProvider.md), so the two are interchangeable and parity-tested.

 [UgasDotsConversion](Jbltx.Ugas.Dots.UgasDotsConversion.md)

Materializes UGAS attribute state into ECS entities for the DOTS-accelerated backend — the
"baking" seed. It converts a base value plus already-resolved [ModifierSample](Jbltx.Ugas.Kernel.ModifierSample.md)s
(the same values the managed runtime feeds the shared [AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md)) into an
[AttributeValue](Jbltx.Ugas.Dots.AttributeValue.md) component and an [AttributeModifierElement](Jbltx.Ugas.Dots.AttributeModifierElement.md) buffer, so
[AttributeAggregationSystem](Jbltx.Ugas.Dots.AttributeAggregationSystem.md) recomputes [CurrentValue](Jbltx.Ugas.Dots.AttributeValue.md#Jbltx_Ugas_Dots_AttributeValue_CurrentValue)
identically to the managed path. Compiled only when <code>com.unity.entities</code> is installed.

### Structs

 [AttributeAggregationSystem.AggregateJob](Jbltx.Ugas.Dots.AttributeAggregationSystem.AggregateJob.md)

 [AttributeAggregationSystem](Jbltx.Ugas.Dots.AttributeAggregationSystem.md)

DOTS-accelerated, Burst-compiled batched evaluation of the SPEC §5 aggregation pipeline. For
every attribute entity it repacks its modifier buffer and calls the <i>same</i>
[AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md) the managed <code>UgasController</code> uses, so results are identical
— this path is just faster for large numbers of attributes/effects.

 [AttributeModifierElement](Jbltx.Ugas.Dots.AttributeModifierElement.md)

A resolved modifier targeting an attribute, stored as a dynamic-buffer element on the
attribute entity. This is the DOTS-side mirror of [ModifierSample](Jbltx.Ugas.Kernel.ModifierSample.md) — the Burst job
repacks these into a span and calls the shared kernel, so the math is identical to the managed
path.

 [AttributeValue](Jbltx.Ugas.Dots.AttributeValue.md)

ECS component holding one attribute's dual values (SPEC §5). Lives on an attribute entity in
the DOTS-accelerated backend. [BaseValue](Jbltx.Ugas.Dots.AttributeValue.md#Jbltx_Ugas_Dots_AttributeValue_BaseValue) is authoritative; [CurrentValue](Jbltx.Ugas.Dots.AttributeValue.md#Jbltx_Ugas_Dots_AttributeValue_CurrentValue)
is recomputed each evaluation by [AttributeAggregationSystem](Jbltx.Ugas.Dots.AttributeAggregationSystem.md) via the shared
[AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md).
