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

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_AbilityTagLists"></a> AbilityTagLists

The six tag lists of an ability (§10.2), top-level keys since draft.32.

```csharp
public static readonly string[] AbilityTagLists
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)\[\]

## Methods

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_Detect_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> Detect\(YamlMapping\)

Detects the entity kind: from the root <code>kind</code> when present (an unknown one is
[Unknown](Jbltx.Ugas.Editor.SpecEntityKind.md#Jbltx_Ugas_Editor_SpecEntityKind_Unknown)), else from the root mapping's keys.

```csharp
public static SpecEntityKind Detect(YamlMapping root)
```

#### Parameters

`root` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

#### Returns

 [SpecEntityKind](Jbltx.Ugas.Editor.SpecEntityKind.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_EntryMapping_Jbltx_Ugas_Editor_Yaml_YamlNode_System_String_"></a> EntryMapping\(YamlNode, string\)

draft.31 short form of a list entry: a string <code>"X"</code> reads as <code>{key: X}</code> (§4.6, §7.6, §18.2). A
mapping is returned as is; anything else is null.

```csharp
public static YamlMapping EntryMapping(YamlNode item, string key)
```

#### Parameters

`item` [YamlNode](Jbltx.Ugas.Editor.Yaml.YamlNode.md)

`key` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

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

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_PopulateCurve_Jbltx_Ugas_Definitions_CurveDefinition_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> PopulateCurve\(CurveDefinition, YamlMapping\)

```csharp
public static void PopulateCurve(CurveDefinition so, YamlMapping m)
```

#### Parameters

`so` [CurveDefinition](Jbltx.Ugas.Definitions.CurveDefinition.md)

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_PopulateEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> PopulateEffect\(GameplayEffectDefinition, YamlMapping\)

```csharp
public static void PopulateEffect(GameplayEffectDefinition so, YamlMapping m)
```

#### Parameters

`so` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_PopulateInputMapping_Jbltx_Ugas_Input_InputMappingDefinition_Jbltx_Ugas_Editor_Yaml_YamlMapping_Jbltx_Ugas_Editor_InputPackContext_"></a> PopulateInputMapping\(InputMappingDefinition, YamlMapping, InputPackContext\)

Fills an input mapping (§11.5). Binding <code>Modifiers</code> are resolved by name, and the binding kind
(chord or axis) is chosen from the Action's value type, through <code class="paramref">pack</code>; validate first
with [ValidateInputMapping(YamlMapping, InputPackContext)](Jbltx.Ugas.Editor.SpecEntityMapper.md#Jbltx_Ugas_Editor_SpecEntityMapper_ValidateInputMapping_Jbltx_Ugas_Editor_Yaml_YamlMapping_Jbltx_Ugas_Editor_InputPackContext_).

```csharp
public static void PopulateInputMapping(InputMappingDefinition so, YamlMapping m, InputPackContext pack = null)
```

#### Parameters

`so` [InputMappingDefinition](Jbltx.Ugas.Input.InputMappingDefinition.md)

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

`pack` [InputPackContext](Jbltx.Ugas.Editor.InputPackContext.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_PopulateTagRegistry_Jbltx_Ugas_Definitions_GameplayTagRegistry_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> PopulateTagRegistry\(GameplayTagRegistry, YamlMapping\)

```csharp
public static void PopulateTagRegistry(GameplayTagRegistry so, YamlMapping m)
```

#### Parameters

`so` [GameplayTagRegistry](Jbltx.Ugas.Definitions.GameplayTagRegistry.md)

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_ReadShortForms_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> ReadShortForms\(YamlMapping\)

Rewrites the draft.35 short forms of a document into their long forms, in place, or returns why the document
is refused. A root <code>description</code> of an attribute set, effect, ability or controller is
<code>metadata.description</code> (§1.3; not both). An effect's <code>duration</code> group <code>{policy, seconds}</code> is
<code>durationPolicy</code> with <code>duration</code> (§9.2), and a period's <code>seconds</code> is its <code>period</code> (§9.3;
not both). A reference <code>SetName.AttributeName</code> is the attribute <code>AttributeName</code> (§6.5); set and
attribute names hold no dot. A tag registry's root <code>name</code> and <code>description</code> (§7.6) change nothing.

```csharp
public static string ReadShortForms(YamlMapping root)
```

#### Parameters

`root` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_ResetNumberErrors"></a> ResetNumberErrors\(\)

Clears the numeric field errors recorded on this thread.

```csharp
public static void ResetNumberErrors()
```

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_SplitQualified_System_String_System_String__System_String__"></a> SplitQualified\(string, out string, out string\)

Splits <code>SetName.AttributeName</code> (exactly one dot, both parts non-empty).

```csharp
public static bool SplitQualified(string written, out string set, out string attr)
```

#### Parameters

`written` [string](https://learn.microsoft.com/dotnet/api/system.string)

`set` [string](https://learn.microsoft.com/dotnet/api/system.string)

`attr` [string](https://learn.microsoft.com/dotnet/api/system.string)

#### Returns

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_TakeNumberErrors"></a> TakeNumberErrors\(\)

Returns and clears the numeric field errors recorded on this thread since the last reset.

```csharp
public static List<string> TakeNumberErrors()
```

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_ValidateAbilityDocument_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> ValidateAbilityDocument\(YamlMapping\)

Returns why an ability document is invalid before it is mapped, or null. draft.33 (§8.7): <code>effects</code> is
the short form of <code>tasks</code>, so a document does not write both; it lists at least one entry, each an
effect name or <code>{effect, target?}</code> with <code>target</code> <code>Self</code> or <code>Target</code>.

```csharp
public static string ValidateAbilityDocument(YamlMapping m)
```

#### Parameters

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_ValidateEffect_Jbltx_Ugas_Definitions_GameplayEffectDefinition_"></a> ValidateEffect\(GameplayEffectDefinition\)

Returns why an imported effect is invalid, or null. SPEC §9.1 / §9.4.2: a HasDuration effect whose
Duration is a flat ScalableFloat (no Curve) needs a finite Value greater than zero. A curve-backed or
otherwise evaluated Duration resolves at apply time (Value × Curve(x) can be positive even when Value
is not), so it is checked by the runtime on the resolved Duration instead.

```csharp
public static string ValidateEffect(GameplayEffectDefinition effect)
```

#### Parameters

`effect` [GameplayEffectDefinition](Jbltx.Ugas.Definitions.GameplayEffectDefinition.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_ValidateEffectDocument_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> ValidateEffectDocument\(YamlMapping\)

Returns why an effect document is invalid before it is mapped, or null. §9.8 / schema (draft.20): an
Instant effect has no instance to hold a grant, so <code>GrantedAbilities</code> on it is refused.

```csharp
public static string ValidateEffectDocument(YamlMapping m)
```

#### Parameters

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_ValidateInputMapping_Jbltx_Ugas_Editor_Yaml_YamlMapping_Jbltx_Ugas_Editor_InputPackContext_"></a> ValidateInputMapping\(YamlMapping, InputPackContext\)

The errors of an input mapping: a <code>Keyboard</code>, <code>Mouse</code>, <code>Gamepad</code> or <code>Gyro</code> input
must be a name of the closed catalogue ([DeviceInputCatalogue](Jbltx.Ugas.Editor.DeviceInputCatalogue.md)), an axis binding must have one
entry per component or a single vector input (§11.5), and every <code>Modifiers</code> name must resolve to a
valid Input Modifier of <code class="paramref">pack</code> (§11.6). Empty when every binding is valid.

```csharp
public static List<string> ValidateInputMapping(YamlMapping m, InputPackContext pack = null)
```

#### Parameters

`m` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

`pack` [InputPackContext](Jbltx.Ugas.Editor.InputPackContext.md)

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Editor_SpecEntityMapper_ValidateKind_Jbltx_Ugas_Editor_Yaml_YamlMapping_"></a> ValidateKind\(YamlMapping\)

Why a document's root <code>kind</code> is refused, or null when it has none or names a spec type. draft.32: an
unknown <code>kind</code> is refused (a <code>kind</code> decides over <code>$schema</code> and the keys).

```csharp
public static string ValidateKind(YamlMapping root)
```

#### Parameters

`root` [YamlMapping](Jbltx.Ugas.Editor.Yaml.YamlMapping.md)

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)
