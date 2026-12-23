# <a id="Jbltx_Ugas_Kernel_ModifierSample"></a> Struct ModifierSample

Namespace: [Jbltx.Ugas.Kernel](Jbltx.Ugas.Kernel.md)  

A fully-resolved modifier ready for the aggregation kernel: an already-evaluated numeric
magnitude plus the metadata the §5 pipeline needs. This is a blittable value type containing
no managed references, so it can be stored in a <code>NativeArray</code> and read inside a
Burst-compiled job.

```csharp
public struct ModifierSample
```


## Remarks

<p>Channels are <b>interned to ints</b> rather than strings: [ChannelId](Jbltx.Ugas.Kernel.ModifierSample.md#Jbltx_Ugas_Kernel_ModifierSample_ChannelId) is an
index into the registry's channel table (or [NoChannel](Jbltx.Ugas.Kernel.ModifierSample.md#Jbltx_Ugas_Kernel_ModifierSample_NoChannel)). Same-channel
[Multiply](Jbltx.Ugas.Kernel.ModifierOp.md#Jbltx_Ugas_Kernel_ModifierOp_Multiply) bonuses (factor − 1) sum; different channels multiply; modifiers tagged
[NoChannel](Jbltx.Ugas.Kernel.ModifierSample.md#Jbltx_Ugas_Kernel_ModifierSample_NoChannel) each form their own implicit singleton channel (SPEC §16.3).</p>
<p>[Priority](Jbltx.Ugas.Kernel.ModifierSample.md#Jbltx_Ugas_Kernel_ModifierSample_Priority) and [Sequence](Jbltx.Ugas.Kernel.ModifierSample.md#Jbltx_Ugas_Kernel_ModifierSample_Sequence) resolve [Override](Jbltx.Ugas.Kernel.ModifierOp.md#Jbltx_Ugas_Kernel_ModifierOp_Override)
conflicts: highest priority wins, most-recently-applied (highest sequence) wins on a tie.</p>

## Constructors

### <a id="Jbltx_Ugas_Kernel_ModifierSample__ctor_Jbltx_Ugas_Kernel_ModifierOp_System_Single_System_Int32_System_Int32_System_Int64_"></a> ModifierSample\(ModifierOp, float, int, int, long\)

```csharp
public ModifierSample(ModifierOp op, float magnitude, int channelId = -1, int priority = 0, long sequence = 0)
```

#### Parameters

`op` [ModifierOp](Jbltx.Ugas.Kernel.ModifierOp.md)

`magnitude` [float](https://learn.microsoft.com/dotnet/api/system.single)

`channelId` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`sequence` [long](https://learn.microsoft.com/dotnet/api/system.int64)

## Fields

### <a id="Jbltx_Ugas_Kernel_ModifierSample_ChannelId"></a> ChannelId

Interned channel id, or [NoChannel](Jbltx.Ugas.Kernel.ModifierSample.md#Jbltx_Ugas_Kernel_ModifierSample_NoChannel).

```csharp
public int ChannelId
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Kernel_ModifierSample_Magnitude"></a> Magnitude

The resolved numeric magnitude. For [Multiply](Jbltx.Ugas.Kernel.ModifierOp.md#Jbltx_Ugas_Kernel_ModifierOp_Multiply) this is the factor (1 = no change).

```csharp
public float Magnitude
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Kernel_ModifierSample_NoChannel"></a> NoChannel

Sentinel channel id meaning "no channel" (implicit singleton multiply channel).

```csharp
public const int NoChannel = -1
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Kernel_ModifierSample_Op"></a> Op

The operation to apply.

```csharp
public ModifierOp Op
```

#### Field Value

 [ModifierOp](Jbltx.Ugas.Kernel.ModifierOp.md)

### <a id="Jbltx_Ugas_Kernel_ModifierSample_Priority"></a> Priority

Source-effect priority for Override resolution (higher wins).

```csharp
public int Priority
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Kernel_ModifierSample_Sequence"></a> Sequence

Monotonic application order; LIFO tie-breaker for Override.

```csharp
public long Sequence
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)
