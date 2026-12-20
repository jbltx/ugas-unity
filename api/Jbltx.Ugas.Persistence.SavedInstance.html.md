# <a id="Jbltx_Ugas_Persistence_SavedInstance"></a> Class SavedInstance

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

One GC of a [WorldSave](Jbltx.Ugas.Persistence.WorldSave.md) (SPEC §14.6 <code>SavedInstance</code>).

```csharp
public sealed class SavedInstance
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SavedInstance](Jbltx.Ugas.Persistence.SavedInstance.md)

## Fields

### <a id="Jbltx_Ugas_Persistence_SavedInstance_Controller"></a> Controller

<code>Name</code> of the controller configuration; null for a placement of the scene. An entry with one is created
from it and its [Team](Jbltx.Ugas.Persistence.SavedInstance.md#Jbltx_Ugas_Persistence_SavedInstance_Team), also when the scene has a placement of its [InstanceId](Jbltx.Ugas.Persistence.SavedInstance.md#Jbltx_Ugas_Persistence_SavedInstance_InstanceId) (rule 2).

```csharp
public string Controller
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Persistence_SavedInstance_InstanceId"></a> InstanceId

The placement's <code>InstanceId</code> (§18.2), or the identity the title gave a spawned instance.

```csharp
public string InstanceId
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Persistence_SavedInstance_Position"></a> Position

The anchor's position (§17.1), or null: the loaded instance has no anchor (rule 9).

```csharp
public Vector3? Position
```

#### Field Value

 Vector3?

### <a id="Jbltx_Ugas_Persistence_SavedInstance_Rotation"></a> Rotation

The anchor's orientation; null is identity. Only with [Position](Jbltx.Ugas.Persistence.SavedInstance.md#Jbltx_Ugas_Persistence_SavedInstance_Position) (§14.4.1).

```csharp
public Quaternion? Rotation
```

#### Field Value

 Quaternion?

### <a id="Jbltx_Ugas_Persistence_SavedInstance_Snapshot"></a> Snapshot

The instance's state. Its [OwnerActorId](Jbltx.Ugas.Persistence.GCSnapshot.md#Jbltx_Ugas_Persistence_GCSnapshot_OwnerActorId) equals [InstanceId](Jbltx.Ugas.Persistence.SavedInstance.md#Jbltx_Ugas_Persistence_SavedInstance_InstanceId).

```csharp
public GCSnapshot Snapshot
```

#### Field Value

 [GCSnapshot](Jbltx.Ugas.Persistence.GCSnapshot.md)

### <a id="Jbltx_Ugas_Persistence_SavedInstance_Team"></a> Team

The team of an instance that is no placement (§17.2); null for none. Ignored without [Controller](Jbltx.Ugas.Persistence.SavedInstance.md#Jbltx_Ugas_Persistence_SavedInstance_Controller).

```csharp
public string Team
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)
