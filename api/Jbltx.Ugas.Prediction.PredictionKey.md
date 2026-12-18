# <a id="Jbltx_Ugas_Prediction_PredictionKey"></a> Struct PredictionKey

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

A prediction identity (SPEC §13.4): the <code>Base</code> of one independent input and the <code>Sub</code> of one
node in its same-frame group. Keys order numerically by Base, then Sub, so <code>2:0</code> precedes <code>10:0</code>.

```csharp
public readonly struct PredictionKey : IEquatable<PredictionKey>, IComparable<PredictionKey>
```

#### Implements

`IEquatable<PredictionKey>`, 
`IComparable<PredictionKey>`

## Constructors

### <a id="Jbltx_Ugas_Prediction_PredictionKey__ctor_System_Int64_System_Int32_"></a> PredictionKey\(long, int\)

```csharp
public PredictionKey(long @base, int sub)
```

#### Parameters

`base` [long](https://learn.microsoft.com/dotnet/api/system.int64)

`sub` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Fields

### <a id="Jbltx_Ugas_Prediction_PredictionKey_Base"></a> Base

```csharp
public readonly long Base
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionKey_MaxBase"></a> MaxBase

The largest Base a client may allocate (32-bit, starting at 1).

```csharp
public const long MaxBase = 4294967295
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Prediction_PredictionKey_NoneSub"></a> NoneSub

The reserved NONE Sub; valid Subs are below it.

```csharp
public const int NoneSub = 65535
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Prediction_PredictionKey_Sub"></a> Sub

```csharp
public readonly int Sub
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="Jbltx_Ugas_Prediction_PredictionKey_CompareTo_Jbltx_Ugas_Prediction_PredictionKey_"></a> CompareTo\(PredictionKey\)

Compares the current instance with another object of the same type and returns an integer that indicates whether the current instance precedes, follows, or occurs in the same position in the sort order as the other object.

```csharp
public int CompareTo(PredictionKey other)
```

#### Parameters

`other` [PredictionKey](Jbltx.Ugas.Prediction.PredictionKey.md)

An object to compare with this instance.

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

A value that indicates the relative order of the objects being compared. The return value has these meanings:

<table><thead><tr><th class="term"> Value</th><th class="description"> Meaning</th></tr></thead><tbody><tr><td class="term"> Less than zero</td><td class="description"> This instance precedes <code class="paramref">other</code> in the sort order.</td></tr><tr><td class="term"> Zero</td><td class="description"> This instance occurs in the same position in the sort order as <code class="paramref">other</code>.</td></tr><tr><td class="term"> Greater than zero</td><td class="description"> This instance follows <code class="paramref">other</code> in the sort order.</td></tr></tbody></table>

### <a id="Jbltx_Ugas_Prediction_PredictionKey_Equals_Jbltx_Ugas_Prediction_PredictionKey_"></a> Equals\(PredictionKey\)

Indicates whether the current object is equal to another object of the same type.

```csharp
public bool Equals(PredictionKey other)
```

#### Parameters

`other` [PredictionKey](Jbltx.Ugas.Prediction.PredictionKey.md)

An object to compare with this object.

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

<a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool">true</a> if the current object is equal to the <code class="paramref">other</code> parameter; otherwise, <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool">false</a>.

### <a id="Jbltx_Ugas_Prediction_PredictionKey_Equals_System_Object_"></a> Equals\(object\)

Indicates whether this instance and a specified object are equal.

```csharp
public override bool Equals(object obj)
```

#### Parameters

`obj` [object](https://learn.microsoft.com/dotnet/api/system.object)

The object to compare with the current instance.

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

<a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool">true</a> if <code class="paramref">obj</code> and this instance are the same type and represent the same value; otherwise, <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool">false</a>.

### <a id="Jbltx_Ugas_Prediction_PredictionKey_GetHashCode"></a> GetHashCode\(\)

Returns the hash code for this instance.

```csharp
public override int GetHashCode()
```

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

A 32-bit signed integer that is the hash code for this instance.

### <a id="Jbltx_Ugas_Prediction_PredictionKey_ToString"></a> ToString\(\)

The <code>Base:Sub</code> label.

```csharp
public override string ToString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)
