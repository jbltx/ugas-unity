# <a id="Jbltx_Ugas_Dots_AttributeModifierElement"></a> Struct AttributeModifierElement

Namespace: [Jbltx.Ugas.Dots](Jbltx.Ugas.Dots.md)  

A resolved modifier targeting an attribute, stored as a dynamic-buffer element on the
attribute entity. This is the DOTS-side mirror of [ModifierSample](Jbltx.Ugas.Kernel.ModifierSample.md) — the Burst job
repacks these into a span and calls the shared kernel, so the math is identical to the managed
path.

```csharp
[InternalBufferCapacity(8)]
public struct AttributeModifierElement : IBufferElementData
```

#### Implements

`IBufferElementData`

## Fields

### <a id="Jbltx_Ugas_Dots_AttributeModifierElement_Sample"></a> Sample

```csharp
public ModifierSample Sample
```

#### Field Value

 [ModifierSample](Jbltx.Ugas.Kernel.ModifierSample.md)
