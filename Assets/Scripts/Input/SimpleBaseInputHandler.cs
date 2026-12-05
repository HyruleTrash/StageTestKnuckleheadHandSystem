using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Input
{
    /// <summary>
    /// A simple util script that lets you easily connect an input action to another component
    /// </summary>
    public class SimpleBaseInputHandler : BaseInputHandler
    {
        [SerializeField] private bool triggerOnPerformed = true;

        [Header("Output"), Space]
        [SerializeField] protected UnityEvent onActionTriggered;

        protected override void Start()
        {
            base.Start();

            if (!this.actionReference || this.actionReference.action == null) return;
            
            if (this.triggerOnPerformed)
                this.actionReference.action.performed += HandleAction;
            else
                this.actionReference.action.started += HandleAction;
        }

        protected override void OnDestroy()
        {
            if (!this.actionReference || this.actionReference.action == null) return;

            if (this.triggerOnPerformed)
                this.actionReference.action.performed -= HandleAction;
            else
                this.actionReference.action.started -= HandleAction;
            
            base.OnDestroy();
        }

        private void HandleAction(InputAction.CallbackContext context) => this.onActionTriggered?.Invoke();
    }
}