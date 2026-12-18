# <a id="Jbltx_Ugas_Runtime_IMagnitudeCalculation"></a> Interface IMagnitudeCalculation

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

A Modifier Magnitude Calculator (MMC — SPEC §9.4.2 <code>CustomCalculation</code>): computes a single
modifier magnitude from source/target attributes, the effect level, and SetByCaller data. Named by
a magnitude's <code>CalculatorClass</code> and registered on a controller via
[RegisterMagnitudeCalculation(string, IMagnitudeCalculation)](Jbltx.Ugas.Runtime.UgasController.md#Jbltx_Ugas_Runtime_UgasController_RegisterMagnitudeCalculation_System_String_Jbltx_Ugas_Runtime_IMagnitudeCalculation_).

```csharp
public interface IMagnitudeCalculation
```

## Remarks

Distinct from an [IExecutionCalculation](Jbltx.Ugas.Runtime.IExecutionCalculation.md) (§9.6): an MMC is <b>read-only</b> — it returns a
value and applies nothing — whereas an ExecCalc writes results to the target. An MMC MUST be
deterministic given its inputs: it is evaluated on <i>every</i> attribute recompute (§5.3), so it must
not consume randomness or observe external mutable state (contrast the ExecCalc, which runs once per
execution and carries a seeded <code>Rng</code>).

## Methods

### <a id="Jbltx_Ugas_Runtime_IMagnitudeCalculation_Calculate_Jbltx_Ugas_Runtime_MagnitudeCalculationContext_"></a> Calculate\(MagnitudeCalculationContext\)

Returns the modifier magnitude for the given context. Pure — no side effects.

```csharp
float Calculate(MagnitudeCalculationContext context)
```

#### Parameters

`context` [MagnitudeCalculationContext](Jbltx.Ugas.Runtime.MagnitudeCalculationContext.md)

#### Returns

 [float](https://learn.microsoft.com/dotnet/api/system.single)
