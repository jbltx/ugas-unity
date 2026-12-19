# <a id="Jbltx_Ugas_Definitions_StartupEffectConfig"></a> Struct StartupEffectConfig

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

An effect applied to a controller when it initialises (SPEC §4.3 step 6, the controller's
<code>StartupEffects</code>). [Effect](Jbltx.Ugas.Definitions.StartupEffectConfig.md#Jbltx_Ugas_Definitions_StartupEffectConfig_Effect) is the asset reference; when it is empty the effect is
resolved by [EffectClass](Jbltx.Ugas.Definitions.StartupEffectConfig.md#Jbltx_Ugas_Definitions_StartupEffectConfig_EffectClass) through <code>UgasController.RegisterEffect</code>.

```csharp
[Serializable]
public struct StartupEffectConfig
```


## Fields

### <a id="Jbltx_Ugas_Definitions_StartupEffectConfig_Effect"></a> Effect

```csharp
public GameplayEffectDefinition Effect
```

#### Field Value

 [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

### <a id="Jbltx_Ugas_Definitions_StartupEffectConfig_EffectClass"></a> EffectClass

```csharp
[Tooltip("Effect name, used when Effect is not assigned (resolved via UgasController.RegisterEffect).")]
public string EffectClass
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_StartupEffectConfig_Level"></a> Level

```csharp
[Min(1)]
public int Level
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)
