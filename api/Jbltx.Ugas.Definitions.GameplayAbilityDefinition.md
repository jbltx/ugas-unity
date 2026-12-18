# <a id="Jbltx_Ugas_Definitions_GameplayAbilityDefinition"></a> Class GameplayAbilityDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

A gameplay ability, authored as a Unity asset (SPEC §8). Serialized to <code>.asset</code> YAML;
imported from a spec <code>gameplay_ability.yaml</code> by the editor importer. Cost and cooldown
reference [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md) assets.

```csharp
[CreateAssetMenu(menuName = "UGAS/Gameplay Ability", fileName = "GameplayAbilityDefinition")]
public sealed class GameplayAbilityDefinition : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[GameplayAbilityDefinition](Jbltx.Ugas.Definitions.GameplayAbilityDefinition.md)

## Properties

### <a id="Jbltx_Ugas_Definitions_GameplayAbilityDefinition_AbilityName"></a> AbilityName

```csharp
public string AbilityName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GameplayAbilityDefinition_Cooldown"></a> Cooldown

```csharp
public GameplayEffectDefinition Cooldown { get; }
```

#### Property Value

 [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

### <a id="Jbltx_Ugas_Definitions_GameplayAbilityDefinition_CooldownRef"></a> CooldownRef

```csharp
public string CooldownRef { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GameplayAbilityDefinition_Cost"></a> Cost

```csharp
public GameplayEffectDefinition Cost { get; }
```

#### Property Value

 [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

### <a id="Jbltx_Ugas_Definitions_GameplayAbilityDefinition_CostRef"></a> CostRef

Spec-pack reference names, kept for late binding when the asset isn't resolved yet.

```csharp
public string CostRef { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GameplayAbilityDefinition_Tags"></a> Tags

```csharp
public AbilityTagSet Tags { get; }
```

#### Property Value

 [AbilityTagSet](Jbltx.Ugas.Definitions.AbilityTagSet.md)

### <a id="Jbltx_Ugas_Definitions_GameplayAbilityDefinition_Tasks"></a> Tasks

```csharp
public IReadOnlyList<AbilityTaskDefinition> Tasks { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[AbilityTaskDefinition](Jbltx.Ugas.Definitions.AbilityTaskDefinition.md)\>

## Methods

### <a id="Jbltx_Ugas_Definitions_GameplayAbilityDefinition_BindEffects_Jbltx_Ugas_Definitions_GameplayEffectDefinition_Jbltx_Ugas_Definitions_GameplayEffectDefinition_"></a> BindEffects\(GameplayEffectDefinition, GameplayEffectDefinition\)

Late-binds the cost/cooldown effect assets (editor importer second pass).

```csharp
public void BindEffects(GameplayEffectDefinition cost, GameplayEffectDefinition cooldown)
```

#### Parameters

`cost` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`cooldown` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

### <a id="Jbltx_Ugas_Definitions_GameplayAbilityDefinition_Populate_System_String_Jbltx_Ugas_Definitions_AbilityTagSet_System_Collections_Generic_List_Jbltx_Ugas_Definitions_AbilityTaskDefinition__System_String_System_String_System_String_System_String_"></a> Populate\(string, AbilityTagSet, List<AbilityTaskDefinition\>, string, string, string, string\)

Populates the asset (used by the editor importer).

```csharp
public void Populate(string abilityName, AbilityTagSet tags, List<AbilityTaskDefinition> tasks, string costRef, string cooldownRef, string displayName = null, string description = null)
```

#### Parameters

`abilityName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`tags` [AbilityTagSet](Jbltx.Ugas.Definitions.AbilityTagSet.md)

`tasks` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[AbilityTaskDefinition](Jbltx.Ugas.Definitions.AbilityTaskDefinition.md)\>

`costRef` [string](https://learn.microsoft.com/dotnet/api/system.string)

`cooldownRef` [string](https://learn.microsoft.com/dotnet/api/system.string)

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`description` [string](https://learn.microsoft.com/dotnet/api/system.string)
