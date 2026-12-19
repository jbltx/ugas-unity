# <a id="Jbltx_Ugas_Runtime_AbilitySpecHandle"></a> Struct AbilitySpecHandle

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

Identifies one grant of an ability on a controller (SPEC §4.5, §8.1 <code>AbilitySpec.Handle</code>).
Handles come from the controller's grant sequence: they increase in grant order and are never
reissued, so a stale handle never names a later grant. The exception is a restore (§14.4): it puts
the controller back on its save's timeline, so handles issued after the capture are dropped and may
be issued again. Two grants of the same ability are two
grants with two handles. The default value is invalid.

```csharp
[Serializable]
public readonly struct AbilitySpecHandle : IEquatable<AbilitySpecHandle>, IComparable<AbilitySpecHandle>
```

#### Implements

`IEquatable<AbilitySpecHandle>`, 
`IComparable<AbilitySpecHandle>`

## Fields

### <a id="Jbltx_Ugas_Runtime_AbilitySpecHandle_Invalid"></a> Invalid

The handle that names no grant.

```csharp
public static readonly AbilitySpecHandle Invalid
```

#### Field Value

 [AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)

## Properties

### <a id="Jbltx_Ugas_Runtime_AbilitySpecHandle_IsValid"></a> IsValid

```csharp
public bool IsValid { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_AbilitySpecHandle_Value"></a> Value

Position in the controller's grant sequence, from 1; 0 is invalid.

```csharp
public ulong Value { get; }
```

#### Property Value

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

## Methods

### <a id="Jbltx_Ugas_Runtime_AbilitySpecHandle_CompareTo_Jbltx_Ugas_Runtime_AbilitySpecHandle_"></a> CompareTo\(AbilitySpecHandle\)

Compares the current instance with another object of the same type and returns an integer that indicates whether the current instance precedes, follows, or occurs in the same position in the sort order as the other object.

```csharp
public int CompareTo(AbilitySpecHandle other)
```

#### Parameters

`other` [AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)

An object to compare with this instance.

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

A value that indicates the relative order of the objects being compared. The return value has these meanings:

<table><thead><tr><th class="term"> Value</th><th class="description"> Meaning</th></tr></thead><tbody><tr><td class="term"> Less than zero</td><td class="description"> This instance precedes <code class="paramref">other</code> in the sort order.</td></tr><tr><td class="term"> Zero</td><td class="description"> This instance occurs in the same position in the sort order as <code class="paramref">other</code>.</td></tr><tr><td class="term"> Greater than zero</td><td class="description"> This instance follows <code class="paramref">other</code> in the sort order.</td></tr></tbody></table>

### <a id="Jbltx_Ugas_Runtime_AbilitySpecHandle_Equals_Jbltx_Ugas_Runtime_AbilitySpecHandle_"></a> Equals\(AbilitySpecHandle\)

Indicates whether the current object is equal to another object of the same type.

```csharp
public bool Equals(AbilitySpecHandle other)
```

#### Parameters

`other` [AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)

An object to compare with this object.

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

<a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool">true</a> if the current object is equal to the <code class="paramref">other</code> parameter; otherwise, <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool">false</a>.

### <a id="Jbltx_Ugas_Runtime_AbilitySpecHandle_Equals_System_Object_"></a> Equals\(object\)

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

### <a id="Jbltx_Ugas_Runtime_AbilitySpecHandle_GetHashCode"></a> GetHashCode\(\)

Returns the hash code for this instance.

```csharp
public override int GetHashCode()
```

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

A 32-bit signed integer that is the hash code for this instance.

### <a id="Jbltx_Ugas_Runtime_AbilitySpecHandle_ToString"></a> ToString\(\)

Returns the fully qualified type name of this instance.

```csharp
public override string ToString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

The fully qualified type name.

## Operators

### <a id="Jbltx_Ugas_Runtime_AbilitySpecHandle_op_Equality_Jbltx_Ugas_Runtime_AbilitySpecHandle_Jbltx_Ugas_Runtime_AbilitySpecHandle_"></a> operator ==\(AbilitySpecHandle, AbilitySpecHandle\)

```csharp
public static bool operator ==(AbilitySpecHandle a, AbilitySpecHandle b)
```

#### Parameters

`a` [AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)

`b` [AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_AbilitySpecHandle_op_Inequality_Jbltx_Ugas_Runtime_AbilitySpecHandle_Jbltx_Ugas_Runtime_AbilitySpecHandle_"></a> operator \!=\(AbilitySpecHandle, AbilitySpecHandle\)

```csharp
public static bool operator !=(AbilitySpecHandle a, AbilitySpecHandle b)
```

#### Parameters

`a` [AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)

`b` [AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
