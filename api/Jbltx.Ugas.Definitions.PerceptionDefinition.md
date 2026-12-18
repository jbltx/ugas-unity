# <a id="Jbltx_Ugas_Definitions_PerceptionDefinition"></a> Class PerceptionDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

Authored data for an observer's perception (SPEC §17.5): the sense volume (range + optional
field-of-view), the line-of-sight requirement, the filter of who is sensed, and the awareness
tags granted to the observer while it perceives a target. Composed as a §17.2 query by
[Perception](Jbltx.Ugas.Spatial.Perception.md). Awareness is always expressed as tags on the
observer — never hidden state (§17.5) — so gameplay reacts through the tag (e.g. a
<code>State.Perceiving</code> tag gates an aggro/chase ability).

```csharp
[CreateAssetMenu(menuName = "UGAS/Perception", fileName = "PerceptionDefinition")]
public sealed class PerceptionDefinition : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[PerceptionDefinition](Jbltx.Ugas.Definitions.PerceptionDefinition.md)

## Properties

### <a id="Jbltx_Ugas_Definitions_PerceptionDefinition_ExcludeTags"></a> ExcludeTags

```csharp
public IReadOnlyList<string> ExcludeTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_PerceptionDefinition_FovHalfAngleDeg"></a> FovHalfAngleDeg

```csharp
public float FovHalfAngleDeg { get; }
```

#### Property Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Definitions_PerceptionDefinition_PerceivingTags"></a> PerceivingTags

```csharp
public IReadOnlyList<string> PerceivingTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_PerceptionDefinition_Range"></a> Range

```csharp
public MagnitudeDefinition Range { get; }
```

#### Property Value

 [MagnitudeDefinition](Jbltx.Ugas.Definitions.MagnitudeDefinition.md)

### <a id="Jbltx_Ugas_Definitions_PerceptionDefinition_RequireLineOfSight"></a> RequireLineOfSight

```csharp
public bool RequireLineOfSight { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Definitions_PerceptionDefinition_RequireTags"></a> RequireTags

```csharp
public IReadOnlyList<string> RequireTags { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

## Methods

### <a id="Jbltx_Ugas_Definitions_PerceptionDefinition_Populate_Jbltx_Ugas_Definitions_MagnitudeDefinition_System_Single_System_Boolean_System_Collections_Generic_List_System_String__System_Collections_Generic_List_System_String__System_Collections_Generic_List_System_String__"></a> Populate\(MagnitudeDefinition, float, bool, List<string\>, List<string\>, List<string\>\)

Populates the asset (editor importer / authoring / tests).

```csharp
public void Populate(MagnitudeDefinition range, float fovHalfAngleDeg, bool requireLineOfSight, List<string> requireTags, List<string> excludeTags, List<string> perceivingTags)
```

#### Parameters

`range` [MagnitudeDefinition](Jbltx.Ugas.Definitions.MagnitudeDefinition.md)

`fovHalfAngleDeg` [float](https://learn.microsoft.com/dotnet/api/system.single)

`requireLineOfSight` [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

`requireTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`excludeTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

`perceivingTags` [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>
