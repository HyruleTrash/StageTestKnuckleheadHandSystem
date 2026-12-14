using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    /// <summary>
    /// used to pass mouse input data (mouse delta and scroll wheel), as a rotation
    /// </summary>
    public class MouseRotationSource : MonoBehaviour, IRotationSource
    {
        [SerializeField] private float sensitivity = 0.2f;
        [SerializeField] private float rollSensitivity = 0.05f;

        private float yaw;
        private float pitch;
        private float roll;

        public Quaternion CurrentRotation { get; private set; } = Quaternion.identity;
        public event Action<Quaternion> RotationChanged;

        private void Update()
        {
            Mouse mouse = Mouse.current;
            if (mouse == null) return;

            Vector2 delta = mouse.delta.ReadValue();
            float scrollY = mouse.scroll.ReadValue().y;

            bool hasPointerDelta = delta.sqrMagnitude > 0.0001f;
            bool hasScrollDelta = Mathf.Abs(scrollY) > 0.0001f;

            if (!hasPointerDelta && !hasScrollDelta) return;

            if (hasPointerDelta)
            {
                this.yaw += delta.x * this.sensitivity;
                this.pitch -= delta.y * this.sensitivity;
            }

            if (hasScrollDelta) 
                this.roll += scrollY * this.rollSensitivity;

            Quaternion next = Quaternion.Euler(this.pitch, this.yaw, this.roll);
            if (Quaternion.Angle(this.CurrentRotation, next) <= 0.001f) return;

            this.CurrentRotation = next;
            this.RotationChanged?.Invoke(this.CurrentRotation);
        }
    }
}