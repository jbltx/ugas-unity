# <a id="Jbltx_Ugas_Runtime_AreaApplicationResult"></a> Struct AreaApplicationResult

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

The result of an area application (SPEC §4.5 <code>ApplyGameplayEffectInArea</code>, §17.3): whether it was made and,
when it was, its targets in order, each with the instance its application returned (null when that application
failed or left no instance, as an Instant one does).

```csharp
public readonly struct AreaApplicationResult
```


## Properties

### <a id="Jbltx_Ugas_Runtime_AreaApplicationResult_Made"></a> Made

False when the area application was not made: it changed nothing, and [Targets](Jbltx.Ugas.Runtime.AreaApplicationResult.md#Jbltx_Ugas_Runtime_AreaApplicationResult_Targets) is empty.

```csharp
public bool Made { get; }
```

#### Property Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Runtime_AreaApplicationResult_NotMade"></a> NotMade

An area application that was not made.

```csharp
public static AreaApplicationResult NotMade { get; }
```

#### Property Value

 [AreaApplicationResult](Jbltx.Ugas.Runtime.AreaApplicationResult.md)

### <a id="Jbltx_Ugas_Runtime_AreaApplicationResult_Targets"></a> Targets

The targets in the order of §17.3 rule 5, each with what its application returned.

```csharp
public IReadOnlyList<(UgasController Target, ActiveGameplayEffect Instance)> Targets { get; }
```

#### Property Value

 [IReadOnlyList](https://learn.microsoft.com/dotnet/api/system.collections.generic.ireadonlylist-1)<\([UgasController](Jbltx.Ugas.Runtime.UgasController.md) [Target](https://learn.microsoft.com/dotnet/api/system.valuetuple-jbltx.ugas.runtime.ugascontroller,jbltx.ugas.runtime.activegameplayeffect-.target), [ActiveGameplayEffect](Jbltx.Ugas.Runtime.ActiveGameplayEffect.md) [Instance](https://learn.microsoft.com/dotnet/api/system.valuetuple-jbltx.ugas.runtime.ugascontroller,jbltx.ugas.runtime.activegameplayeffect-.instance)\)\>
