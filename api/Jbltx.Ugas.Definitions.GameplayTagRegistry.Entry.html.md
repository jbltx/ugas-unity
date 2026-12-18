# <a id="Jbltx_Ugas_Definitions_GameplayTagRegistry_Entry"></a> Struct GameplayTagRegistry.Entry

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

```csharp
[Serializable]
public struct GameplayTagRegistry.Entry
```


## Fields

### <a id="Jbltx_Ugas_Definitions_GameplayTagRegistry_Entry_AllowMultiple"></a> AllowMultiple

```csharp
[Tooltip("Whether multiple instances of this exact tag may be held at once.")]
public bool AllowMultiple
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_GameplayTagRegistry_Entry_Description"></a> Description

```csharp
[TextArea]
public string Description
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_GameplayTagRegistry_Entry_Tag"></a> Tag

```csharp
[Tooltip("Hierarchical tag in dot notation, e.g. State.Debuff.Stunned")]
public string Tag
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)
