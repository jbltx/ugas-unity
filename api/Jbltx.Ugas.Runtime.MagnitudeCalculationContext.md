# <a id="Jbltx_Ugas_Runtime_MagnitudeCalculationContext"></a> Class MagnitudeCalculationContext

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

Read-only inputs an [IMagnitudeCalculation](Jbltx.Ugas.Runtime.IMagnitudeCalculation.md) reads (SPEC §9.4.2). No write surface.

```csharp
public sealed class MagnitudeCalculationContext
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[MagnitudeCalculationContext](Jbltx.Ugas.Runtime.MagnitudeCalculationContext.md)

## Fields

### <a id="Jbltx_Ugas_Runtime_MagnitudeCalculationContext_Level"></a> Level

The effect level.

```csharp
public int Level
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_MagnitudeCalculationContext_SetByCaller"></a> SetByCaller

Per-application SetByCaller magnitudes (§9.4.2), keyed by DataTag; null = none.

```csharp
public IReadOnlyDictionary<string, float> SetByCaller
```

#### Field Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Runtime_MagnitudeCalculationContext_Source"></a> Source

The effect's source/instigator (may be null for a self-applied effect).

```csharp
public IUgasRuntime Source
```

#### Field Value

 [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

### <a id="Jbltx_Ugas_Runtime_MagnitudeCalculationContext_Target"></a> Target

The controller the effect is resolving against.

```csharp
public IUgasRuntime Target
```

#### Field Value

 [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

## Methods

### <a id="Jbltx_Ugas_Runtime_MagnitudeCalculationContext_GetSetByCaller_System_String_System_Single_"></a> GetSetByCaller\(string, float\)

Reads a SetByCaller value by <code class="paramref">tag</code>, or <code class="paramref">fallback</code> if not supplied.

```csharp
public float GetSetByCaller(string tag, float fallback = 0)
```

#### Parameters

`tag` [string](https://learn.microsoft.com/dotnet/api/system.string)

`fallback` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_MagnitudeCalculationContext_SourceAttribute_System_String_"></a> SourceAttribute\(string\)

Current value of a source attribute (0 if no source / absent).

```csharp
public float SourceAttribute(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_MagnitudeCalculationContext_TargetAttribute_System_String_"></a> TargetAttribute\(string\)

Current value of a target attribute (0 if absent).

```csharp
public float TargetAttribute(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)
