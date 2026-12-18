# <a id="Jbltx_Ugas_Runtime_IExecutionCalculation"></a> Interface IExecutionCalculation

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

The stateful/branching math seam for effects (SPEC §9.6): an <code>ExecCalc_*</code> that reads source
and target attributes and applies a computed result, for logic a static modifier can't express —
damage mitigation, conditional bonuses, random rolls. Registered by name on a controller and
invoked when an effect that names it executes.

```csharp
public interface IExecutionCalculation
```

## Methods

### <a id="Jbltx_Ugas_Runtime_IExecutionCalculation_Execute_Jbltx_Ugas_Runtime_ExecutionContext_"></a> Execute\(ExecutionContext\)

Runs the calculation against <code class="paramref">context</code>, applying its result to the target.

```csharp
void Execute(ExecutionContext context)
```

#### Parameters

`context` [ExecutionContext](Jbltx.Ugas.Runtime.ExecutionContext.md)
