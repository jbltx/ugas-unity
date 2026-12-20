# <a id="Jbltx_Ugas_Persistence_GCSnapshot"></a> Class GCSnapshot

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

A snapshot of a controller's persistable state (SPEC §14.2): attribute base values, active
(non-Instant) effects, and directly-granted abilities. Current values and owned tags are
<i>derived</i> — recomputed on restore from the base values + re-applied effects — and are never
the authoritative snapshot state (§14.2).

```csharp
public sealed class GCSnapshot
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[GCSnapshot](Jbltx.Ugas.Persistence.GCSnapshot.md)

## Remarks

This reference snapshot holds live [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md) /
[GameplayAbilityDefinition](Jbltx.Ugas.Definitions.GameplayAbilityDefinition.md) references for in-memory round-trips (save/load within a
session, reconnection, replay). Disk serialization — writing effect/ability <i>class names</i>
and resolving them through registries on load — is a follow-up that reuses
<code>UgasController.ResolveEffect</code>.

## Fields

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_ActiveEffects"></a> ActiveEffects

```csharp
public readonly List<ActiveEffectRecord> ActiveEffects
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[ActiveEffectRecord](Jbltx.Ugas.Persistence.ActiveEffectRecord.md)\>

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_AttributeSets"></a> AttributeSets

The names of the Attribute Sets the document lists (§14.2 <code>AttributeSets</code>), an empty set included, which
[Attributes](Jbltx.Ugas.Persistence.GCSnapshot.md#Jbltx_Ugas_Persistence_GCSnapshot_Attributes) cannot show. A restore refuses a set the controller does not register
(<code>unknown-reference</code>, §14.4.1). Null: not stated, and only the sets of [Attributes](Jbltx.Ugas.Persistence.GCSnapshot.md#Jbltx_Ugas_Persistence_GCSnapshot_Attributes) are checked.

```csharp
public List<string> AttributeSets
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_Attributes"></a> Attributes

```csharp
public readonly List<AttributeState> Attributes
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[AttributeState](Jbltx.Ugas.Persistence.AttributeState.md)\>

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_CaptureTimestamp"></a> CaptureTimestamp

The title's clock reading at capture, not tick time: the reference point for offline advancement (§14.5).
Null: none. An advance writes the reading it is given, or removes it.

```csharp
public double? CaptureTimestamp
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)?

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_CurrentVersion"></a> CurrentVersion

The snapshot format this runtime writes.

```csharp
public const int CurrentVersion = 2
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_GrantedAbilities"></a> GrantedAbilities

```csharp
public readonly List<AbilityGrant> GrantedAbilities
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[AbilityGrant](Jbltx.Ugas.Persistence.AbilityGrant.md)\>

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_LastEffectHandle"></a> LastEffectHandle

The greatest effect handle the controller had issued at capture (§14.2). 0 means absent: a restore then
takes the greatest saved record [Handle](Jbltx.Ugas.Persistence.ActiveEffectRecord.md#Jbltx_Ugas_Persistence_ActiveEffectRecord_Handle). After a restore the controller
issues effect handles above it (§14.4 step 2).

```csharp
public int LastEffectHandle
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_LastGrantHandle"></a> LastGrantHandle

The greatest grant handle the controller had issued at capture (§14.2). 0 means absent: a restore then
takes the greatest saved grant handle. After a restore the controller issues grant handles above it (§14.4 step 3).

```csharp
public ulong LastGrantHandle
```

#### Field Value

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_OwnedTags"></a> OwnedTags

Tags owned by the controller that are NOT contributed by an active effect's <code>GrantedTags</code>
(SPEC §14.2 / §7): loose/directly-granted tags — lifecycle (<code>State.Alive</code>), class, faction,
quest flags, etc. Effect-granted tags are re-derived on restore from the re-applied effects, so
they are deliberately excluded here to avoid double-granting a ref-counted tag.

```csharp
public readonly List<string> OwnedTags
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_OwnerActorId"></a> OwnerActorId

The snapshotted controller's identity.

```csharp
public string OwnerActorId
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_Regions"></a> Regions

§14.2 region memberships: the regions the controller is a member of, in the order the regions were
placed (§18.3), each with the handles of the saved instances it applied. Empty: a member of none.

```csharp
public readonly List<RegionMembership> Regions
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[RegionMembership](Jbltx.Ugas.Persistence.RegionMembership.md)\>

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_Stream"></a> Stream

§14.3.6 <code>Stream</code>: the controller stream (§9.5 rule 3). A capture always writes it, whether or not anything
has drawn from it. Null: the snapshot says nothing of it, and a restore leaves the controller stream as it is.

```csharp
public StreamState? Stream
```

#### Field Value

 [StreamState](Jbltx.Ugas.Prediction.StreamState.md)?

### <a id="Jbltx_Ugas_Persistence_GCSnapshot_Version"></a> Version

Monotonic snapshot version for forward-compatibility checks (§14.2). Both versions store effect
timing relative to the capture instant (§14.3.1): no absolute deadline and nothing tied to the
capturing clock. Version 2 holds it in double precision and is captured after the capture
instant closes; version 1 held floats and reads the same way. A version above
[CurrentVersion](Jbltx.Ugas.Persistence.GCSnapshot.md#Jbltx_Ugas_Persistence_GCSnapshot_CurrentVersion) is rejected.

```csharp
public int Version
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)
