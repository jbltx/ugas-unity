# <a id="Jbltx_Ugas_Persistence_AbilityGrant"></a> Struct AbilityGrant

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

A granted ability not sourced from an active effect (§14.2).

```csharp
public struct AbilityGrant
```


## Fields

### <a id="Jbltx_Ugas_Persistence_AbilityGrant_Ability"></a> Ability

```csharp
public GameplayAbilityDefinition Ability
```

#### Field Value

 [GameplayAbilityDefinition](Jbltx.Ugas.Definitions.GameplayAbilityDefinition.md)

### <a id="Jbltx_Ugas_Persistence_AbilityGrant_Handle"></a> Handle

The grant's handle at capture (§8.1); restore grants it under this handle again (§14.4 step 3). Older records leave it invalid.

```csharp
public AbilitySpecHandle Handle
```

#### Field Value

 [AbilitySpecHandle](Jbltx.Ugas.Runtime.AbilitySpecHandle.md)

### <a id="Jbltx_Ugas_Persistence_AbilityGrant_InputID"></a> InputID

The Input Action the grant is bound to (§4.6, §11.9), or null. Older records leave it null.

```csharp
public string InputID
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Persistence_AbilityGrant_Level"></a> Level

```csharp
public int Level
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)
