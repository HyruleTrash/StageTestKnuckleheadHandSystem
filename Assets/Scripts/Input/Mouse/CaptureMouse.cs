using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    /// <summary>
    /// Util component for locking the mouse to the application
    /// </summary>
    public class CaptureMouse : MonoBehaviour
    {
        private void Start() => Capture();
        private void OnEnable() => Capture();
        private void OnDisable() => Release();

        private static void Capture()
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        private static void Release()
        {
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
        }
    }
}