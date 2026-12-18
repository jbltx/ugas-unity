# <a id="Jbltx_Ugas_Definitions_GrantedAbilityConfig"></a> Struct GrantedAbilityConfig

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

An ability granted to a controller at startup.

```csharp
[Serializable]
public struct GrantedAbilityConfig
```


## Fields

### <a id="Jbltx_Ugas_Definitions_GrantedAbilityConfig_Ability"></a> Ability

```csharp
public GameplayAbilityDefinition Ability
```

#### Field Value

 [GameplayAbilityDefinition](Jbltx.Ugas.Definitions.GameplayAbilityDefinition.md)

### <a id="Jbltx_Ugas_Definitions_GrantedAbilityConfig_InputID"></a> InputID

```csharp
[Tooltip("Input binding identifier; references an Action Name from the input layer.")]
public string InputID
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GrantedAbilityConfig_Level"></a> Level

```csharp
[Min(1)]
public int Level
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)
