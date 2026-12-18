# <a id="Jbltx_Ugas_Spatial_Perception"></a> Class Perception

Namespace: [Jbltx.Ugas.Spatial](Jbltx.Ugas.Spatial.md)  

An observer's perception (SPEC §17.5): composes a §17.2 range query (narrowed to a cone when a
field-of-view is set) with an optional line-of-sight test to decide which GCs the observer
senses. Awareness is expressed as tags on the observer — the definition's <code>PerceivingTags</code>
are granted while it perceives at least one target and removed when it perceives none — never as
hidden state (§17.5). Perception is per-observer: A perceiving B does not imply B perceives A.

```csharp
public sealed class Perception
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Perception](Jbltx.Ugas.Spatial.Perception.md)

## Remarks

Re-evaluate on the ambient §10.6 cadence (50–100 ms). [LineOfSightTest](Jbltx.Ugas.Spatial.Perception.md#Jbltx_Ugas_Spatial_Perception_LineOfSightTest) is the engine
seam for occlusion (typically a physics raycast); when null, sight is treated as unobstructed,
which keeps the range/FOV logic testable without physics. The observer is never perceived by
itself. Range resolves through the observer's [ResolveMagnitude(in MagnitudeDefinition, int, IUgasRuntime, IReadOnlyDictionary<string, float>)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_ResolveMagnitude_Jbltx_Ugas_Definitions_MagnitudeDefinition__System_Int32_Jbltx_Ugas_Runtime_IUgasRuntime_System_Collections_Generic_IReadOnlyDictionary_System_String_System_Single__), so an
AttributeBased range scales with the observer's stats.

## Constructors

### <a id="Jbltx_Ugas_Spatial_Perception__ctor_Jbltx_Ugas_Runtime_UgasController_Jbltx_Ugas_Definitions_PerceptionDefinition_"></a> Perception\(UgasController, PerceptionDefinition\)

```csharp
public Perception(UgasController observer, PerceptionDefinition definition)
```

#### Parameters

`observer` [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

`definition` [PerceptionDefinition](Jbltx.Ugas.Definitions.PerceptionDefinition.md)

## Fields

### <a id="Jbltx_Ugas_Spatial_Perception_LineOfSightTest"></a> LineOfSightTest

Occlusion test <code>(observerPos, targetPos) =&gt; hasLineOfSight</code>. Null = always visible.

```csharp
public Func<Vector3, Vector3, bool> LineOfSightTest
```

#### Field Value

 [Func](https://learn.microsoft.com/dotnet/api/system.func-3)<Vector3, Vector3, [bool](https://learn.microsoft.com/dotnet/api/system.boolean)\>

## Properties

### <a id="Jbltx_Ugas_Spatial_Perception_Definition"></a> Definition

```csharp
public PerceptionDefinition Definition { get; }
```

#### Property Value

 [PerceptionDefinition](Jbltx.Ugas.Definitions.PerceptionDefinition.md)

### <a id="Jbltx_Ugas_Spatial_Perception_IsPerceiving"></a> IsPerceiving

True while the observer perceives at least one target.

```csharp
public bool IsPerceiving { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Spatial_Perception_Observer"></a> Observer

```csharp
public UgasController Observer { get; }
```

#### Property Value

 [UgasController](Jbltx.Ugas.Runtime.UgasController.md)

### <a id="Jbltx_Ugas_Spatial_Perception_Perceived"></a> Perceived

The GCs currently perceived, as of the last [Evaluate(ISpatialQueryProvider)](Jbltx.Ugas.Spatial.Perception.md#Jbltx_Ugas_Spatial_Perception_Evaluate_Jbltx_Ugas_Spatial_ISpatialQueryProvider_).

```csharp
public IReadOnlyCollection<UgasController> Perceived { get; }
```

#### Property Value

 [IReadOnlyCollection](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlycollection-1)<[UgasController](Jbltx.Ugas.Runtime.UgasController.md)\>

## Methods

### <a id="Jbltx_Ugas_Spatial_Perception_Evaluate_Jbltx_Ugas_Spatial_ISpatialQueryProvider_"></a> Evaluate\(ISpatialQueryProvider\)

Re-computes the perceived set from the observer's current pose and reconciles the observer's
awareness tags (granted on the first perceived target, removed when none remain).

```csharp
public void Evaluate(ISpatialQueryProvider provider)
```

#### Parameters

`provider` [ISpatialQueryProvider](Jbltx.Ugas.Spatial.ISpatialQueryProvider.md)
