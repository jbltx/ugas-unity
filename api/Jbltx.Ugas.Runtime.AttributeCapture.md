# <a id="Jbltx_Ugas_Runtime_AttributeCapture"></a> Struct AttributeCapture

Namespace: [Jbltx.Ugas.Runtime](Jbltx.Ugas.Runtime.md)  

§9.5 <code>AttributeCapture</code>: one attribute an Execution Calculation captures, and when.

```csharp
[Serializable]
public struct AttributeCapture
```


## Constructors

### <a id="Jbltx_Ugas_Runtime_AttributeCapture__ctor_System_String_Jbltx_Ugas_Runtime_CaptureTime_"></a> AttributeCapture\(string, CaptureTime\)

```csharp
public AttributeCapture(string attribute, CaptureTime captureTime)
```

#### Parameters

`attribute` [string](https://learn.microsoft.com/dotnet/api/system.string)

`captureTime` [CaptureTime](Jbltx.Ugas.Runtime.CaptureTime.md)

## Fields

### <a id="Jbltx_Ugas_Runtime_AttributeCapture_Attribute"></a> Attribute

The captured attribute's name.

```csharp
public string Attribute
```

#### Field Value

 [string](https://learn.microsoft.com/dotnet/api/system.string)

### <a id="Jbltx_Ugas_Runtime_AttributeCapture_CaptureTime"></a> CaptureTime

When the attribute is read.

```csharp
public CaptureTime CaptureTime
```

#### Field Value

 [CaptureTime](Jbltx.Ugas.Runtime.CaptureTime.md)
