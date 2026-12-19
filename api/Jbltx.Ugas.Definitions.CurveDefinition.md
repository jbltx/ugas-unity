# <a id="Jbltx_Ugas_Definitions_CurveDefinition"></a> Class CurveDefinition

Namespace: [Jbltx.Ugas.Definitions](Jbltx.Ugas.Definitions.md)  

A named curve (SPEC §9.4.2, the <code>curve</code> entity): points in strictly ascending <code>In</code>, read by a
ScalableFloat magnitude whose <code>Curve</code> names it. Imported from a spec <code>curve</code> file by the editor
importer; registered on a controller as a data set with <code>UgasController.RegisterCurves</code>, which
refuses a curve that [Validate()](Jbltx.Ugas.Definitions.CurveDefinition.md#Jbltx_Ugas_Definitions_CurveDefinition_Validate) rejects and every curve of a repeated name.

```csharp
[CreateAssetMenu(menuName = "UGAS/Curve", fileName = "Curve")]
public sealed class CurveDefinition : ScriptableObject
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[Object](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/object) ← 
[ScriptableObject](https://docs.unity.com/en-us/engine/6000.3/script-reference/unityengine/scriptableobject) ← 
[CurveDefinition](Jbltx.Ugas.Definitions.CurveDefinition.md)

## Properties

### <a id="Jbltx_Ugas_Definitions_CurveDefinition_CurveName"></a> CurveName

The curve's unique name within its data set.

```csharp
public string CurveName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_CurveDefinition_Description"></a> Description

```csharp
public string Description { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_CurveDefinition_DisplayName"></a> DisplayName

```csharp
public string DisplayName { get; }
```

#### Property Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_CurveDefinition_Points"></a> Points

```csharp
public IReadOnlyList<CurvePoint> Points { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[CurvePoint](Jbltx.Ugas.Definitions.CurvePoint.md)\>

## Methods

### <a id="Jbltx_Ugas_Definitions_CurveDefinition_Evaluate_System_Single_"></a> Evaluate\(float\)

<code>Curve(x)</code> (§9.4.2): the first point's Out at or below the first In, the last point's Out at or above
the last In, linear between neighbouring points. Assumes a curve [Validate()](Jbltx.Ugas.Definitions.CurveDefinition.md#Jbltx_Ugas_Definitions_CurveDefinition_Validate) accepts.

```csharp
public float Evaluate(float x)
```

#### Parameters

`x` [float](https://learn.microsoft.com/dotnet/api/system.single)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Definitions_CurveDefinition_Populate_System_String_System_Collections_Generic_IEnumerable_Jbltx_Ugas_Definitions_CurvePoint__System_String_System_String_"></a> Populate\(string, IEnumerable<CurvePoint\>, string, string\)

Replaces the curve's data (used by the editor importer and by code-built data sets).

```csharp
public void Populate(string curveName, IEnumerable<CurvePoint> points, string displayName = null, string description = null)
```

#### Parameters

`curveName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`points` [IEnumerable](https://learn.microsoft.com/dotnet/api/system.collections.generic.ienumerable-1)<[CurvePoint](Jbltx.Ugas.Definitions.CurvePoint.md)\>

`displayName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`description` [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Definitions_CurveDefinition_RefusalReasons_System_Collections_Generic_IReadOnlyList_Jbltx_Ugas_Definitions_CurveDefinition__"></a> RefusalReasons\(IReadOnlyList<CurveDefinition\>\)

Why the curve must be refused (§9.4.2), or null when it is well formed: a non-empty Name, at least one
point, finite values, and points in strictly ascending <code>In</code>. A repeated Name is a property of the
data set and is checked by <code>UgasController.RegisterCurves</code>.

```csharp
public static List<string> RefusalReasons(IReadOnlyList<CurveDefinition> dataSet)
```

#### Parameters

`dataSet` [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<[CurveDefinition](Jbltx.Ugas.Definitions.CurveDefinition.md)\>

#### Returns

 [List](https://learn.microsoft.com/dotnet/api/system.collections.generic.list-1)<[string](https://learn.microsoft.com/dotnet/api/system.string)\>

### <a id="Jbltx_Ugas_Definitions_CurveDefinition_Validate"></a> Validate\(\)

```csharp
public string Validate()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)
