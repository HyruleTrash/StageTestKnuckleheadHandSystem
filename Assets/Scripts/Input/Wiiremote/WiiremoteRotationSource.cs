using System;
using UnityEngine;

namespace Input
{
    public class WiiremoteRotationSource : MonoBehaviour, IRotationSource
    {
        private WiiremoteInputDevice device;

        public Quaternion CurrentRotation => this.device.GyroRotation.ReadValue();
        public event Action<Quaternion> RotationChanged;

        private void OnEnable()
        {
            WiiremoteInputDevice.CurrentChanged += HandleDeviceChanged;
            BindDevice(WiiremoteInputDevice.Current);
        }

        private void OnDisable()
        {
            WiiremoteInputDevice.CurrentChanged -= HandleDeviceChanged;
            BindDevice(null);
        }

        private void HandleDeviceChanged(WiiremoteInputDevice newDevice) => BindDevice(newDevice);

        private void BindDevice(WiiremoteInputDevice newDevice)
        {
            if (this.device == newDevice) return;
            if (this.device != null) this.device.GyroRotationChanged -= HandleGyroRotationChanged;
            this.device = newDevice;

            if (this.device == null) return;
            this.device.GyroRotationChanged += HandleGyroRotationChanged;
        }

        private void HandleGyroRotationChanged(Quaternion _) => this.RotationChanged?.Invoke(this.CurrentRotation);
    }
}