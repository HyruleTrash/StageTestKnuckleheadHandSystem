using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Input
{
    /// <summary>
    /// A simple util script that lets you easily connect an input action to another component
    /// </summary>
    public class InputActionToUnityEvent : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionReference actionReference;
        [SerializeField] private bool triggerOnPerformed = true;

        [Header("Output"), Space]
        [SerializeField] protected UnityEvent onActionTriggered;

        private void OnEnable()
        {
            if (!this.actionReference || this.actionReference.action == null) return;
            this.actionReference.action.Enable();

            if (this.triggerOnPerformed)
                this.actionReference.action.performed += HandleAction;
            else
                this.actionReference.action.started += HandleAction;
        }

        private void OnDisable()
        {
            if (!this.actionReference || this.actionReference.action == null) return;

            if (this.triggerOnPerformed)
                this.actionReference.action.performed -= HandleAction;
            else
                this.actionReference.action.started -= HandleAction;

            this.actionReference.action.Disable();
        }

        private void HandleAction(InputAction.CallbackContext context) => this.onActionTriggered?.Invoke();
    }
}