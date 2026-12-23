# <a id="Jbltx_Ugas_Runtime_IUgasRuntime"></a> Interface IUgasRuntime

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

The runtime surface that the Effects and Abilities systems use to act on their owning
controller, decoupling those systems from the concrete [UgasController](Jbltx.Ugas.Runtime.UgasController.md)
MonoBehaviour.

```csharp
public interface IUgasRuntime
```

## Properties

### <a id="Jbltx_Ugas_Runtime_IUgasRuntime_OwnedTags"></a> OwnedTags

The owned-tag container (interned handles).

```csharp
GameplayTagContainer OwnedTags { get; }
```

#### Property Value

 [GameplayTagContainer](Jbltx.Ugas.Tags.GameplayTagContainer.md)

## Methods

### <a id="Jbltx_Ugas_Runtime_IUgasRuntime_AddToBaseValue_System_String_System_Single_"></a> AddToBaseValue\(string, float\)

Adds <code class="paramref">delta</code> to the named attribute's base value (Instant effects).

```csharp
void AddToBaseValue(string attributeName, float delta)
```

#### Parameters

`attributeName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`delta` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_IUgasRuntime_ApplyEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_"></a> ApplyEffect\(GameplayEffectDefinition, int\)

Applies a gameplay effect to this controller (e.g. an ability's cost/cooldown).

```csharp
ActiveGameplayEffect ApplyEffect(GameplayEffectDefinition effect, int level)
```

#### Parameters

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md)

### <a id="Jbltx_Ugas_Runtime_IUgasRuntime_CanAfford_Jbltx_Ugas_Definitions_GameplayEffectDefinition_System_Int32_"></a> CanAfford\(GameplayEffectDefinition, int\)

The §8.3 cost check: true when applying <code class="paramref">cost</code>'s modifiers to each Base Value,
in authored order and without clamping, leaves every modified attribute at or above its resolved
<code>Min</code> (or 0 when it has none). A null cost is always affordable.

```csharp
bool CanAfford(GameplayEffectDefinition cost, int level = 1)
```

#### Parameters

`cost` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_IUgasRuntime_GetCurrentValue_System_String_"></a> GetCurrentValue\(string\)

Reads the named attribute's current (derived) value; 0 if absent.

```csharp
float GetCurrentValue(string attributeName)
```

#### Parameters

`attributeName` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_IUgasRuntime_GrantTag_System_String_"></a> GrantTag\(string\)

Grants a tag (by name) for the lifetime of an active effect.

```csharp
void GrantTag(string tag)
```

#### Parameters

`tag` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_IUgasRuntime_MultiplyBaseValue_System_String_System_Single_"></a> MultiplyBaseValue\(string, float\)

Multiplies the named attribute's base value by <code class="paramref">magnitude</code>, a factor as in the
§5.3 pipeline, applied to the Base Value by an Instant effect (§5.2). e.g. magnitude 2 doubles the
base, 0.75 removes 25%, 1 changes nothing and 0 writes 0.

```csharp
void MultiplyBaseValue(string attributeName, float magnitude)
```

#### Parameters

`attributeName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`magnitude` [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_IUgasRuntime_RecalculateAttributes"></a> RecalculateAttributes\(\)

Recomputes derived (current) attribute values after a change.

```csharp
void RecalculateAttributes()
```

### <a id="Jbltx_Ugas_Runtime_IUgasRuntime_RemoveGrantedTag_System_String_"></a> RemoveGrantedTag\(string\)

Removes a previously granted tag (by name).

```csharp
void RemoveGrantedTag(string tag)
```

#### Parameters

`tag` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_IUgasRuntime_ResolveMagnitude_Jbltx_Ugas_Definitions_MagnitudeDefinition__System_Int32_Jbltx_Ugas_Runtime_IUgasRuntime_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__"></a> ResolveMagnitude\(in MagnitudeDefinition, int, IUgasRuntime, IReadOnlyDictionary<string, float\>\)

Resolves a magnitude definition to a concrete value. AttributeBased magnitudes read this
controller's attributes unless <code class="paramref">source</code> is given and the magnitude's
<code>Source</code> is <code>Source</code> (§9.4.2), in which case they read the source/instigator.

```csharp
float ResolveMagnitude(in MagnitudeDefinition magnitude, int level, IUgasRuntime source = null, IReadOnlyDictionary<string, float> setByCaller = null)
```

#### Parameters

`magnitude` [MagnitudeDefinition](Jbltx.Ugas.Definitions.MagnitudeDefinition.md)

`level` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`source` [IUgasRuntime](Jbltx.Ugas.Runtime.IUgasRuntime.md)

`setByCaller` [IReadOnlyDictionary](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlydictionary-2)<[string](https://learn.microsoft.com/dotnet/api/system.string), [float](https://learn.microsoft.com/dotnet/api/system.single)\>

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Runtime_IUgasRuntime_SetBaseValue_System_String_System_Single_"></a> SetBaseValue\(string, float\)

Overrides the named attribute's base value (Instant Override).

```csharp
void SetBaseValue(string attributeName, float value)
```

#### Parameters

`attributeName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`value` [float](https://learn.microsoft.com/dotnet/api/system.single)
