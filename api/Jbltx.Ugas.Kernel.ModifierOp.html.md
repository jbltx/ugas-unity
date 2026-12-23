# <a id="Jbltx_Ugas_Kernel_ModifierOp"></a> Enum ModifierOp

Namespace: [Jbltx.Ugas.Kernel](Jbltx.Ugas.Kernel.md)  

The arithmetic operation a modifier applies to its target attribute (SPEC §5/§9), expressed
as a plain enum so it is usable from both the managed runtime and Burst-compiled jobs.

```csharp
public enum ModifierOp : byte
```

## Fields

<a id="Jbltx_Ugas_Kernel_ModifierOp_Add"></a> `Add = 0` 

<a id="Jbltx_Ugas_Kernel_ModifierOp_AddPost"></a> `AddPost = 1` 

<a id="Jbltx_Ugas_Kernel_ModifierOp_Multiply"></a> `Multiply = 2` 

<a id="Jbltx_Ugas_Kernel_ModifierOp_Override"></a> `Override = 3` 

## Remarks

Pipeline-step ordering is fixed by [AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md):

<ul><li>[Add](Jbltx.Ugas.Kernel.ModifierOp.md#Jbltx_Ugas_Kernel_ModifierOp_Add) — pre-multiply flat additive (step 2).</li><li>[Multiply](Jbltx.Ugas.Kernel.ModifierOp.md#Jbltx_Ugas_Kernel_ModifierOp_Multiply) — a factor aggregated per channel (step 6): 1.25 = +25%, 0.75 = −25%, 1 = no change.</li><li>[AddPost](Jbltx.Ugas.Kernel.ModifierOp.md#Jbltx_Ugas_Kernel_ModifierOp_AddPost) — post-multiply flat additive (step 7; rare).</li><li>[Override](Jbltx.Ugas.Kernel.ModifierOp.md#Jbltx_Ugas_Kernel_ModifierOp_Override) — replaces the computed result (step 8).</li></ul>
