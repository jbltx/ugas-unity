# <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig"></a> Class GameplayControllerConfig

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

Authoring config for a [UgasController](Jbltx.Ugas.Runtime.UgasController.md), as a Unity asset
(SPEC §4). Declares which attribute sets to register, abilities to grant, the tag registry to
use, and the starting owned tags. Imported from a spec <code>gameplay_controller.yaml</code> by the
editor importer (which also captures base values into [StartingAttributeValues](Jbltx.Ugas.Definitions.GameplayControllerConfig.md#Jbltx_Ugas_Definitions_GameplayControllerConfig_StartingAttributeValues)).

```csharp
[CreateAssetMenu(menuName = "UGAS/Gameplay Controller Config", fileName = "GameplayControllerConfig")]
public sealed class GameplayControllerConfig : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md)

## Properties

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_AttributeSets"></a> AttributeSets

```csharp
public IReadOnlyList<AttributeSetDefinition> AttributeSets { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[AttributeSetDefinition](Jbltx.Ugas.Definitions.AttributeSetDefinition.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_GrantedAbilities"></a> GrantedAbilities

```csharp
public IReadOnlyList<GrantedAbilityConfig> GrantedAbilities { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[GrantedAbilityConfig](Jbltx.Ugas.Definitions.GrantedAbilityConfig.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_HasSeed"></a> HasSeed

Whether this configuration gives its controllers a [Seed](Jbltx.Ugas.Definitions.GameplayControllerConfig.md#Jbltx_Ugas_Definitions_GameplayControllerConfig_Seed) (§9.5 rule 5).

```csharp
public bool HasSeed { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_Replication"></a> Replication

```csharp
public ControllerReplication Replication { get; }
```

#### Property Value

 [ControllerReplication](Jbltx.Ugas.Definitions.ControllerReplication.md)

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_Seed"></a> Seed

The Seed each controller created from this configuration is given (§9.5 rule 5), when [HasSeed](Jbltx.Ugas.Definitions.GameplayControllerConfig.md#Jbltx_Ugas_Definitions_GameplayControllerConfig_HasSeed):
its controller stream is the stream of this Seed and Sub 0 (§9.5 rule 3).

```csharp
public ulong Seed { get; }
```

#### Property Value

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_StartingAttributeValues"></a> StartingAttributeValues

```csharp
public IReadOnlyList<GameplayControllerConfig.StartingAttribute> StartingAttributeValues { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md).[StartingAttribute](Jbltx.Ugas.Definitions.GameplayControllerConfig.StartingAttribute.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_StartingTags"></a> StartingTags

```csharp
public IReadOnlyList<string> StartingTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_StartupEffects"></a> StartupEffects

Effects applied at initialisation, in declared order, after the owned tags (§4.3).

```csharp
public IReadOnlyList<StartupEffectConfig> StartupEffects { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[StartupEffectConfig](Jbltx.Ugas.Definitions.StartupEffectConfig.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_TagRegistry"></a> TagRegistry

```csharp
public GameplayTagRegistry TagRegistry { get; }
```

#### Property Value

 [GameplayTagRegistry](Jbltx.Ugas.Definitions.GameplayTagRegistry.md)

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_Team"></a> Team

The configuration's <code>Team</code> (§4.6, §17.2), or null. Never part of a snapshot.

```csharp
public string Team { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

## Methods

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_GetOwnedTagsEffect"></a> GetOwnedTagsEffect\(\)

The runtime-generated Infinite effect that grants [StartingTags](Jbltx.Ugas.Definitions.GameplayControllerConfig.md#Jbltx_Ugas_Definitions_GameplayControllerConfig_StartingTags) (§4.3 step 5, §9.7),
or null when there are none. Created once per config and regenerated if the tags change.

```csharp
public GameplayEffectDefinition GetOwnedTagsEffect()
```

#### Returns

 [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_Populate_System_Collections_Generic_List_System_String__System_Collections_Generic_List_Jbltx_Ugas_Definitions_GameplayControllerConfig_StartingAttribute__Jbltx_Ugas_Definitions_ControllerReplication_System_String_"></a> Populate\(List<string\>, List<StartingAttribute\>, ControllerReplication, string\)

Populates the asset (used by the editor importer).

```csharp
public void Populate(List<string> startingTags, List<GameplayControllerConfig.StartingAttribute> startingValues, ControllerReplication replication, string displayName)
```

#### Parameters

`startingTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`startingValues` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md).[StartingAttribute](Jbltx.Ugas.Definitions.GameplayControllerConfig.StartingAttribute.md)\>

`replication` [ControllerReplication](Jbltx.Ugas.Definitions.ControllerReplication.md)

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_SetAttributeSets_System_Collections_Generic_List_Jbltx_Ugas_Definitions_AttributeSetDefinition__"></a> SetAttributeSets\(List<AttributeSetDefinition\>\)

```csharp
public void SetAttributeSets(List<AttributeSetDefinition> sets)
```

#### Parameters

`sets` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[AttributeSetDefinition](Jbltx.Ugas.Definitions.AttributeSetDefinition.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_SetGrantedAbilities_System_Collections_Generic_List_Jbltx_Ugas_Definitions_GrantedAbilityConfig__"></a> SetGrantedAbilities\(List<GrantedAbilityConfig\>\)

```csharp
public void SetGrantedAbilities(List<GrantedAbilityConfig> grants)
```

#### Parameters

`grants` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[GrantedAbilityConfig](Jbltx.Ugas.Definitions.GrantedAbilityConfig.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_SetSeed_System_Nullable_System_UInt64__"></a> SetSeed\(ulong?\)

Sets [Seed](Jbltx.Ugas.Definitions.GameplayControllerConfig.md#Jbltx_Ugas_Definitions_GameplayControllerConfig_Seed); null gives none.

```csharp
public void SetSeed(ulong? seed)
```

#### Parameters

`seed` [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)?

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_SetStartingAttributeValues_System_Collections_Generic_List_Jbltx_Ugas_Definitions_GameplayControllerConfig_StartingAttribute__"></a> SetStartingAttributeValues\(List<StartingAttribute\>\)

```csharp
public void SetStartingAttributeValues(List<GameplayControllerConfig.StartingAttribute> values)
```

#### Parameters

`values` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md).[StartingAttribute](Jbltx.Ugas.Definitions.GameplayControllerConfig.StartingAttribute.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_SetStartupEffects_System_Collections_Generic_List_Jbltx_Ugas_Definitions_StartupEffectConfig__"></a> SetStartupEffects\(List<StartupEffectConfig\>\)

```csharp
public void SetStartupEffects(List<StartupEffectConfig> effects)
```

#### Parameters

`effects` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[StartupEffectConfig](Jbltx.Ugas.Definitions.StartupEffectConfig.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_SetTagRegistry_Jbltx_Ugas_Definitions_GameplayTagRegistry_"></a> SetTagRegistry\(GameplayTagRegistry\)

```csharp
public void SetTagRegistry(GameplayTagRegistry registry)
```

#### Parameters

`registry` [GameplayTagRegistry](Jbltx.Ugas.Definitions.GameplayTagRegistry.md)

### <a id="Jbltx_Ugas_Definitions_GameplayControllerConfig_SetTeam_System_String_"></a> SetTeam\(string\)

Sets [Team](Jbltx.Ugas.Definitions.GameplayControllerConfig.md#Jbltx_Ugas_Definitions_GameplayControllerConfig_Team) (importer / authoring / tests). Null or empty means no team.

```csharp
public void SetTeam(string team)
```

#### Parameters

`team` [string](https://learn.microsoft.com/dotnet/api/system.string)
