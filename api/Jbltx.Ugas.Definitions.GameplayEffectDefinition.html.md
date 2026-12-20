# <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition"></a> Class GameplayEffectDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

A gameplay effect, authored as a Unity asset (SPEC §9). Serialized to <code>.asset</code> YAML;
imported from a spec <code>gameplay_effect.yaml</code> by the editor importer. The runtime applies
it via [GameplayEffectsSystem](Jbltx.Ugas.Runtime.GameplayEffectsSystem.md).

```csharp
[CreateAssetMenu(menuName = "UGAS/Gameplay Effect", fileName = "GameplayEffectDefinition")]
public sealed class GameplayEffectDefinition : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

## Properties

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_ApplicationBlockedTags"></a> ApplicationBlockedTags

§9.1: the application fails while the target owns any of these tags (hierarchical, §7).

```csharp
public IReadOnlyList<string> ApplicationBlockedTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_ApplicationRequiredTags"></a> ApplicationRequiredTags

```csharp
public IReadOnlyList<string> ApplicationRequiredTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_Area"></a> Area

```csharp
public AreaDefinition Area { get; }
```

#### Property Value

 [AreaDefinition](Jbltx.Ugas.Definitions.AreaDefinition.md)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_Description"></a> Description

Spec `Metadata.Description` (§9.1). Presentation only: never changes behaviour.

```csharp
public string Description { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_DisplayName"></a> DisplayName

Spec `Metadata.DisplayName` (§9.1). Presentation only: never changes behaviour.

```csharp
public string DisplayName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_Duration"></a> Duration

```csharp
public MagnitudeDefinition Duration { get; }
```

#### Property Value

 [MagnitudeDefinition](Jbltx.Ugas.Definitions.MagnitudeDefinition.md)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_DurationPolicy"></a> DurationPolicy

```csharp
public DurationPolicy DurationPolicy { get; }
```

#### Property Value

 [DurationPolicy](Jbltx.Ugas.Definitions.DurationPolicy.md)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_EffectName"></a> EffectName

```csharp
public string EffectName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_EffectTags"></a> EffectTags

§9.1: tags that describe the effect; matched by [RemoveEffectsWithTags](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_RemoveEffectsWithTags), never granted.

```csharp
public IReadOnlyList<string> EffectTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_ExecutionClass"></a> ExecutionClass

The registered ExecCalc_* class run when this effect executes (§9.6); null/empty = none.

```csharp
public string ExecutionClass { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_ExecutionPolicy"></a> ExecutionPolicy

```csharp
public ExecutionPolicy ExecutionPolicy { get; }
```

#### Property Value

 [ExecutionPolicy](Jbltx.Ugas.Definitions.ExecutionPolicy.md)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_ExpirationEffects"></a> ExpirationEffects

§9.2: the effects named here are applied when an instance expires. Read, not applied yet.

```csharp
public IReadOnlyList<string> ExpirationEffects { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_GameplayCues"></a> GameplayCues

```csharp
public IReadOnlyList<string> GameplayCues { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_GrantedAbilities"></a> GrantedAbilities

§9.8: the abilities a running instance of this effect grants to its target, one grant per entry in
declaration order, each at the entry's level. Empty on an Instant effect.

```csharp
public IReadOnlyList<EffectAbilityGrant> GrantedAbilities { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[EffectAbilityGrant](Jbltx.Ugas.Definitions.EffectAbilityGrant.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_GrantedTags"></a> GrantedTags

```csharp
public IReadOnlyList<string> GrantedTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_HasArea"></a> HasArea

True if this effect is applied over an area rather than to a single target (§17.3).

```csharp
public bool HasArea { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_HasExecution"></a> HasExecution

True if this effect runs a custom execution calculation.

```csharp
public bool HasExecution { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_IsGenerated"></a> IsGenerated

True if this effect has periodic execution configured.

```csharp
public bool IsGenerated { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_IsPeriodic"></a> IsPeriodic

```csharp
public bool IsPeriodic { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_MaxInstances"></a> MaxInstances

§9.6 cap on active + queued instances on one target; 0 means unbounded.

```csharp
public int MaxInstances { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_Modifiers"></a> Modifiers

```csharp
public IReadOnlyList<ModifierDefinition> Modifiers { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[ModifierDefinition](Jbltx.Ugas.Definitions.ModifierDefinition.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_OverflowPolicy"></a> OverflowPolicy

§9.6: what an application at [MaxInstances](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_MaxInstances) does.

```csharp
public OverflowPolicy OverflowPolicy { get; }
```

#### Property Value

 [OverflowPolicy](Jbltx.Ugas.Definitions.OverflowPolicy.md)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_Period"></a> Period

```csharp
public PeriodDefinition Period { get; }
```

#### Property Value

 [PeriodDefinition](Jbltx.Ugas.Definitions.PeriodDefinition.md)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_Priority"></a> Priority

```csharp
public int Priority { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_RemoveEffectsWithTags"></a> RemoveEffectsWithTags

§9.1: each successful application removes, from its target, the instances of other effects whose
[GrantedTags](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_GrantedTags) or [EffectTags](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_EffectTags) match one of these tags (hierarchical, §7.3).

```csharp
public IReadOnlyList<string> RemoveEffectsWithTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_BindGrantedAbilities_System_Func_System_String_Jbltx_Ugas_Definitions_GameplayAbilityDefinition__"></a> BindGrantedAbilities\(Func<string, GameplayAbilityDefinition\>\)

Binds every entry that names its ability by [AbilityClass](Jbltx.Ugas.Definitions.EffectAbilityGrant.md#Jbltx_Ugas_Definitions_EffectAbilityGrant_AbilityClass) only, through
<code class="paramref">lookup</code> (as an ability's Cost and Cooldown are bound by name). An entry the lookup
cannot resolve stays unbound, and the runtime refuses it when an instance starts (§9.8 rule 7).

```csharp
public void BindGrantedAbilities(Func<string, GameplayAbilityDefinition> lookup)
```

#### Parameters

`lookup` [Func](https://learn.microsoft.com/dotnet/api/system.func-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [GameplayAbilityDefinition](Jbltx.Ugas.Definitions.GameplayAbilityDefinition.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_CreateGenerated_System_String_System_Collections_Generic_List_System_String__"></a> CreateGenerated\(string, List<string\>\)

Creates a runtime-generated Infinite effect that grants <code class="paramref">grantedTags</code> (§9.7).

```csharp
public static GameplayEffectDefinition CreateGenerated(string effectName, List<string> grantedTags)
```

#### Parameters

`effectName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`grantedTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

#### Returns

 [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_Populate_System_String_Jbltx_Ugas_Definitions_DurationPolicy_Jbltx_Ugas_Definitions_MagnitudeDefinition_Jbltx_Ugas_Definitions_PeriodDefinition_Jbltx_Ugas_Definitions_ExecutionPolicy_System_Int32_System_Collections_Generic_List_Jbltx_Ugas_Definitions_ModifierDefinition__System_Collections_Generic_List_System_String__System_Collections_Generic_List_System_String__System_Collections_Generic_List_System_String__"></a> Populate\(string, DurationPolicy, MagnitudeDefinition, PeriodDefinition, ExecutionPolicy, int, List<ModifierDefinition\>, List<string\>, List<string\>, List<string\>\)

Populates the asset (used by the editor importer).

```csharp
public void Populate(string effectName, DurationPolicy durationPolicy, MagnitudeDefinition duration, PeriodDefinition period, ExecutionPolicy executionPolicy, int priority, List<ModifierDefinition> modifiers, List<string> grantedTags, List<string> applicationRequiredTags, List<string> gameplayCues)
```

#### Parameters

`effectName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`durationPolicy` [DurationPolicy](Jbltx.Ugas.Definitions.DurationPolicy.md)

`duration` [MagnitudeDefinition](Jbltx.Ugas.Definitions.MagnitudeDefinition.md)

`period` [PeriodDefinition](Jbltx.Ugas.Definitions.PeriodDefinition.md)

`executionPolicy` [ExecutionPolicy](Jbltx.Ugas.Definitions.ExecutionPolicy.md)

`priority` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`modifiers` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[ModifierDefinition](Jbltx.Ugas.Definitions.ModifierDefinition.md)\>

`grantedTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`applicationRequiredTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`gameplayCues` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_SetApplicationBlockedTags_System_Collections_Generic_List_System_String__"></a> SetApplicationBlockedTags\(List<string\>\)

Sets [ApplicationBlockedTags](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_ApplicationBlockedTags) (importer / authoring / tests).

```csharp
public void SetApplicationBlockedTags(List<string> tags)
```

#### Parameters

`tags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_SetArea_Jbltx_Ugas_Definitions_AreaDefinition__"></a> SetArea\(in AreaDefinition\)

Sets the area definition (editor importer / authoring / tests).

```csharp
public void SetArea(in AreaDefinition area)
```

#### Parameters

`area` [AreaDefinition](Jbltx.Ugas.Definitions.AreaDefinition.md)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_SetEffectTags_System_Collections_Generic_List_System_String__"></a> SetEffectTags\(List<string\>\)

Sets [EffectTags](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_EffectTags) (importer / authoring / tests).

```csharp
public void SetEffectTags(List<string> tags)
```

#### Parameters

`tags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_SetExecutionClass_System_String_"></a> SetExecutionClass\(string\)

Sets the execution class name (editor importer / authoring / tests).

```csharp
public void SetExecutionClass(string executionClass)
```

#### Parameters

`executionClass` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_SetExpirationEffects_System_Collections_Generic_List_System_String__"></a> SetExpirationEffects\(List<string\>\)

Sets [ExpirationEffects](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_ExpirationEffects) (importer / authoring / tests).

```csharp
public void SetExpirationEffects(List<string> names)
```

#### Parameters

`names` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_SetGrantedAbilities_System_Collections_Generic_List_Jbltx_Ugas_Definitions_EffectAbilityGrant__"></a> SetGrantedAbilities\(List<EffectAbilityGrant\>\)

Sets [GrantedAbilities](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_GrantedAbilities) (importer / authoring / tests).

```csharp
public void SetGrantedAbilities(List<EffectAbilityGrant> grants)
```

#### Parameters

`grants` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[EffectAbilityGrant](Jbltx.Ugas.Definitions.EffectAbilityGrant.md)\>

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_SetMaxInstances_System_Int32_"></a> SetMaxInstances\(int\)

Sets [MaxInstances](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_MaxInstances) (importer / authoring / tests). Values below 1 mean unbounded.

```csharp
public void SetMaxInstances(int maxInstances)
```

#### Parameters

`maxInstances` [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_SetMetadata_System_String_System_String_"></a> SetMetadata\(string, string\)

Sets the presentation metadata (used by the editor importer).

```csharp
public void SetMetadata(string displayName, string description)
```

#### Parameters

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`description` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_SetOverflowPolicy_Jbltx_Ugas_Definitions_OverflowPolicy_"></a> SetOverflowPolicy\(OverflowPolicy\)

Sets [OverflowPolicy](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_OverflowPolicy) (importer / authoring / tests).

```csharp
public void SetOverflowPolicy(OverflowPolicy policy)
```

#### Parameters

`policy` [OverflowPolicy](Jbltx.Ugas.Definitions.OverflowPolicy.md)

### <a id="Jbltx_Ugas_Definitions_GameplayEffectDefinition_SetRemoveEffectsWithTags_System_Collections_Generic_List_System_String__"></a> SetRemoveEffectsWithTags\(List<string\>\)

Sets [RemoveEffectsWithTags](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md#Jbltx_Ugas_Definitions_GameplayEffectDefinition_RemoveEffectsWithTags) (importer / authoring / tests).

```csharp
public void SetRemoveEffectsWithTags(List<string> tags)
```

#### Parameters

`tags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>
