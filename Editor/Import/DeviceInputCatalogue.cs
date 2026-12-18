using System;
using System.Collections.Generic;

namespace Jbltx.Ugas.Editor
{
    /// <summary>The "Type" column of the §11.4 Device Inputs table.</summary>
    public enum InputClass
    {
        /// <summary>A digital input: a key or a button.</summary>
        Button,
        /// <summary>An analog input: a scalar axis (trigger, scroll, gyro), a 2D axis or one of its components.</summary>
        Axis
    }

    /// <summary>
    /// The closed catalogue of device input names (SPEC §11.4) for the <c>Keyboard</c>, <c>Mouse</c>,
    /// <c>Gamepad</c> and <c>Gyro</c> devices. <c>Touch</c> and <c>Custom</c> inputs are not catalogued.
    /// </summary>
    /// <remarks>
    /// Copied from the <c>KeyboardInput</c>, <c>MouseInput</c>, <c>GamepadInput</c> and <c>GyroInput</c> enums of
    /// <c>schemas/input_mapping.json</c> at spec tag <c>1.0.0-draft.17</c>. Update it with the spec version.
    /// </remarks>
    public static class DeviceInputCatalogue
    {
        /// <summary>Where the catalogue is defined, for error messages.</summary>
        public const string Source = "SPEC §11.4 Device Inputs (1.0.0-draft.17)";

        // Each device's names, split by the "Button" and "Axis" rows of the §11.4 table.
        private static readonly string[] KeyboardButtons =
        {
            "Key.A", "Key.B", "Key.C", "Key.D", "Key.E", "Key.F", "Key.G", "Key.H", "Key.I", "Key.J", "Key.K",
                "Key.L", "Key.M", "Key.N", "Key.O", "Key.P", "Key.Q", "Key.R", "Key.S", "Key.T", "Key.U", "Key.V",
                "Key.W", "Key.X", "Key.Y", "Key.Z", "Key.0", "Key.1", "Key.2", "Key.3", "Key.4", "Key.5", "Key.6",
                "Key.7", "Key.8", "Key.9", "Key.F1", "Key.F2", "Key.F3", "Key.F4", "Key.F5", "Key.F6", "Key.F7",
                "Key.F8", "Key.F9", "Key.F10", "Key.F11", "Key.F12", "Key.Space", "Key.Enter", "Key.Escape",
                "Key.Tab", "Key.Backspace", "Key.Delete", "Key.Insert", "Key.Home", "Key.End", "Key.PageUp",
                "Key.PageDown", "Key.CapsLock", "Key.LeftShift", "Key.RightShift", "Key.LeftCtrl", "Key.RightCtrl",
                "Key.LeftAlt", "Key.RightAlt", "Key.LeftMeta", "Key.RightMeta", "Key.UpArrow", "Key.DownArrow",
                "Key.LeftArrow", "Key.RightArrow", "Key.Minus", "Key.Equals", "Key.LeftBracket",
                "Key.RightBracket", "Key.Backslash", "Key.Semicolon", "Key.Quote", "Key.Comma", "Key.Period",
                "Key.Slash", "Key.Backquote", "Key.Numpad0", "Key.Numpad1", "Key.Numpad2", "Key.Numpad3",
                "Key.Numpad4", "Key.Numpad5", "Key.Numpad6", "Key.Numpad7", "Key.Numpad8", "Key.Numpad9",
                "Key.NumpadAdd", "Key.NumpadSubtract", "Key.NumpadMultiply", "Key.NumpadDivide",
                "Key.NumpadDecimal", "Key.NumpadEnter"
        };
        private static readonly string[] MouseButtons =
            { "Mouse.LeftButton", "Mouse.RightButton", "Mouse.MiddleButton", "Mouse.BackButton", "Mouse.ForwardButton" };
        private static readonly string[] MouseAxes = { "Mouse.Axis", "Mouse.Axis.X", "Mouse.Axis.Y", "Mouse.Scroll" };
        private static readonly string[] GamepadButtons =
        {
            "Gamepad.FaceBottom", "Gamepad.FaceRight", "Gamepad.FaceLeft", "Gamepad.FaceTop", "Gamepad.LeftShoulder",
            "Gamepad.RightShoulder", "Gamepad.LeftStickPress", "Gamepad.RightStickPress", "Gamepad.DPad.Up",
            "Gamepad.DPad.Down", "Gamepad.DPad.Left", "Gamepad.DPad.Right", "Gamepad.Start", "Gamepad.Select"
        };
        private static readonly string[] GamepadAxes =
        {
            "Gamepad.LeftTrigger", "Gamepad.RightTrigger", "Gamepad.LeftStick", "Gamepad.LeftStick.X",
            "Gamepad.LeftStick.Y", "Gamepad.RightStick", "Gamepad.RightStick.X", "Gamepad.RightStick.Y"
        };
        private static readonly string[] GyroAxes = { "Gyro.Pitch", "Gyro.Yaw", "Gyro.Roll" };

        private static readonly Dictionary<string, Dictionary<string, InputClass>> Names =
            new Dictionary<string, Dictionary<string, InputClass>>(StringComparer.Ordinal)
            {
                ["Keyboard"] = Classified(KeyboardButtons, Array.Empty<string>()),
                ["Mouse"] = Classified(MouseButtons, MouseAxes),
                ["Gamepad"] = Classified(GamepadButtons, GamepadAxes),
                ["Gyro"] = Classified(Array.Empty<string>(), GyroAxes),
            };

        private static Dictionary<string, InputClass> Classified(string[] buttons, string[] axes)
        {
            var d = new Dictionary<string, InputClass>(StringComparer.Ordinal);
            foreach (var b in buttons) d.Add(b, InputClass.Button);
            foreach (var a in axes) d.Add(a, InputClass.Axis);
            return d;
        }

        /// <summary>
        /// The §11.4 class of a catalogued input: <see cref="InputClass.Button"/> (digital) or
        /// <see cref="InputClass.Axis"/> (analog: a scalar axis, a 2D axis or one of its components), or
        /// <c>null</c> when the device has no catalogue or the name is not in it.
        /// </summary>
        public static InputClass? Classify(string device, string input)
            => IsCatalogued(device) && input != null && Names[device].TryGetValue(input, out var c) ? c : (InputClass?)null;

        /// <summary>Whether <paramref name="device"/> has a closed catalogue of input names.</summary>
        public static bool IsCatalogued(string device) => device != null && Names.ContainsKey(device);

        /// <summary>
        /// Whether <paramref name="input"/> may be bound on <paramref name="device"/>: always true for a device
        /// without a catalogue, otherwise true only for a catalogued name.
        /// </summary>
        public static bool IsAllowed(string device, string input)
            => !IsCatalogued(device) || (input != null && Names[device].ContainsKey(input));

        /// <summary>The catalogued names of <paramref name="device"/>, or an empty set.</summary>
        public static IReadOnlyCollection<string> NamesOf(string device)
            => IsCatalogued(device) ? Names[device].Keys : (IReadOnlyCollection<string>)Array.Empty<string>();
    }
}
