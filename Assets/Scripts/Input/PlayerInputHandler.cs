using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Input
{
    [RequireComponent(typeof(EquipmentInventory))]
    public abstract class PlayerInputHandler : MonoBehaviour
    {
        public EquipmentInventory equipmentInventory;
        [Header("Input")]
        [SerializeField] private InputActionReference actionReference;
        protected readonly UnityEvent onActionTriggered = new();
        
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
            this.onActionTriggered?.Invoke();
        }
    }
}