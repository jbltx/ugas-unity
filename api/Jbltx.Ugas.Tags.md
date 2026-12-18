# <a id="Jbltx_Ugas_Tags"></a> Namespace Jbltx.Ugas.Tags

### Classes

 [GameplayTagContainer](Jbltx.Ugas.Tags.GameplayTagContainer.md)

A reference-counted hierarchical tag container over interned [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)
handles (SPEC §7). Re-homes the validated spec query semantics onto integer handles for fast,
allocation-light queries.

 [GameplayTagRegistryRuntime](Jbltx.Ugas.Tags.GameplayTagRegistryRuntime.md)

The runtime tag table that interns dot-notation tag strings to [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)
handles and precomputes each tag's ancestor chain (SPEC §7). Built once from a
[GameplayTagRegistry](Jbltx.Ugas.Definitions.GameplayTagRegistry.md) asset; thereafter all hierarchy
queries are integer operations.

### Structs

 [GameplayTag](Jbltx.Ugas.Tags.GameplayTag.md)

An interned hierarchical gameplay tag handle (SPEC §7). Wraps a single [Int32](https://learn.microsoft.com/dotnet/api/system.int32)
index into a [GameplayTagRegistryRuntime](Jbltx.Ugas.Tags.GameplayTagRegistryRuntime.md), so tag comparisons are integer
compares rather than string compares, and the handle is a blittable value usable in DOTS
components.
