# <a id="Jbltx_Ugas_Prediction_UgasRandom"></a> Struct UgasRandom

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

The deterministic RNG profile <code>ugas-pcg32-v1</code> (SPEC §9.5.1): PCG XSH-RR 64/32 seeded from a
server group <code>Seed</code> and a stream selector <code>Sub</code>. Predicting peers that share the profile,
seed and cursor draw identical values, and reconciliation replay (§13.5) re-draws them.

```csharp
public struct UgasRandom
```


## Remarks

Integer operations only, so the sequence is identical on every platform. A mutable value type:
copying it checkpoints the stream, and [State](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_State), [Increment](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_Increment) and
[Draws](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_Draws) with [FromState(ulong, ulong, ulong)](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_FromState_System_UInt64_System_UInt64_System_UInt64_) save and restore it explicitly.

## Constructors

### <a id="Jbltx_Ugas_Prediction_UgasRandom__ctor_System_UInt64_System_UInt32_"></a> UgasRandom\(ulong, uint\)

Creates the stream for <code class="paramref">seed</code> and <code class="paramref">sub</code>: state zero, one step,
add the seed, one more step (§9.5.1).

```csharp
public UgasRandom(ulong seed, uint sub = 0)
```

#### Parameters

`seed` [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

`sub` [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

#### Exceptions

 [ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception)

<code class="paramref">sub</code> is above [MaxSub](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_MaxSub).

## Fields

### <a id="Jbltx_Ugas_Prediction_UgasRandom_DefaultWorkBudget"></a> DefaultWorkBudget

Raw words one [TryNextInt(long, long, out int, int)](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_TryNextInt_System_Int64_System_Int64_System_Int32__System_Int32_) call may consume before it fails.

```csharp
public const int DefaultWorkBudget = 128
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Prediction_UgasRandom_MaxSub"></a> MaxSub

The largest valid <code>Sub</code>; 65535 is the reserved NONE value.

```csharp
public const uint MaxSub = 65534
```

#### Field Value

 [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

### <a id="Jbltx_Ugas_Prediction_UgasRandom_Profile"></a> Profile

The profile this generator implements.

```csharp
public const string Profile = "ugas-pcg32-v1"
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="Jbltx_Ugas_Prediction_UgasRandom_Draws"></a> Draws

Raw words consumed, rejected integer candidates included; initialization does not count.

```csharp
public readonly ulong Draws { get; }
```

#### Property Value

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

### <a id="Jbltx_Ugas_Prediction_UgasRandom_Increment"></a> Increment

The stream increment, <code>(Sub &lt;&lt; 1) | 1</code>.

```csharp
public readonly ulong Increment { get; }
```

#### Property Value

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

### <a id="Jbltx_Ugas_Prediction_UgasRandom_State"></a> State

The 64-bit generator state.

```csharp
public readonly ulong State { get; }
```

#### Property Value

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

## Methods

### <a id="Jbltx_Ugas_Prediction_UgasRandom_Chance_System_Single_"></a> Chance\(float\)

True with probability <code class="paramref">chance</code> (e.g. a crit roll); draws nothing outside (0, 1).

```csharp
public bool Chance(float chance)
```

#### Parameters

`chance` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Prediction_UgasRandom_DeriveSeed"></a> DeriveSeed\(\)

A derived seed (§9.5.1): draws two raw words, <code>high</code> then <code>low</code>, and returns
<code>high × 2^32 + low</code>. Both words count as draws of this stream. The child stream is
<code>new UgasRandom(seed, 0)</code>, with no word drawn.

```csharp
public ulong DeriveSeed()
```

#### Returns

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

### <a id="Jbltx_Ugas_Prediction_UgasRandom_FromState_System_UInt64_System_UInt64_System_UInt64_"></a> FromState\(ulong, ulong, ulong\)

Restores a stream saved from [State](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_State), [Increment](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_Increment) and [Draws](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_Draws).

```csharp
public static UgasRandom FromState(ulong state, ulong increment, ulong draws)
```

#### Parameters

`state` [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

`increment` [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

`draws` [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

#### Returns

 [UgasRandom](Jbltx.Ugas.Prediction.UgasRandom.md)

#### Exceptions

 [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

<code class="paramref">increment</code> is even.

### <a id="Jbltx_Ugas_Prediction_UgasRandom_NextFloat"></a> NextFloat\(\)

<code>(word &gt;&gt; 8) / 2^24</code>: a float in <code>[0, 1)</code>, exact in binary32.

```csharp
public float NextFloat()
```

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Prediction_UgasRandom_NextInt_System_Int64_System_Int64_"></a> NextInt\(long, long\)

An unbiased int in <code>[minInclusive, maxExclusive)</code> by rejection sampling (§9.5.1).

```csharp
public int NextInt(long minInclusive, long maxExclusive)
```

#### Parameters

`minInclusive` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`maxExclusive` [long](https://learn.microsoft.com/dotnet/api/system.int64)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Exceptions

 [ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception)

The bounds are outside <code>-2^31 &lt;= min &lt; max &lt;= 2^31</code>; nothing is drawn.

 [InvalidOperationException](https://learn.microsoft.com/dotnet/api/system.invalidoperationexception)

The work budget ran out (probability below 2^-128).

### <a id="Jbltx_Ugas_Prediction_UgasRandom_NextRange_System_Single_System_Single_"></a> NextRange\(float, float\)

A float in <code>[min, max)</code>.

```csharp
public float NextRange(float min, float max)
```

#### Parameters

`min` [float](https://learn.microsoft.com/dotnet/api/system.single)

`max` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Prediction_UgasRandom_NextUInt32"></a> NextUInt32\(\)

The next raw 32-bit word.

```csharp
public uint NextUInt32()
```

#### Returns

 [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

### <a id="Jbltx_Ugas_Prediction_UgasRandom_TryNextInt_System_Int64_System_Int64_System_Int32__System_Int32_"></a> TryNextInt\(long, long, out int, int\)

Draws words until one is at least <code>2^32 mod span</code> and returns <code>min + word mod span</code>.
Returns false after <code class="paramref">workBudget</code> rejected words instead of a biased value;
the rejected words stay drawn.

```csharp
public bool TryNextInt(long minInclusive, long maxExclusive, out int value, int workBudget = 128)
```

#### Parameters

`minInclusive` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`maxExclusive` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`value` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`workBudget` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

#### Exceptions

 [ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception)

The bounds are outside <code>-2^31 &lt;= min &lt; max &lt;= 2^31</code>; nothing is drawn.
