using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    public abstract class BaseInputHandler : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] protected InputActionReference actionReference;

        [SerializeField] private bool shouldTrigger = true;
        protected bool ShouldTrigger => this.shouldTrigger;
        public string ActionName => this.actionReference.name;
        
        public void EnableHandler() => this.shouldTrigger = true;
        public void DisableHandler() => this.shouldTrigger = false;
        
        protected virtual void Start()
        {
            if (!this.actionReference || this.actionReference.action == null) return;
            this.actionReference.action.Enable();
        }

        protected virtual void OnDestroy()
        {
            if (!this.actionReference || this.actionReference.action == null) return;
            this.actionReference.action.Disable();
        }
    }
}