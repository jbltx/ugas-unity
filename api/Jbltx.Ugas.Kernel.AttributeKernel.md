# <a id="Jbltx_Ugas_Kernel_AttributeKernel"></a> Class AttributeKernel

Namespace: [Jbltx.Ugas.Kernel](Jbltx.Ugas.Kernel.md)  

The shared, hot-path aggregation kernel implementing the SPEC §5 modifier pipeline. These are
pure, allocation-free, UnityEngine-free static methods over blittable
[ModifierSample](Jbltx.Ugas.Kernel.ModifierSample.md) values, so the <i>same</i> code is called by both the managed
MonoBehaviour runtime and the Burst-compiled DOTS jobs. This is a shared kernel, not a
portability layer.

```csharp
public static class AttributeKernel
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md)

## Remarks

Pipeline (identical to the value that yields the spec's worked example WeaponDamage = 18.0):

<pre><code class="lang-csharp">V = clamp( ( base + Σ Add ) × Π_channels( 1 + Σ (f − 1) ) + Σ AddPost , min, max )</code></pre>

Each <code>Multiply</code> magnitude f is a factor (1.25 = +25%, 1 = no change, 0 = zero); a channel of one
modifier, and a modifier with no channel, contributes f.

<pre><code class="lang-csharp"></code></pre>

with an Override (highest Priority, then highest Sequence) replacing the result before
clamping. The method is Burst-compatible: it takes `ReadOnlySpan`1` inputs and a
caller-provided `Span`1` scratch buffer for per-channel sums, so it never
allocates.

## Methods

### <a id="Jbltx_Ugas_Kernel_AttributeKernel_Aggregate_System_Single_System_ReadOnlySpan_Jbltx_Ugas_Kernel_ModifierSample__System_Span_System_Single__System_Boolean_System_Single_System_Boolean_System_Single_"></a> Aggregate\(float, ReadOnlySpan<ModifierSample\>, Span<float\>, bool, float, bool, float\)

Aggregates <code class="paramref">modifiers</code> over <code class="paramref">baseValue</code>.

```csharp
public static float Aggregate(float baseValue, ReadOnlySpan<ModifierSample> modifiers, Span<float> channelScratch, bool hasMin = false, float min = 0, bool hasMax = false, float max = 0)
```

#### Parameters

`baseValue` [float](https://learn.microsoft.com/dotnet/api/system.single)

The attribute's permanent base value.

`modifiers` [ReadOnlySpan](https://learn.microsoft.com/dotnet/api/system.readonlyspan-1)<[ModifierSample](Jbltx.Ugas.Kernel.ModifierSample.md)\>

Resolved modifiers targeting this attribute (already filtered).

`channelScratch` [Span](https://learn.microsoft.com/dotnet/api/system.span-1)<[float](https://learn.microsoft.com/dotnet/api/system.single)\>

Scratch buffer for per-channel multiply factors. Its length defines how many distinct named
channels are addressable; a modifier's [ChannelId](Jbltx.Ugas.Kernel.ModifierSample.md#Jbltx_Ugas_Kernel_ModifierSample_ChannelId) indexes into
it. Pass <code>default</code> (empty) if no named channels are used. The buffer is fully
overwritten; callers may reuse one buffer across attributes.

`hasMin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Whether <code class="paramref">min</code> applies.

`min` [float](https://learn.microsoft.com/dotnet/api/system.single)

Lower clamp bound.

`hasMax` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

Whether <code class="paramref">max</code> applies.

`max` [float](https://learn.microsoft.com/dotnet/api/system.single)

Upper clamp bound.

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Kernel_AttributeKernel_Clamp_System_Single_System_Boolean_System_Single_System_Boolean_System_Single_"></a> Clamp\(float, bool, float, bool, float\)

Clamps <code class="paramref">value</code> to its resolved bounds (SPEC §5.4): <code>max(Min, min(Max, value))</code>.
Max applies first, so when a resolved Min exceeds a resolved Max, Min wins.

```csharp
public static float Clamp(float value, bool hasMin, float min, bool hasMax, float max)
```

#### Parameters

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

`hasMin` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`min` [float](https://learn.microsoft.com/dotnet/api/system.single)

`hasMax` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`max` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)
