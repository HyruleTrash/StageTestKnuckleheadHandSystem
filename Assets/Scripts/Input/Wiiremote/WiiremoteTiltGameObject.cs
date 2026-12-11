using UnityEngine;

namespace Input
{
    /// <summary>
    /// Tilts curent gameobject, based on interpreted wii remote. (hooked in wiiremote update loop of WiiremoteInterpreter)
    /// </summary>
    public class WiiremoteTiltGameObject : MonoBehaviour
    {
        private WiiremoteInputDevice device;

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
            ApplyRemoteRotation();
        }

        private void HandleGyroRotationChanged(Quaternion _) => ApplyRemoteRotation();

        private void ApplyRemoteRotation()
        {
            if (this.device?.GyroRotation == null) return;
            this.transform.localRotation = this.device.GyroRotation.ReadValue();
        }
    }
}