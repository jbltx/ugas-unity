# <a id="Jbltx_Ugas_Input_InputBufferConfig"></a> Struct InputBufferConfig

Namespace: [Jbltx.Ugas.Input](Jbltx.Ugas.Input.md)  

Input buffering configuration (SPEC §11.7).

```csharp
[Serializable]
public struct InputBufferConfig
```


## Fields

### <a id="Jbltx_Ugas_Input_InputBufferConfig_BufferWindow"></a> BufferWindow

Seconds a buffered input stays retryable before it is discarded.

```csharp
public float BufferWindow
```

#### Field Value

 [float](https://learn.microsoft.com/dotnet/api/system.single)

### <a id="Jbltx_Ugas_Input_InputBufferConfig_Enabled"></a> Enabled

Enable buffering of inputs that couldn't activate yet.

```csharp
public bool Enabled
```

#### Field Value

 [bool](https://learn.microsoft.com/dotnet/api/system.boolean)

### <a id="Jbltx_Ugas_Input_InputBufferConfig_MaxBufferSize"></a> MaxBufferSize

Max buffered inputs; 0 = unbounded. When full, the oldest is dropped.

```csharp
public int MaxBufferSize
```

#### Field Value

 [int](https://learn.microsoft.com/dotnet/api/system.int32)
