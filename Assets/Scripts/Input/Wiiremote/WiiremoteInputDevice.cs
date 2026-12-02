using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;

namespace Input
{
#if UNITY_EDITOR
    [UnityEditor.InitializeOnLoad]
#endif
    [InputControlLayout(stateType = typeof(WiiremoteState), displayName = "Wiimote")]
    public class WiiremoteInputDevice : InputDevice
    {
        public static WiiremoteInputDevice Current { get; private set; }
        public static event Action<WiiremoteInputDevice> CurrentChanged;
        
        public event Action<Quaternion> GyroRotationChanged;
        
        public DpadControl Dpad { get; private set; }
        public ButtonControl ButtonSouth { get; private set; }
        public ButtonControl Trigger { get; private set; }
        public ButtonControl Select { get; private set; }
        public ButtonControl Home { get; private set; }
        public ButtonControl Start { get; private set; }
        public ButtonControl ButtonWest { get; private set; }
        public ButtonControl ButtonNorth { get; private set; }
        public QuaternionControl GyroRotation { get; private set; }

        private uint currentButtonMask;
        private Quaternion currentGyroRotation = Quaternion.identity;

        static WiiremoteInputDevice() => InputSystem.RegisterLayout<WiiremoteInputDevice>();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void InitializeInPlayer() => InputSystem.RegisterLayout<WiiremoteInputDevice>();

        protected override void FinishSetup()
        {
            base.FinishSetup();
            this.Dpad = GetChildControl<DpadControl>("dpad");
            this.ButtonSouth = GetChildControl<ButtonControl>("buttonSouth");
            this.Trigger = GetChildControl<ButtonControl>("trigger");
            this.Select = GetChildControl<ButtonControl>("select");
            this.Home = GetChildControl<ButtonControl>("home");
            this.Start = GetChildControl<ButtonControl>("start");
            this.ButtonWest = GetChildControl<ButtonControl>("buttonWest");
            this.ButtonNorth = GetChildControl<ButtonControl>("buttonNorth");
            this.GyroRotation = GetChildControl<QuaternionControl>("gyroRotation");
        }

        public override void MakeCurrent()
        {
            base.MakeCurrent();
            Current = this;
            CurrentChanged?.Invoke(this);
        }

        protected override void OnRemoved()
        {
            base.OnRemoved();
            if (Current != this) return;

            Current = null;
            CurrentChanged?.Invoke(null);
        }

        public void SetButtonState(
            bool up, bool down, bool left, bool right,
            bool a, bool b, bool minus, bool home, bool plus, bool one, bool two)
        {
            uint mask = 0;

            if (up)    mask |= 1u << 0;
            if (down)  mask |= 1u << 1;
            if (left)  mask |= 1u << 2;
            if (right) mask |= 1u << 3;
            if (a)     mask |= 1u << 4;
            if (b)     mask |= 1u << 5;
            if (minus) mask |= 1u << 6;
            if (home)  mask |= 1u << 7;
            if (plus)  mask |= 1u << 8;
            if (one)   mask |= 1u << 9;
            if (two)   mask |= 1u << 10;

            this.currentButtonMask = mask;
            SubmitState();
        }

        public void SetGyroRotationState(Quaternion rotation, float angleThreshold = 0.001f)
        {
            if (Quaternion.Angle(this.currentGyroRotation, rotation) <= angleThreshold)
                return;
            
            this.currentGyroRotation = rotation;
            SubmitState();
            this.GyroRotationChanged?.Invoke(rotation);
        }

        private void SubmitState()
        {
            InputSystem.QueueStateEvent(this, new WiiremoteState
            {
                buttons = this.currentButtonMask,
                gyroRotation = this.currentGyroRotation
            });
        }
    }
}