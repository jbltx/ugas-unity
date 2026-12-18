# <a id="Jbltx_Ugas_Tags_GameplayTag"></a> Struct GameplayTag

Namespace: [Jbltx.Ugas.Tags](Jbltx.Ugas.Tags.md)  

An interned hierarchical gameplay tag handle (SPEC §7). Wraps a single [Int32](https://learn.microsoft.com/dotnet/api/system.int32)
index into a [GameplayTagRegistryRuntime](Jbltx.Ugas.Tags.GameplayTagRegistryRuntime.md), so tag comparisons are integer
compares rather than string compares, and the handle is a blittable value usable in DOTS
components.

```csharp
public readonly struct GameplayTag : IEquatable<GameplayTag>
```

#### Implements

`IEquatable<GameplayTag>`

## Remarks

A tag handle is only meaningful relative to the registry that issued it. Resolve names to
handles once (at load) via [Resolve(string)](Jbltx.Ugas.Tags.GameplayTagRegistryRuntime.md#Jbltx_Ugas_Tags_GameplayTagRegistryRuntime_Resolve_System_String_), then pass handles
around. [None](Jbltx.Ugas.Tags.GameplayTag.md#Jbltx_Ugas_Tags_GameplayTag_None) (id -1) is the invalid/none tag.

## Constructors

### <a id="Jbltx_Ugas_Tags_GameplayTag__ctor_System_Int32_"></a> GameplayTag\(int\)

```csharp
public GameplayTag(int id)
```

#### Parameters

`id` [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Fields

### <a id="Jbltx_Ugas_Tags_GameplayTag_Id"></a> Id

The interned id, or -1 for the none tag.

```csharp
public readonly int Id
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Tags_GameplayTag_IsValid"></a> IsValid

True when this handle refers to a real registered tag.

```csharp
public bool IsValid { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTag_None"></a> None

The none/invalid tag.

```csharp
public static GameplayTag None { get; }
```

#### Property Value

 [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

## Methods

### <a id="Jbltx_Ugas_Tags_GameplayTag_Equals_Jbltx_Ugas_Tags_GameplayTag_"></a> Equals\(GameplayTag\)

Indicates whether the current object is equal to another object of the same type.

```csharp
public bool Equals(GameplayTag other)
```

#### Parameters

`other` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

An object to compare with this object.

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

<a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool">true</a> if the current object is equal to the <code class="paramref">other</code> parameter; otherwise, <a href="https://learn.microsoft.com/dotnet/csharp/language-reference/builtin-types/bool">false</a>.

### <a id="Jbltx_Ugas_Tags_GameplayTag_Equals_System_Object_"></a> Equals\(object\)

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

### <a id="Jbltx_Ugas_Tags_GameplayTag_GetHashCode"></a> GetHashCode\(\)

Returns the hash code for this instance.

```csharp
public override int GetHashCode()
```

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

A 32-bit signed integer that is the hash code for this instance.

### <a id="Jbltx_Ugas_Tags_GameplayTag_ToString"></a> ToString\(\)

Returns the fully qualified type name of this instance.

```csharp
public override string ToString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

The fully qualified type name.

## Operators

### <a id="Jbltx_Ugas_Tags_GameplayTag_op_Equality_Jbltx_Ugas_Tags_GameplayTag_Jbltx_Ugas_Tags_GameplayTag_"></a> operator ==\(GameplayTag, GameplayTag\)

```csharp
public static bool operator ==(GameplayTag a, GameplayTag b)
```

#### Parameters

`a` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

`b` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Tags_GameplayTag_op_Inequality_Jbltx_Ugas_Tags_GameplayTag_Jbltx_Ugas_Tags_GameplayTag_"></a> operator \!=\(GameplayTag, GameplayTag\)

```csharp
public static bool operator !=(GameplayTag a, GameplayTag b)
```

#### Parameters

`a` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

`b` [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
