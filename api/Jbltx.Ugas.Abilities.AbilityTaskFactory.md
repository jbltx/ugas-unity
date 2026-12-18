# <a id="Jbltx_Ugas_Abilities_AbilityTaskFactory"></a> Class AbilityTaskFactory

Namespace: [Jbltx.Ugas.Abilities](Jbltx.Ugas.Abilities.md)  

Builds [IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md) instances from authored [AbilityTaskDefinition](Jbltx.Ugas.Definitions.AbilityTaskDefinition.md)
data (SPEC §10). Unknown task types fall back to a [NoOpTask](Jbltx.Ugas.Abilities.NoOpTask.md) that completes
immediately, so an ability never hangs on a type this reference implementation doesn't model yet.

```csharp
public static class AbilityTaskFactory
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[AbilityTaskFactory](Jbltx.Ugas.Abilities.AbilityTaskFactory.md)

## Methods

### <a id="Jbltx_Ugas_Abilities_AbilityTaskFactory_Create_Jbltx_Ugas_Definitions_AbilityTaskDefinition__"></a> Create\(in AbilityTaskDefinition\)

Context-free convenience: builds tasks that don't need an instigator/provider.

```csharp
public static IAbilityTask Create(in AbilityTaskDefinition def)
```

#### Parameters

`def` [AbilityTaskDefinition](Jbltx.Ugas.Definitions.AbilityTaskDefinition.md)

#### Returns

 [IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)

### <a id="Jbltx_Ugas_Abilities_AbilityTaskFactory_Create_Jbltx_Ugas_Definitions_AbilityTaskDefinition__Jbltx_Ugas_Abilities_AbilityTaskContext__"></a> Create\(in AbilityTaskDefinition, in AbilityTaskContext\)

```csharp
public static IAbilityTask Create(in AbilityTaskDefinition def, in AbilityTaskContext ctx)
```

#### Parameters

`def` [AbilityTaskDefinition](Jbltx.Ugas.Definitions.AbilityTaskDefinition.md)

`ctx` [AbilityTaskContext](Jbltx.Ugas.Abilities.AbilityTaskContext.md)

#### Returns

 [IAbilityTask](Jbltx.Ugas.Abilities.IAbilityTask.md)
