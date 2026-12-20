# <a id="Jbltx_Ugas_Persistence_AttributeState"></a> Struct AttributeState

Namespace: [Jbltx.Ugas.Persistence](Jbltx.Ugas.Persistence.md)  

A restored attribute's authoritative base value (§14.2).

```csharp
public struct AttributeState
```


## Fields

### <a id="Jbltx_Ugas_Persistence_AttributeState_BaseValue"></a> BaseValue

```csharp
public float BaseValue
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Persistence_AttributeState_CurrentValue"></a> CurrentValue

The Current Value at capture, a copy a load may compare (§14.2, §14.4 step 6); null: none. An advance in
which a record ended or started removes every copy of the document (§14.5).

```csharp
public float? CurrentValue
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)?

### <a id="Jbltx_Ugas_Persistence_AttributeState_Name"></a> Name

```csharp
public string Name
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Persistence_AttributeState_Set"></a> Set

```csharp
public string Set
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)
