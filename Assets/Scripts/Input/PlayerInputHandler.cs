using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Input
{
    /// <summary>
    /// More complex outside of editor input handler, lets multiple components subscribe to one input.
    /// Inputs can be consumed.
    /// TODO: possible expansion here where each subscriber has a different priority?
    /// </summary>
    [RequireComponent(typeof(EquipmentInventory))]
    public class PlayerInputHandler : MonoBehaviour
    {
        [SerializeField] private InputActionReference actionReference;
        private List<Func<bool>> onActionTriggered = new();
        
        protected virtual void Start()
        {
            if (!this.actionReference || this.actionReference.action == null) return;
            this.actionReference.action.Enable();
            this.actionReference.action.performed += HandleAction;
        }
        
        protected virtual void OnDestroy()
        {
            if (!this.actionReference || this.actionReference.action == null) return;
            
            this.actionReference.action.performed -= HandleAction;
            this.actionReference.action.Disable();
        }
        
        private void HandleAction(InputAction.CallbackContext context)
        {
            if (!this.isActiveAndEnabled) return;
            foreach (Func<bool> action in this.onActionTriggered)
            {
                if (action.Invoke()) break;
            }
        }
        
        /// <param name="action">function must return a bool, when true it means the input was captured</param>
        public void AddToOnActionTriggered(Func<bool> action) => this.onActionTriggered.Add(action);
    }
}