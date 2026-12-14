using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    /// <summary>
    /// Base input handler, so that components can use an abstract reference to connect to a player input
    /// As well as to avoid code duplication
    /// </summary>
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