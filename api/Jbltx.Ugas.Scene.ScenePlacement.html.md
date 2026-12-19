# <a id="Jbltx_Ugas_Scene_ScenePlacement"></a> Class ScenePlacement

Namespace: [Jbltx.Ugas.Scene](Jbltx.Ugas.Scene.md)  

A Gameplay Controller instance placed into a scene (SPEC §18.2): a controller config instanced
at a world pose with startup state.

```csharp
[Serializable]
public sealed class ScenePlacement
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ScenePlacement](Jbltx.Ugas.Scene.ScenePlacement.md)

## Fields

### <a id="Jbltx_Ugas_Scene_ScenePlacement_AttributeOverrides"></a> AttributeOverrides

```csharp
[Tooltip("Base-value overrides applied after the config defaults (§5).")]
public List<AttributeOverride> AttributeOverrides
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[AttributeOverride](Jbltx.Ugas.Scene.AttributeOverride.md)\>

### <a id="Jbltx_Ugas_Scene_ScenePlacement_Controller"></a> Controller

```csharp
[Tooltip("The GameplayControllerConfig to instantiate.")]
public GameplayControllerConfig Controller
```

#### Field Value

 [GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md)

### <a id="Jbltx_Ugas_Scene_ScenePlacement_Enabled"></a> Enabled

```csharp
[Tooltip("Whether the instance spawns active. Default true.")]
public bool Enabled
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Scene_ScenePlacement_EulerRotation"></a> EulerRotation

```csharp
public Vector3 EulerRotation
```

#### Field Value

 Vector3

### <a id="Jbltx_Ugas_Scene_ScenePlacement_HasPosition"></a> HasPosition

```csharp
[Tooltip("Whether the placement has a Position (§18.2 rule 2). Without one the instance is a non-spatial controller (§17.1): it is not registered with the spatial system, so no query, area or region sees it.")]
public bool HasPosition
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Scene_ScenePlacement_InstanceId"></a> InstanceId

```csharp
[Tooltip("Stable identity — the persistence key and the handle for lookups.")]
public string InstanceId
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Scene_ScenePlacement_PlayerIndex"></a> PlayerIndex

```csharp
[Tooltip("The local player whose input this instance receives (§11.9, §18.2), numbered from 0. -1 = none: the instance receives no input. Unique among the enabled placements of a loaded world.")]
public int PlayerIndex
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Scene_ScenePlacement_Position"></a> Position

```csharp
public Vector3 Position
```

#### Field Value

 Vector3

### <a id="Jbltx_Ugas_Scene_ScenePlacement_StartupEffectLevels"></a> StartupEffectLevels

```csharp
[Tooltip("The Level of each StartupEffects entry, by index (§18.2, §9.9). A missing entry or one below 1 applies at Level 1.")]
public List<int> StartupEffectLevels
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[int](https://learn.microsoft.com/dotnet/api/system.int32)\>

### <a id="Jbltx_Ugas_Scene_ScenePlacement_StartupEffects"></a> StartupEffects

```csharp
[Tooltip("Effects applied to the instance on spawn (§9).")]
public List<GameplayEffectDefinition> StartupEffects
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)\>

### <a id="Jbltx_Ugas_Scene_ScenePlacement_StartupTags"></a> StartupTags

```csharp
[Tooltip("Tags granted to the instance on spawn (§7).")]
public List<string> StartupTags
```

#### Field Value

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Scene_ScenePlacement_Team"></a> Team

```csharp
[Tooltip("The instance's team (§17.2, §18.2): replaces the controller configuration's Team when set.")]
public string Team
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Properties

### <a id="Jbltx_Ugas_Scene_ScenePlacement_HasPlayerIndex"></a> HasPlayerIndex

True when the placement names a local player ([PlayerIndex](Jbltx.Ugas.Scene.ScenePlacement.md#Jbltx_Ugas_Scene_ScenePlacement_PlayerIndex) is 0 or more).

```csharp
public bool HasPlayerIndex { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

## Methods

### <a id="Jbltx_Ugas_Scene_ScenePlacement_StartupEffectLevel_System_Int32_"></a> StartupEffectLevel\(int\)

The Level the startup effect at <code class="paramref">index</code> is applied at (§18.2): 1 when not set.

```csharp
public int StartupEffectLevel(int index)
```

#### Parameters

`index` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [int](https://learn.microsoft.com/dotnet/api/system.int32)
