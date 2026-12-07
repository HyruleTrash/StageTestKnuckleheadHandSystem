using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Input
{
    /// <summary>
    /// A simple util script that lets you easily connect a held input action to another component
    /// </summary>
    public class SimpleInputHeldHandler : BaseInputHandler
    {
        [Header("Output"), Space]
        [SerializeField] protected UnityEvent<InputEventData> onActionTriggered;

        private float startHeldTime;

        private void Update()
        {
            if (!this.actionReference.action.IsPressed())
            {
                this.startHeldTime = 0;
                return;
            }
            
            if (this.startHeldTime == 0) this.startHeldTime = Time.time;
            
            this.onActionTriggered?.Invoke(new InputEventData
            {
                inputName = this.actionReference.action.name,
                inputStartTime = this.startHeldTime,
            });
        }
    }
}