using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    /// <summary>
    /// More complex outside of editor input handler, lets multiple components subscribe to one input.
    /// Inputs can be consumed.
    /// TODO: possible expansion here where each subscriber has a different priority?
    /// </summary>
    public class ConsumableInputHandler : BaseInputHandler
    {
        private readonly List<Func<InputEventData, bool>> onActionTriggered = new();
        
        protected override void Start()
        {
            base.Start();
            if (!this.actionReference || this.actionReference.action == null) return;
            this.actionReference.action.performed += HandleAction;
        }
        
        protected override void OnDestroy()
        {
            if (!this.actionReference || this.actionReference.action == null) return;
            this.actionReference.action.performed -= HandleAction;
            base.OnDestroy();
        }
        
        private void HandleAction(InputAction.CallbackContext context)
        {
            if (!this.ShouldTrigger) return;
            foreach (Func<InputEventData, bool> action in this.onActionTriggered)
            {
                bool? result = action?.Invoke(new InputEventData
                {
                    inputName = this.actionReference.action.name,
                    inputStartTime = Time.time,
                });
                if (result != null && result.Value) break;
            }
        }
        
        /// <param name="action">function must return a bool, when true it means the input was captured</param>
        public void AddToOnActionTriggered(Func<InputEventData, bool> action) => this.onActionTriggered.Add(action);
    }
}