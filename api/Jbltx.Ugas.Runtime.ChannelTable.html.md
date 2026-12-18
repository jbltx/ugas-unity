# <a id="Jbltx_Ugas_Runtime_ChannelTable"></a> Class ChannelTable

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

Interns modifier-channel names to dense int ids for the [AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md).
The kernel addresses channels by index into a scratch buffer, so channel ids are kept compact
(0..Count-1) and the controller can size one reusable scratch buffer of length [Count](Jbltx.Ugas.Runtime.ChannelTable.md#Jbltx_Ugas_Runtime_ChannelTable_Count).

```csharp
public sealed class ChannelTable
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ChannelTable](Jbltx.Ugas.Runtime.ChannelTable.md)

## Properties

### <a id="Jbltx_Ugas_Runtime_ChannelTable_Count"></a> Count

Number of distinct named channels interned so far.

```csharp
public int Count { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Methods

### <a id="Jbltx_Ugas_Runtime_ChannelTable_GetOrAdd_System_String_"></a> GetOrAdd\(string\)

Returns the dense id for a channel name, interning it if new. Null/empty maps to
[NoChannel](Jbltx.Ugas.Kernel.ModifierSample.md#Jbltx_Ugas_Kernel_ModifierSample_NoChannel) (an implicit singleton channel).

```csharp
public int GetOrAdd(string channel)
```

#### Parameters

`channel` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)
