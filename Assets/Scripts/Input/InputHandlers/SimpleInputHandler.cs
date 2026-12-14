using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Input
{
    /// <summary>
    /// A simple util script that lets you easily connect an input action to another component
    /// </summary>
    public class SimpleInputHandler : BaseInputHandler, IOnInputTriggered
    {
        [SerializeField] private bool triggerOnPerformed = true;

        [Header("Output"), Space]
        [SerializeField] protected UnityEvent<InputEventData> onInputTriggered;
        public UnityEvent<InputEventData> OnInputTriggered 
        { get => this.onInputTriggered; set => this.onInputTriggered = value; }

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

        private void HandleAction(InputAction.CallbackContext context)
        {
            if (!this.ShouldTrigger) return;
            this.onInputTriggered?.Invoke(new InputEventData
            {
                inputType = InputType.Pressed,
                inputName = this.actionReference.action.name,
                inputStartTime = Time.time,
            });
        }
    }
}