# <a id="Jbltx_Ugas_Definitions_EffectAbilityGrant"></a> Struct EffectAbilityGrant

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

One entry of an effect's <code>GrantedAbilities</code> (§9.8, written like a controller grant, §4.6).

```csharp
[Serializable]
public struct EffectAbilityGrant
```


## Fields

### <a id="Jbltx_Ugas_Definitions_EffectAbilityGrant_Ability"></a> Ability

The ability granted; when null, [AbilityClass](Jbltx.Ugas.Definitions.EffectAbilityGrant.md#Jbltx_Ugas_Definitions_EffectAbilityGrant_AbilityClass) names it (bound later by name).

```csharp
public GameplayAbilityDefinition Ability
```

#### Field Value

 [GameplayAbilityDefinition](Jbltx.Ugas.Definitions.GameplayAbilityDefinition.md)

### <a id="Jbltx_Ugas_Definitions_EffectAbilityGrant_AbilityClass"></a> AbilityClass

```csharp
[Tooltip("Name of the ability, used when Ability is not assigned.")]
public string AbilityClass
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_EffectAbilityGrant_InputID"></a> InputID

```csharp
[Tooltip("Input Action bound to the grant (§11.2), or empty.")]
public string InputID
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_EffectAbilityGrant_Level"></a> Level

```csharp
[Tooltip("Level of the grant (>= 1). 0 or less means 1. The effect's own level plays no part (§9.8 rule 3).")]
public int Level
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

## Properties

### <a id="Jbltx_Ugas_Definitions_EffectAbilityGrant_GrantLevel"></a> GrantLevel

The grant's level: [Level](Jbltx.Ugas.Definitions.EffectAbilityGrant.md#Jbltx_Ugas_Definitions_EffectAbilityGrant_Level), or 1 when it gives none.

```csharp
public int GrantLevel { get; }
```

#### Property Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Definitions_EffectAbilityGrant_Name"></a> Name

The ability's name: the bound definition's, else [AbilityClass](Jbltx.Ugas.Definitions.EffectAbilityGrant.md#Jbltx_Ugas_Definitions_EffectAbilityGrant_AbilityClass).

```csharp
public string Name { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)
