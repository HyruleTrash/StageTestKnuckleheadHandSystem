using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;

namespace Input
{
    [StructLayout(LayoutKind.Sequential)]
    public struct WiiremoteState : IInputStateTypeInfo
    {
        public FourCC format => new('W', 'I', 'I', 'M');

        [InputControl(name = "dpad", layout = "Dpad", usage = "Dpad")]
        [InputControl(name = "dpad/up", layout = "Button", bit = 0)]
        [InputControl(name = "dpad/down", layout = "Button", bit = 1)]
        [InputControl(name = "dpad/left", layout = "Button", bit = 2)]
        [InputControl(name = "dpad/right", layout = "Button", bit = 3)]

        [InputControl(name = "buttonSouth", layout = "Button", bit = 4, displayName = "A")]
        [InputControl(name = "trigger", layout = "Button", bit = 5, displayName = "B")]
        [InputControl(name = "select", layout = "Button", bit = 6, displayName = "Minus")]
        [InputControl(name = "home", layout = "Button", bit = 7, displayName = "Home")]
        [InputControl(name = "start", layout = "Button", bit = 8, displayName = "Plus")]
        [InputControl(name = "buttonWest", layout = "Button", bit = 9, displayName = "One")]
        [InputControl(name = "buttonNorth", layout = "Button", bit = 10, displayName = "Two")]
        public uint buttons;

        [InputControl(name = "gyroRotation", layout = "Quaternion", displayName = "GyroRotation")]
        public Quaternion gyroRotation;
    }
}