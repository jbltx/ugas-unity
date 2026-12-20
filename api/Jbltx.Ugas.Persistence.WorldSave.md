# <a id="Jbltx_Ugas_Persistence_WorldSave"></a> Class WorldSave

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

The state of every GC of a world and what they share (SPEC §14.6): the world's clock, and every instance in
creation order with its anchor and its snapshot. A world save holds no stream of its own: every stream is in the
snapshot of the GC that holds it (§14.3.6).

```csharp
public sealed class WorldSave
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[WorldSave](Jbltx.Ugas.Persistence.WorldSave.md)

## Remarks

Written by [CaptureWorld(double?)](Jbltx.Ugas.Scene.LoadedScene.md#Jbltx_Ugas_Scene_LoadedScene_CaptureWorld_System_Nullable_System_Double__) and loaded by
[LoadWorld(WorldSave, LoadedScene, UgasWorld, Func<string, GameplayControllerConfig>, Func<string, bool>, Action<string, UgasController>)](Jbltx.Ugas.Scene.SceneLoader.md#Jbltx_Ugas_Scene_SceneLoader_LoadWorld_Jbltx_Ugas_Persistence_WorldSave_Jbltx_Ugas_Scene_LoadedScene_Jbltx_Ugas_Runtime_UgasWorld_System_Func_System_String_Jbltx_Ugas_Definitions_GameplayControllerConfig__System_Func_System_String_System_Boolean__System_Action_System_String_Jbltx_Ugas_Runtime_UgasController__). Like [GCSnapshot](Jbltx.Ugas.Persistence.GCSnapshot.md), it holds live definition
references; a document format maps names at its boundary.

## Fields

### <a id="Jbltx_Ugas_Persistence_WorldSave_CaptureTimestamp"></a> CaptureTimestamp

Title-defined clock reading at capture (§14.5), written on every snapshot too; null for none.

```csharp
public double? CaptureTimestamp
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)?

### <a id="Jbltx_Ugas_Persistence_WorldSave_ContentVersion"></a> ContentVersion

Title-defined name of the data the world was captured against. The runtime does not read it.

```csharp
public string ContentVersion
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Persistence_WorldSave_CurrentVersion"></a> CurrentVersion

The world save format this runtime reads and writes (§14.6 <code>Version</code>).

```csharp
public const int CurrentVersion = 1
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Persistence_WorldSave_Instances"></a> Instances

Every GC of the world, in creation order (§17.2).

```csharp
public readonly List<SavedInstance> Instances
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[SavedInstance](Jbltx.Ugas.Persistence.SavedInstance.md)\>

### <a id="Jbltx_Ugas_Persistence_WorldSave_Scene"></a> Scene

<code>Name</code> of the scene the world was loaded from (§18.3).

```csharp
public string Scene
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Persistence_WorldSave_Time"></a> Time

The world's tick-time clock at capture (§9.2). Never negative.

```csharp
public double Time
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Persistence_WorldSave_Version"></a> Version

Version of the save format. A load refuses any other (<code>unsupported-version</code>, §14.4.1).

```csharp
public int Version
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)
