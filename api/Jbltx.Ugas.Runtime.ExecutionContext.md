# <a id="Jbltx_Ugas_Runtime_ExecutionContext"></a> Class ExecutionContext

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

The inputs an [IExecutionCalculation](Jbltx.Ugas.Runtime.IExecutionCalculation.md) reads and the surface it writes through (SPEC
§9.6/§9.9). Carries the source (instigator) and target runtimes, the effect level, and the
deterministic [Rng](Jbltx.Ugas.Runtime.ExecutionContext.md#Jbltx_Ugas_Runtime_ExecutionContext_Rng) (§9/§13.8.1) — draws advance its monotonic index within this
execution, so a predicted calc and its server replay agree.

```csharp
public sealed class ExecutionContext
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ExecutionContext](Jbltx.Ugas.Runtime.ExecutionContext.md)

## Fields

### <a id="Jbltx_Ugas_Runtime_ExecutionContext_Level"></a> Level

The effect level.

```csharp
public int Level
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_ExecutionContext_Rng"></a> Rng

<code>context.RNG</code> (§9.5): the effect stream of the application being executed. An Instant application's
stream lives for its one execution; a durational instance's stream is continued by each of its executions,
so the words drawn here are taken back onto the instance when <code>Execute</code> returns.

```csharp
public UgasRandom Rng
```

#### Field Value

 [UgasRandom](Jbltx.Ugas.Prediction.UgasRandom.md)

### <a id="Jbltx_Ugas_Runtime_ExecutionContext_SetByCaller"></a> SetByCaller

Per-application SetByCaller magnitudes (§9.4.2), keyed by DataTag; null = none supplied.

```csharp
public IReadOnlyDictionary<string, float> SetByCaller
```

#### Field Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Runtime_ExecutionContext_Source"></a> Source

The effect's source/instigator (may be null for a self-applied effect).

```csharp
public IUgasRuntime Source
```

#### Field Value

 [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

### <a id="Jbltx_Ugas_Runtime_ExecutionContext_Target"></a> Target

The controller the effect is applied to.

```csharp
public IUgasRuntime Target
```

#### Field Value

 [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

## Methods

### <a id="Jbltx_Ugas_Runtime_ExecutionContext_AddToTarget_System_String_System_Single_"></a> AddToTarget\(string, float\)

Returns an <code>Add</code> result: <code class="paramref">delta</code> is added to a target attribute's Base Value. In an
execution the runtime makes, the results are written after the effect's Modifiers, in the order returned, in
the execution's one Base Value write (§9.5).

```csharp
public void AddToTarget(string attribute, float delta)
```

#### Parameters

`attribute` [string](https://learn.microsoft.com/dotnet/api/system.string)

`delta` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_ExecutionContext_GetSetByCaller_System_String_System_Single_"></a> GetSetByCaller\(string, float\)

Reads a SetByCaller value by <code class="paramref">tag</code>, or <code class="paramref">fallback</code> if not supplied.

```csharp
public float GetSetByCaller(string tag, float fallback = 0)
```

#### Parameters

`tag` [string](https://learn.microsoft.com/dotnet/api/system.string)

`fallback` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_ExecutionContext_MultiplyTarget_System_String_System_Single_"></a> MultiplyTarget\(string, float\)

Returns a <code>Multiply</code> result: a target attribute's Base Value is multiplied by <code>magnitude</code>, a factor (§9.5).

```csharp
public void MultiplyTarget(string attribute, float magnitude)
```

#### Parameters

`attribute` [string](https://learn.microsoft.com/dotnet/api/system.string)

`magnitude` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_ExecutionContext_SetTarget_System_String_System_Single_"></a> SetTarget\(string, float\)

Returns an <code>Override</code> result: a target attribute's Base Value is set (§9.5), as [AddToTarget(string, float)](Jbltx.Ugas.Runtime.ExecutionContext.md#Jbltx_Ugas_Runtime_ExecutionContext_AddToTarget_System_String_System_Single_).

```csharp
public void SetTarget(string attribute, float value)
```

#### Parameters

`attribute` [string](https://learn.microsoft.com/dotnet/api/system.string)

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_ExecutionContext_SourceAttribute_System_String_"></a> SourceAttribute\(string\)

A source attribute: the value captured at application for an <code>OnApplication</code> source capture (§9.5),
otherwise its Current Value now (0 if no source / absent).

```csharp
public float SourceAttribute(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_ExecutionContext_TargetAttribute_System_String_"></a> TargetAttribute\(string\)

A target attribute: the value captured at application for an <code>OnApplication</code> target capture (§9.5),
otherwise its Current Value now (0 if absent).

```csharp
public float TargetAttribute(string name)
```

#### Parameters

`name` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)
