# <a id="Jbltx_Ugas_Runtime_ActivationSeed"></a> Struct ActivationSeed

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

A <code>PredictionKey</code>'s seed and stream selector (§9.5.1, §13.8.1) given to an activation: its activation stream
is the stream of ([Seed](Jbltx.Ugas.Runtime.ActivationSeed.md#Jbltx_Ugas_Runtime_ActivationSeed_Seed), [Sub](Jbltx.Ugas.Runtime.ActivationSeed.md#Jbltx_Ugas_Runtime_ActivationSeed_Sub)).

```csharp
public readonly struct ActivationSeed
```


## Constructors

### <a id="Jbltx_Ugas_Runtime_ActivationSeed__ctor_System_UInt64_System_UInt32_"></a> ActivationSeed\(ulong, uint\)

```csharp
public ActivationSeed(ulong seed, uint sub = 0)
```

#### Parameters

`seed` [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

`sub` [uint](https://learn.microsoft.com/dotnet/api/system.uint32)

#### Exceptions

 [ArgumentOutOfRangeException](https://learn.microsoft.com/dotnet/api/system.argumentoutofrangeexception)

<code class="paramref">sub</code> is above [MaxSub](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_MaxSub).

## Fields

### <a id="Jbltx_Ugas_Runtime_ActivationSeed_Seed"></a> Seed

The server-coordinated Seed.

```csharp
public readonly ulong Seed
```

#### Field Value

 [ulong](https://learn.microsoft.com/dotnet/api/system.uint64)

### <a id="Jbltx_Ugas_Runtime_ActivationSeed_Sub"></a> Sub

The stream selector, 0 through [MaxSub](Jbltx.Ugas.Prediction.UgasRandom.md#Jbltx_Ugas_Prediction_UgasRandom_MaxSub).

```csharp
public readonly uint Sub
```

#### Field Value

 [uint](https://learn.microsoft.com/dotnet/api/system.uint32)
