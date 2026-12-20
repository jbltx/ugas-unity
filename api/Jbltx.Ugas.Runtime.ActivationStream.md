# <a id="Jbltx_Ugas_Runtime_ActivationStream"></a> Class ActivationStream

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

The activation stream of one attempt that commits (§9.5 rule 3): the stream of its <code>PredictionKey</code>
(<code>Seed</code>, <code>Sub</code>), or, for an attempt with none, of a derived seed its controller stream gave at the start
of Commit, with Sub 0. Every application its Commit or its tasks make takes its seed from this stream, in the
order they are made. It gives derived seeds and nothing else, and it ends with the attempt.

```csharp
public sealed class ActivationStream
```

#### Inheritance

[Object](https://learn.microsoft.com/dotnet/api/system.object) ← 
[ActivationStream](Jbltx.Ugas.Runtime.ActivationStream.md)

## Properties

### <a id="Jbltx_Ugas_Runtime_ActivationStream_Stream"></a> Stream

The stream as it stands: a copy, so drawing from it changes nothing.

```csharp
public UgasRandom Stream { get; }
```

#### Property Value

 [UgasRandom](Jbltx.Ugas.Prediction.UgasRandom.md)
