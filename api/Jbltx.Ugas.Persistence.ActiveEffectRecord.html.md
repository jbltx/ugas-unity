# <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord"></a> Struct ActiveEffectRecord

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

A non-Instant active effect's resumable state (SPEC §14.3). Instant effects leave no active
state — they are captured implicitly through the attribute base values.

```csharp
public struct ActiveEffectRecord
```


## Fields

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_ActivationOrder"></a> ActivationOrder

§14.3.5: the running instance's rank among the running instances of its world, in the order they became
active. A capture writes it on every running record; a world save carries it on each (§14.6) and a world
load ranks the restored instances of all its controllers by it. A restore of one snapshot does not read it.
Null on a waiting record.

```csharp
public long? ActivationOrder
```

#### Field Value

 [long](https://learn.microsoft.com/dotnet/api/system.int64)?

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_CapturedMagnitudes"></a> CapturedMagnitudes

Magnitudes captured at application, by modifier index (§9.4.2, §14.3 <code>CapturedAttributes</code>): a
<code>Snapshot</code> AttributeBased magnitude, or a live one frozen when its source GC was destroyed.
NaN marks a modifier with no capture. Restore keeps these values instead of evaluating the
magnitude again. Null (a snapshot written before captures were saved) re-evaluates them.
This in-memory record stores the resolved magnitude, not the backing attribute's value.

```csharp
public float[] CapturedMagnitudes
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_CapturedValues"></a> CapturedValues

§14.3.2 <code>CapturedAttributes</code>: the Current Value each <code>Snapshot</code> AttributeBased magnitude read at
application, by modifier index (NaN: none). A save writes these, not values rebuilt from
[CapturedMagnitudes](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_CapturedMagnitudes), which is lossy. Null: not kept (a record built in code).

```csharp
public float[] CapturedValues
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)\[\]

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_CustomMagnitudes"></a> CustomMagnitudes

§9.4.2, §14.3.2 <code>CustomMagnitudes</code>: the kept value of each modifier whose magnitude is a
<code>CustomCalculation</code>, by its index in the effect's <code>Modifiers</code>. A restore uses these and never runs
the calculator; a load refuses a record that lacks one (<code>content-mismatch</code>) or holds a value that is not
finite (<code>malformed</code>). An index that names no such modifier is ignored. Null or empty: none.

```csharp
public IReadOnlyDictionary<int, float> CustomMagnitudes
```

#### Field Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[int](https://learn.microsoft.com/dotnet/api/system.int32), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_Effect"></a> Effect

```csharp
public GameplayEffectDefinition Effect
```

#### Field Value

 [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_ExecutionCount"></a> ExecutionCount

Total periodic executions fired so far (§14.3.3).

```csharp
public int ExecutionCount
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_ExecutionPolicyState"></a> ExecutionPolicyState

§14.3.4: present if and only if the effect's policy is RunInSequence. Every record of one
queue carries it, with QueueIndex 0 .. n−1 per effect; 0 is the running instance.

```csharp
public ExecutionPolicyState? ExecutionPolicyState
```

#### Field Value

 [ExecutionPolicyState](Jbltx.Ugas.Persistence.ExecutionPolicyState.md)?

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_GrantHandles"></a> GrantHandles

§9.8 / §14.3: the handles of the grants a running instance holds, one per granted entry of its effect's
GrantedAbilities in declaration order. Null or empty when it holds none; a waiting record holds none.
The grants themselves are not in [GrantedAbilities](Jbltx.Ugas.Persistence.GCSnapshot.md#Jbltx_Ugas_Persistence_GCSnapshot_GrantedAbilities): the restore makes them again.

```csharp
public List<AbilitySpecHandle> GrantHandles
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)\>

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_Handle"></a> Handle

The instance's handle at capture (§9.9, §14.3); restore creates the instance under it again (§14.4 step 2).
0 (older records) restores under a new handle above the sequence.

```csharp
public int Handle
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_HasDuration"></a> HasDuration

```csharp
public bool HasDuration
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_HasPeriodicState"></a> HasPeriodicState

Whether the document holds a <code>PeriodicState</code> for the record (§14.3.3). A load refuses one on an effect
without a Period, and a running record of a periodic effect without one (<code>content-mismatch</code>, §14.4.1).
Null: not stated (a record built in code), and neither is checked.

```csharp
public bool? HasPeriodicState
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_HasStream"></a> HasStream

Whether the document holds a <code>Stream</code> for the record. A load refuses a record of an effect with an
execution that has none, and a <code>Stream</code> on an effect without one (<code>content-mismatch</code>, §14.4.1).
Null: not stated (a record built in code), and the missing stream is not checked.

```csharp
public bool? HasStream
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)?

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_InstanceCount"></a> InstanceCount

v2: how many applications the instance stands for (§9.6 InstanceCount, §14.3.4). Modifiers and
granted tags are present once regardless. A value below 1 restores as 1.

```csharp
public int InstanceCount
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_InstigatorId"></a> InstigatorId

The effect's instigator id (§14.3.2 provenance) and its live source runtime, so a source-scaled
magnitude (§9.4.2) re-derives against the original instigator on restore instead of falling back
to the restoring controller. [Source](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_Source) is the in-memory live reference (this snapshot
holds live definition references); disk serialization would resolve [InstigatorId](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_InstigatorId).

```csharp
public int InstigatorId
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_InstigatorInstanceId"></a> InstigatorInstanceId

§14.3.2 / §14.6: in a world save, the <code>InstanceId</code> of the instigator, a GC of the save; null otherwise. A
world load resolves it once every instance is created, against the instances of the save, and binds
[Source](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_Source) to the one it names. A self-applied record's is its own instance's.

```csharp
public string InstigatorInstanceId
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_InstigatorIsOther"></a> InstigatorIsOther

§14.3.2: the instance's instigator is another GC, whether or not it still exists. A restore binds
[Source](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_Source) when that GC still exists, and otherwise restores the instance with no instigator,
reading every late <code>Source</code> read from [SourceLastValues](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_SourceLastValues). False for a self-applied
instance and for one with no instigator (a region applied it, §17.4).

```csharp
public bool InstigatorIsOther
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_Level"></a> Level

```csharp
public int Level
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_NoInstigator"></a> NoInstigator

§14.3.2: the instance has no instigator (a region applied it, or last merged into it, §17.4); a document
omits its <code>InstigatorGC</code>. False with no [InstigatorIsOther](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_InstigatorIsOther): self-applied.

```csharp
public bool NoInstigator
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_PeriodElapsed"></a> PeriodElapsed

Tick time since the last periodic execution, or since application before the first (§14.3.3);
0 &lt;= PeriodElapsed &lt; Period. The next execution is due Period − PeriodElapsed after restore.

```csharp
public double PeriodElapsed
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_RemainingDuration"></a> RemainingDuration

Tick time left at capture (§14.3.1), &gt; 0. Only meaningful when [HasDuration](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_HasDuration).
Restore expires the instance this long after the restoring clock's current time.

```csharp
public double RemainingDuration
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_SetByCaller"></a> SetByCaller

Per-application SetByCaller magnitudes (§9.4.2), so a durational SetByCaller effect resolves
to the same values after restore instead of falling back to the static magnitude.

```csharp
public IReadOnlyDictionary<string, float> SetByCaller
```

#### Field Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_Source"></a> Source

```csharp
public IUgasRuntime Source
```

#### Field Value

 [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_SourceAbility"></a> SourceAbility

§14.3.2 <code>SourceAbility</code>: the <code>Name</code> of the ability that applied the instance; null when none did.

```csharp
public string SourceAbility
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_SourceApplicationCaptures"></a> SourceApplicationCaptures

§9.5, §14.3.2 <code>CapturedAttributes</code>: the value each <code>OnApplication</code> source capture of the effect's
Execution Calculation read at application, by attribute name. Null: none kept, taken again when the load ends.

```csharp
public Dictionary<string, float> SourceApplicationCaptures
```

#### Field Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_SourceLastValues"></a> SourceLastValues

§14.3.2 <code>SourceLastValues</code>: for each Attribute the effect reads from its instigator by a late
<code>Source</code> read (a live <code>Source</code> magnitude, or one evaluated at a periodic execution, §9.4.2), its
value at the capture, or the kept value once the instigator no longer exists. Written when
[InstigatorIsOther](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_InstigatorIsOther) and the effect makes such a read; a restore refuses such a record that
lacks one (<code>content-mismatch</code>, §14.4.1). Null or empty: none.

```csharp
public IReadOnlyDictionary<string, float> SourceLastValues
```

#### Field Value

 [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_Stacks"></a> Stacks

v1 only: the old stack count. Migrated on restore into [InstanceCount](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_InstanceCount); modifiers then
count once, so a v1 snapshot with merged stacks restores to different (now correct) values.

```csharp
public int Stacks
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_Stream"></a> Stream

§14.3.6 <code>Stream</code>: the instance's effect stream (§9.5 rule 3), present exactly when its effect has an
execution. A waiting record carries the stream it took when it was applied, with <code>Draws</code> 0. A restore
installs it as is: no seed is drawn.

```csharp
public StreamState? Stream
```

#### Field Value

 [StreamState](Jbltx.Ugas.Prediction.StreamState.md)?

### <a id="Jbltx_Ugas_Persistence_ActiveEffectRecord_TargetApplicationCaptures"></a> TargetApplicationCaptures

As [SourceApplicationCaptures](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_SourceApplicationCaptures), for the target captures.

```csharp
public Dictionary<string, float> TargetApplicationCaptures
```

#### Field Value

 [Dictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.dictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>
