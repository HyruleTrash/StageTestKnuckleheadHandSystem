using UnityEngine;
using UnityEngine.Events;

namespace Input
{
    /// <summary>
    /// A simple util script that lets you easily connect a held input action to another component
    /// </summary>
    public class SimpleInputHeldHandler : BaseInputHandler, IOnInputTriggered
    {
        [Header("Output"), Space]
        [SerializeField] protected UnityEvent<InputEventData> onInputTriggered;
        public UnityEvent<InputEventData> OnInputTriggered 
        { get => this.onInputTriggered; set => this.onInputTriggered = value; }

        private float startHeldTime;

        private void Update()
        {
            if (!this.ShouldTrigger) return;
            if (!this.actionReference.action.IsPressed())
            {
                this.startHeldTime = 0;
                return;
            }
            
            if (this.startHeldTime == 0) this.startHeldTime = Time.time;
            
            this.onInputTriggered?.Invoke(new InputEventData
            {
                inputType = InputType.Held,
                inputName = this.actionReference.action.name,
                inputStartTime = this.startHeldTime,
            });
        }

    }
}