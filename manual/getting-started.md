# Getting started

## Installation

Requires **Unity 6000.3** or newer. In **Package Manager ▸ + ▸ Add package from git URL**:

```
https://github.com/jbltx/ugas-unity.git
```

Or in `Packages/manifest.json`:

```json
{ "dependencies": { "com.jbltx.ugas": "https://github.com/jbltx/ugas-unity.git" } }
```

## Quick start

```csharp
using Jbltx.Ugas.Runtime;
using UnityEngine;

var gc = new GameObject("Hero").AddComponent<UgasController>();
gc.RegisterAttributeSet(new RuntimeAttributeSet(heroAttributes));
gc.FindAttribute("Strength").BaseValue = 50f;

gc.ApplyEffect(mainStatEffect);   // +1% WeaponDamage per Strength ("MainStat" channel)
gc.ApplyEffect(fireSwordEffect);  // +20% WeaponDamage ("DamageBonuses" channel)

// 10 × 1.50 × 1.20
Debug.Log(gc.GetCurrentValue("WeaponDamage")); // 18
```

In a scene, assign a [GameplayControllerConfig](../api/Jbltx.Ugas.Definitions.GameplayControllerConfig.md) asset to the
[UgasController](../api/Jbltx.Ugas.Runtime.UgasController.md) instead. It sets everything up on `Awake`.

## Importing spec packs

Use **Assets ▸ UGAS ▸ Import Spec Pack…** and pick a genre pack folder, such as `genres/rpg` from the
[spec repo](https://github.com/jbltx/ugas). Each entity becomes the matching asset. A single entity
renamed to `*.ugasentity` is imported the same way.
