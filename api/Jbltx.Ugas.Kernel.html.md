# <a id="Jbltx_Ugas_Kernel"></a> Namespace Jbltx.Ugas.Kernel

### Classes

 [AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md)

The shared, hot-path aggregation kernel implementing the SPEC §5 modifier pipeline. These are
pure, allocation-free, UnityEngine-free static methods over blittable
[ModifierSample](Jbltx.Ugas.Kernel.ModifierSample.md) values, so the <i>same</i> code is called by both the managed
MonoBehaviour runtime and the Burst-compiled DOTS jobs. This is a shared kernel, not a
portability layer.

### Structs

 [ModifierSample](Jbltx.Ugas.Kernel.ModifierSample.md)

A fully-resolved modifier ready for the aggregation kernel: an already-evaluated numeric
magnitude plus the metadata the §5 pipeline needs. This is a blittable value type containing
no managed references, so it can be stored in a <code>NativeArray</code> and read inside a
Burst-compiled job.

### Enums

 [ModifierOp](Jbltx.Ugas.Kernel.ModifierOp.md)

The arithmetic operation a modifier applies to its target attribute (SPEC §5/§9), expressed
as a plain enum so it is usable from both the managed runtime and Burst-compiled jobs.
