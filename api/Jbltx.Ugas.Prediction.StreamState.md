# <a id="Jbltx_Ugas_Prediction_StreamState"></a> Struct StreamState

Namespace: [Jbltx.Ugas.Prediction](Jbltx.Ugas.Prediction.md)  

A saved stream (§9.5.1, §14.3.6): the profile name, the generator state, the increment and the number of raw
words drawn. The next word depends on [State](Jbltx.Ugas.Prediction.StreamState.md#Jbltx_Ugas_Prediction_StreamState_State) and [Increment](Jbltx.Ugas.Prediction.StreamState.md#Jbltx_Ugas_Prediction_StreamState_Increment) alone; [Draws](Jbltx.Ugas.Prediction.StreamState.md#Jbltx_Ugas_Prediction_StreamState_Draws)
is a count for checks and reports. A document writes <code>State</code> and <code>Increment</code> as decimal text.

```csharp
public readonly struct StreamState : IEquatable<StreamState>
```

#### Implements

`IEquatable<StreamState>`

## Constructors

### <a id="Jbltx_Ugas_Prediction_StreamState__ctor_System_String_System_UInt64_System_UInt64_System_UInt64_"></a> StreamState\(string, ulong, ulong, ulong\)

```csharp
public StreamState(string profile, ulong state, ulong increment, ulong draws)
```

#### Parameters

`profile` [string](https://learn.microsoft.com/dotnet/api/system.string)

`state` [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

`increment` [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

`draws` [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

## Fields

### <a id="Jbltx_Ugas_Prediction_StreamState_Draws"></a> Draws

Raw words drawn.

```csharp
public readonly ulong Draws
```

#### Field Value

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

### <a id="Jbltx_Ugas_Prediction_StreamState_Increment"></a> Increment

The stream increment; odd.

```csharp
public readonly ulong Increment
```

#### Field Value

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

### <a id="Jbltx_Ugas_Prediction_StreamState_Profile"></a> Profile

The profile name, e.g. [Profile](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_Profile).

```csharp
public readonly string Profile
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Prediction_StreamState_State"></a> State

The 64-bit generator state.

```csharp
public readonly ulong State
```

#### Field Value

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

## Properties

### <a id="Jbltx_Ugas_Prediction_StreamState_IsKnownProfile"></a> IsKnownProfile

Whether this runtime implements [Profile](Jbltx.Ugas.Prediction.StreamState.md#Jbltx_Ugas_Prediction_StreamState_Profile).

```csharp
public bool IsKnownProfile { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="Jbltx_Ugas_Prediction_StreamState_Equals_Jbltx_Ugas_Prediction_StreamState_"></a> Equals\(StreamState\)

Indicates whether the current object is equal to another object of the same type.

```csharp
public bool Equals(StreamState other)
```

#### Parameters

`other` [StreamState](Jbltx.Ugas.Prediction.StreamState.md)

An object to compare with this object.

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

<a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool">true</a> if the current object is equal to the <code class="paramref">other</code> parameter; otherwise, <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool">false</a>.

### <a id="Jbltx_Ugas_Prediction_StreamState_Equals_System_Object_"></a> Equals\(object\)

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

### <a id="Jbltx_Ugas_Prediction_StreamState_GetHashCode"></a> GetHashCode\(\)

Returns the hash code for this instance.

```csharp
public override int GetHashCode()
```

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

A 32-bit signed integer that is the hash code for this instance.

### <a id="Jbltx_Ugas_Prediction_StreamState_Of_Jbltx_Ugas_Prediction_UgasRandom__"></a> Of\(in UgasRandom\)

The state of <code class="paramref">stream</code>, under the [Profile](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_Profile) profile.

```csharp
public static StreamState Of(in UgasRandom stream)
```

#### Parameters

`stream` [UgasRandom](Jbltx.Ugas.Prediction.UgasRandom.md)

#### Returns

 [StreamState](Jbltx.Ugas.Prediction.StreamState.md)

### <a id="Jbltx_Ugas_Prediction_StreamState_ToStream"></a> ToStream\(\)

The stream this state describes, installed as is (no seed is drawn).

```csharp
public UgasRandom ToStream()
```

#### Returns

 [UgasRandom](Jbltx.Ugas.Prediction.UgasRandom.md)

#### Exceptions

 [ArgumentException](https://learn.microsoft.com/dotnet/api/system.argumentexception)

The profile is not [Profile](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_Profile), or the increment is even.

### <a id="Jbltx_Ugas_Prediction_StreamState_ToString"></a> ToString\(\)

Returns the fully qualified type name of this instance.

```csharp
public override string ToString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

The fully qualified type name.
