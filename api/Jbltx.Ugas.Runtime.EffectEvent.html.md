# <a id="Jbltx_Ugas_Runtime_EffectEvent"></a> Struct EffectEvent

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

One effect event. [DueTime](Jbltx.Ugas.Runtime.EffectEvent.md#Jbltx_Ugas_Runtime_EffectEvent_DueTime) is when the event was due on the effects system's clock
(§9.3 rule 1: the schedule runs from the activation time), not the time of the tick that
processed it.

```csharp
public readonly struct EffectEvent
```


## Constructors

### <a id="Jbltx_Ugas_Runtime_EffectEvent__ctor_Jbltx_Ugas_Runtime_EffectEventKind_System_String_System_Int32_System_Double_"></a> EffectEvent\(EffectEventKind, string, int, double\)

```csharp
public EffectEvent(EffectEventKind kind, string effectName, int handle, double dueTime)
```

#### Parameters

`kind` [EffectEventKind](Jbltx.Ugas.Runtime.EffectEventKind.md)

`effectName` [string](https://learn.microsoft.com/dotnet/api/system.string)

`handle` [int](https://learn.microsoft.com/dotnet/api/system.int32)

`dueTime` [double](https://learn.microsoft.com/dotnet/api/system.double)

## Fields

### <a id="Jbltx_Ugas_Runtime_EffectEvent_DueTime"></a> DueTime

```csharp
public readonly double DueTime
```

#### Field Value

 [double](https://learn.microsoft.com/dotnet/api/system.double)

### <a id="Jbltx_Ugas_Runtime_EffectEvent_EffectName"></a> EffectName

```csharp
public readonly string EffectName
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_EffectEvent_Handle"></a> Handle

The instance handle; 0 for an Instant or rejected application.

```csharp
public readonly int Handle
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)

### <a id="Jbltx_Ugas_Runtime_EffectEvent_Kind"></a> Kind

```csharp
public readonly EffectEventKind Kind
```

#### Field Value

 [EffectEventKind](Jbltx.Ugas.Runtime.EffectEventKind.md)

## Methods

### <a id="Jbltx_Ugas_Runtime_EffectEvent_ToString"></a> ToString\(\)

Returns the fully qualified type name of this instance.

```csharp
public override string ToString()
```

#### Returns

 [string](https://learn.microsoft.com/dotnet/api/system.string)

The fully qualified type name.
