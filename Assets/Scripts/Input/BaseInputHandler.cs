using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    public abstract class BaseInputHandler : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] protected InputActionReference actionReference;
        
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