using UnityEngine;

namespace Input
{
    public class WiimoteTiltTarget : MonoBehaviour
    {
        [SerializeField] private WiiMoteInterpreter interpreter;
        [SerializeField] private float smoothSpeed = 25f;

        private bool snapNextFrame = false;

        private void OnEnable()
        {
            if (this.interpreter) this.interpreter.onPoseReset.AddListener(HandlePoseReset);
        }

        private void OnDisable()
        {
            if (this.interpreter) this.interpreter.onPoseReset.RemoveListener(HandlePoseReset);
        }

        private void HandlePoseReset() => this.snapNextFrame = true;

        public void ApplyRemoteRotation()
        {
            if (!this.interpreter) return;

            if (this.snapNextFrame)
            {
                this.transform.localRotation = this.interpreter.rotation;
                this.snapNextFrame = false;
                return;
            }

            this.transform.localRotation = Quaternion.Slerp(
                this.transform.localRotation,
                this.interpreter.rotation,
                this.smoothSpeed * Time.deltaTime
            );
        }
    }
}