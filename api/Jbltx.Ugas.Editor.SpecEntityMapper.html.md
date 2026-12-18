# <a id="Jbltx_Ugas_Editor_SpecEntityMapper"></a> Class SpecEntityMapper

Namespace: [Jbltx.Ugas.Editor](Jbltx.Ugas.Editor.md)  

Editor-only conversion of parsed UGAS spec YAML into the runtime ScriptableObject definitions.
This is the re-homed deserialization logic (formerly a runtime layer): the runtime never parses
YAML; it consumes the <code>.asset</code> definitions this mapper produces at import time.

```csharp
public static class SpecEntityMapper
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[SpecEntityMapper](Jbltx.Ugas.Editor.SpecEntityMapper.md)

## Remarks

Public so editor tooling and tests can convert spec text to SOs without the AssetDatabase.

## Fields

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_UnsupportedBindingFields"></a> UnsupportedBindingFields

Binding fields of the §11.5 schema that [InputBinding](Jbltx.Ugas.Input.InputBinding.md) has no runtime support for:
<code>HoldThreshold</code> (hold-to-activate) and <code>Tags</code> (per-binding <code>RequiredTags</code>).

```csharp
public static readonly string[] UnsupportedBindingFields
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

## Methods

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_Detect_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> Detect\(YamlMapping\)

Detects the entity kind from the parsed root mapping's keys.

```csharp
public static SpecEntityKind Detect(YamlMapping root)
```

#### Parameters

`root` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

#### Returns

 [SpecEntityKind](Jbltx.Ugas.Editor.SpecEntityKind.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_PopulateAbility_Jbltx_Ugas_Definitions_GameplayAbilityDefinition_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> PopulateAbility\(GameplayAbilityDefinition, YamlMapping\)

```csharp
public static void PopulateAbility(GameplayAbilityDefinition so, YamlMapping m)
```

#### Parameters

`so` [GameplayAbilityDefinition](Jbltx.Ugas.Definitions.GameplayAbilityDefinition.md)

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_PopulateAttributeSet_Jbltx_Ugas_Definitions_AttributeSetDefinition_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> PopulateAttributeSet\(AttributeSetDefinition, YamlMapping\)

```csharp
public static void PopulateAttributeSet(AttributeSetDefinition so, YamlMapping m)
```

#### Parameters

`so` [AttributeSetDefinition](Jbltx.Ugas.Definitions.AttributeSetDefinition.md)

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_PopulateController_Jbltx_Ugas_Definitions_GameplayControllerConfig_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> PopulateController\(GameplayControllerConfig, YamlMapping\)

```csharp
public static void PopulateController(GameplayControllerConfig so, YamlMapping m)
```

#### Parameters

`so` [GameplayControllerConfig](Jbltx.Ugas.Definitions.GameplayControllerConfig.md)

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_PopulateEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> PopulateEffect\(GameplayEffectDefinition, YamlMapping\)

```csharp
public static void PopulateEffect(GameplayEffectDefinition so, YamlMapping m)
```

#### Parameters

`so` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_PopulateInputMapping_Jbltx_Ugas_Input_InputMappingDefinition_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> PopulateInputMapping\(InputMappingDefinition, YamlMapping\)

Fills an input mapping (§11.5). Modifiers are references to definitions in another file, so they are
not resolved here; validate the inputs first with [ValidateInputMapping(YamlMapping)](Jbltx.Ugas.Editor.SpecEntityMapper.md#Jbltx_Ugas_Editor_SpecEntityMapper_ValidateInputMapping_Jbltx_Ugas_Editor_Yaml_YamlMapping_).

```csharp
public static void PopulateInputMapping(InputMappingDefinition so, YamlMapping m)
```

#### Parameters

`so` [InputMappingDefinition](Jbltx.Ugas.Input.InputMappingDefinition.md)

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_PopulateTagRegistry_Jbltx_Ugas_Definitions_GameplayTagRegistry_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> PopulateTagRegistry\(GameplayTagRegistry, YamlMapping\)

```csharp
public static void PopulateTagRegistry(GameplayTagRegistry so, YamlMapping m)
```

#### Parameters

`so` [GameplayTagRegistry](Jbltx.Ugas.Definitions.GameplayTagRegistry.md)

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_ValidateEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_"></a> ValidateEffect\(GameplayEffectDefinition\)

Returns why an imported effect is invalid, or null. SPEC §9.1 / §9.4.2: a HasDuration effect whose
Duration is a static ScalableFloat needs a finite Value greater than zero (an evaluated Duration is
checked when the effect is applied instead).

```csharp
public static string ValidateEffect(GameplayEffectDefinition effect)
```

#### Parameters

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_ValidateInputMapping_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> ValidateInputMapping\(YamlMapping\)

The errors of an input mapping: a <code>Keyboard</code>, <code>Mouse</code>, <code>Gamepad</code> or <code>Gyro</code> input
must be a name of the closed catalogue ([DeviceInputCatalogue](Jbltx.Ugas.Editor.DeviceInputCatalogue.md)), and a binding must not use a
field the runtime cannot honour yet ([UnsupportedBindingFields](Jbltx.Ugas.Editor.SpecEntityMapper.md#Jbltx_Ugas_Editor_SpecEntityMapper_UnsupportedBindingFields)), since importing it without
that field would change the binding's behaviour. Empty when every binding is valid.

```csharp
public static List<string> ValidateInputMapping(YamlMapping m)
```

#### Parameters

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>
