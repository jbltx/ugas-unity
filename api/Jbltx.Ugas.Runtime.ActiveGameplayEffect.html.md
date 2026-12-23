# <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect"></a> Class ActiveGameplayEffect

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

A live instance of a non-Instant [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md) applied to a
controller (SPEC §9, §14). These records are pooled by [GameplayEffectsSystem](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md)
(reset and reused) to avoid per-application GC allocations on the hot path.

```csharp
public sealed class ActiveGameplayEffect
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md)

## Fields

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_ActivatedAt"></a> ActivatedAt

When this instance became active (or, after a v1 snapshot migration, its schedule anchor).

```csharp
public double ActivatedAt
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_ActivationOrder"></a> ActivationOrder

When this instance became active, as a position in its [UgasWorld](Jbltx.Ugas.Runtime.UgasWorld.md)'s activation order
(§9.3 rule 4): at one instant the executions, then the expiries, of every controller in the world are
processed in ascending order of this value. 0 while the instance waits in a RunInSequence queue.

```csharp
public long ActivationOrder
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_Captured"></a> Captured

Magnitudes captured at application, by modifier index (§9.4.2): a <code>Snapshot</code> AttributeBased
magnitude, or a live one frozen when its source GC was destroyed. NaN = live. Null = none captured.

```csharp
public float[] Captured
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_CapturedValues"></a> CapturedValues

§14.3.2 <code>CapturedAttributes</code>: the Current Value each <code>Snapshot</code> AttributeBased magnitude read, by
modifier index, kept so a save writes the value read rather than one rebuilt from the magnitude (§9.4.2).
NaN = none. Null = none kept.

```csharp
public float[] CapturedValues
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_CustomMagnitudes"></a> CustomMagnitudes

§9.4.2, §14.3.2 <code>CustomMagnitudes</code>: the value of each <code>CustomCalculation</code> magnitude of the effect's
modifiers, by modifier index, evaluated once at application (when queued, for a queued instance; again on a
<code>RunInMerge</code> merge) and kept for the instance's life. NaN = none. Null = none kept.

```csharp
public float[] CustomMagnitudes
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_Definition"></a> Definition

```csharp
public GameplayEffectDefinition Definition
```

#### Field Value

 [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_Duration"></a> Duration

The duration resolved at application, used when a queued instance starts.

```csharp
public double Duration
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_ExecutionCount"></a> ExecutionCount

```csharp
public int ExecutionCount
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_ExpiresAt"></a> ExpiresAt

When a HasDuration instance ends; +Infinity for Infinite or not-yet-active (queued) instances.

```csharp
public double ExpiresAt
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_FirstExecutionAt"></a> FirstExecutionAt

When a restored instance's first scheduled execution is due (§14.3.3); NaN when the schedule
runs from [ActivatedAt](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md#Jbltx_Ugas_Runtime_ActiveGameplayEffect_ActivatedAt). Execution j is then due at FirstExecutionAt + (j − 1) × Period.

```csharp
public double FirstExecutionAt
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_Handle"></a> Handle

```csharp
public int Handle
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_HasDuration"></a> HasDuration

```csharp
public bool HasDuration
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_InstanceCount"></a> InstanceCount

How many applications this instance stands for (§9.6): 1, plus one per RunInMerge re-application
folded into it. Informational only: modifiers and granted tags stay present once, whatever the count.

```csharp
public int InstanceCount
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_InstigatorId"></a> InstigatorId

```csharp
public int InstigatorId
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_Level"></a> Level

```csharp
public int Level
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_PendingCapture"></a> PendingCapture

Restored from a snapshot that carried no captured magnitudes: its Snapshot magnitudes are taken
when the restore ends, and until then they contribute nothing (§9.4.2, §14.3).

```csharp
public bool PendingCapture
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_Period"></a> Period

The period in tick-time units, 0 when not periodic.

```csharp
public double Period
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_ScheduledExecutions"></a> ScheduledExecutions

Scheduled periodic executions performed so far (excludes ExecuteOnApplication).

```csharp
public int ScheduledExecutions
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_SetByCaller"></a> SetByCaller

Per-application SetByCaller magnitudes (§9.4.2), keyed by DataTag; set at ApplyEffect time. Null = none.

```csharp
public IReadOnlyDictionary<string, float> SetByCaller
```

#### Field Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_Source"></a> Source

The source/instigator, for resolving Source-scaled magnitudes (§9.4.2/§9.9). Null = self.

```csharp
public IUgasRuntime Source
```

#### Field Value

 [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_SourceApplicationCaptures"></a> SourceApplicationCaptures

§9.5, §14.3.2 <code>CapturedAttributes</code>: the values of the Execution Calculation's <code>OnApplication</code> source
captures, taken when the effect was applied (again on a merge), by attribute name. Null = none.

```csharp
public Dictionary<string, float> SourceApplicationCaptures
```

#### Field Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_TargetApplicationCaptures"></a> TargetApplicationCaptures

As [SourceApplicationCaptures](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md#Jbltx_Ugas_Runtime_ActiveGameplayEffect_SourceApplicationCaptures), for the target captures.

```csharp
public Dictionary<string, float> TargetApplicationCaptures
```

#### Field Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

## Properties

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_GrantHandles"></a> GrantHandles

The grants this running instance holds (§9.8), in declaration order; empty when it holds none.

```csharp
public IReadOnlyList<AbilitySpecHandle> GrantHandles { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)\>

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_IsInfinite"></a> IsInfinite

```csharp
public bool IsInfinite { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_IsPeriodic"></a> IsPeriodic

```csharp
public bool IsPeriodic { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_NextExecutionAt"></a> NextExecutionAt

When the next scheduled periodic execution is due; +Infinity when not periodic.

```csharp
public double NextExecutionAt { get; }
```

#### Property Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_SourceAbility"></a> SourceAbility

§9.9 <code>EffectContext.SourceAbility</code>: the <code>Name</code> of the ability whose Commit or task applied this
instance (§8.4, §10.8), or the expired instance's for one an expiry applied (§9.2); null when none did. After a
<code>RunInMerge</code> re-application it is the latest application's (§9.6, §14.3.2).

```csharp
public string SourceAbility { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_Stream"></a> Stream

The instance's effect stream (§9.5 rule 3), or null when its effect has no execution.

```csharp
public UgasRandom? Stream { get; }
```

#### Property Value

 [UgasRandom](Jbltx.Ugas.Prediction.UgasRandom.md)?

## Methods

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_Capture_System_Int32_System_Int32_System_Single_"></a> Capture\(int, int, float\)

Captures <code class="paramref">value</code> as modifier <code class="paramref">index</code>'s magnitude.

```csharp
public void Capture(int index, int modifierCount, float value)
```

#### Parameters

`index` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`modifierCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_CaptureValue_System_Int32_System_Int32_System_Single_"></a> CaptureValue\(int, int, float\)

Keeps <code class="paramref">value</code> as the attribute value modifier <code class="paramref">index</code>'s capture read.

```csharp
public void CaptureValue(int index, int modifierCount, float value)
```

#### Parameters

`index` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`modifierCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_KeepCustom_System_Int32_System_Int32_System_Single_"></a> KeepCustom\(int, int, float\)

Keeps <code class="paramref">value</code> as modifier <code class="paramref">index</code>'s <code>CustomCalculation</code> magnitude.

```csharp
public void KeepCustom(int index, int modifierCount, float value)
```

#### Parameters

`index` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`modifierCount` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_PeriodElapsedAt_System_Double_"></a> PeriodElapsedAt\(double\)

Time since the last periodic execution (or activation) at <code class="paramref">now</code>.

```csharp
public double PeriodElapsedAt(double now)
```

#### Parameters

`now` [double](https://learn.microsoft.com/dotnet/api/system.double)

#### Returns

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_RemainingAt_System_Double_"></a> RemainingAt\(double\)

Time left at <code class="paramref">now</code> (HasDuration); negative means Infinite/none.

```csharp
public double RemainingAt(double now)
```

#### Parameters

`now` [double](https://learn.microsoft.com/dotnet/api/system.double)

#### Returns

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_Reset"></a> Reset\(\)

Resets the record for reuse from the pool.

```csharp
public void Reset()
```

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_TryGetCaptured_System_Int32_System_Single__"></a> TryGetCaptured\(int, out float\)

The captured magnitude of modifier <code class="paramref">index</code>, if it has one.

```csharp
public bool TryGetCaptured(int index, out float value)
```

#### Parameters

`index` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_ActiveGameplayEffect_TryGetCustom_System_Int32_System_Single__"></a> TryGetCustom\(int, out float\)

The kept <code>CustomCalculation</code> magnitude of modifier <code class="paramref">index</code>, if it has one.

```csharp
public bool TryGetCustom(int index, out float value)
```

#### Parameters

`index` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)
