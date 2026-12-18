# <a id="Jbltx_Ugas_Dots_AttributeValue"></a> Struct AttributeValue

Namespace: [Jbltx.Ugas.Dots](Jbltx.Ugas.Dots.md)  

ECS component holding one attribute's dual values (SPEC §5). Lives on an attribute entity in
the DOTS-accelerated backend. [BaseValue](Jbltx.Ugas.Dots.AttributeValue.md#Jbltx_Ugas_Dots_AttributeValue_BaseValue) is authoritative; [CurrentValue](Jbltx.Ugas.Dots.AttributeValue.md#Jbltx_Ugas_Dots_AttributeValue_CurrentValue)
is recomputed each evaluation by [AttributeAggregationSystem](Jbltx.Ugas.Dots.AttributeAggregationSystem.md) via the shared
[AttributeKernel](Jbltx.Ugas.Kernel.AttributeKernel.md).

```csharp
public struct AttributeValue : IComponentData
```

#### Implements

`IComponentData`

## Fields

### <a id="Jbltx_Ugas_Dots_AttributeValue_AttributeId"></a> AttributeId

Stable attribute id (interned, matches the managed runtime's naming table).

```csharp
public int AttributeId
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Dots_AttributeValue_BaseValue"></a> BaseValue

```csharp
public float BaseValue
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Dots_AttributeValue_CurrentValue"></a> CurrentValue

```csharp
public float CurrentValue
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Dots_AttributeValue_HasMax"></a> HasMax

```csharp
public bool HasMax
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Dots_AttributeValue_HasMin"></a> HasMin

```csharp
public bool HasMin
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Dots_AttributeValue_Max"></a> Max

```csharp
public float Max
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Dots_AttributeValue_Min"></a> Min

```csharp
public float Min
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)
