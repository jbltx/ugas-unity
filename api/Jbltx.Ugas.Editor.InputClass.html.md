# <a id="Jbltx_Ugas_Editor_InputClass"></a> Enum InputClass

Namespace: [Jbltx.Ugas.Editor](Jbltx.Ugas.Editor.md)  

The "Type" column of the §11.4 Device Inputs table.

```csharp
public enum InputClass
```

## Fields

<a id="Jbltx_Ugas_Editor_InputClass_Button"></a> `Button = 0` 

A digital input: a key or a button.

<a id="Jbltx_Ugas_Editor_InputClass_Axis"></a> `Axis = 1` 

A scalar analog input: a trigger, scroll, gyro rotation or one component (X/Y) of a 2D axis.

<a id="Jbltx_Ugas_Editor_InputClass_Axis2D"></a> `Axis2D = 2` 

A 2D analog input read as a vector: a whole stick or the mouse delta (<code>Mouse.Axis</code>).
