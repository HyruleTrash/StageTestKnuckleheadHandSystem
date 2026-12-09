using Input;
using UnityEngine;
using UnityEngine.Events;

namespace Items.ItemUtil
{
    /// <summary>
    /// Inherited class with basic reused functionality for when this item is equipped
    /// </summary>
    public abstract class BaseEquipable : MonoBehaviour
    {
        [SerializeField, Tooltip("Not required")] private ColliderController colliderController;
        public ColliderController ColliderController => this.colliderController;
        
        [SerializeField, Tooltip("Not required")] private Rigidbody rb;
        public Rigidbody Rigidbody => this.rb;
        
        [SerializeField, Tooltip("Not required")] private Component playerUsable;
        public PlayerUsable PlayerUsable => this.playerUsable is PlayerUsable usable ? usable : null;
        
        [SerializeField]
        private bool isLocked;
        
        protected EquipmentInventory Parent { get; private set; }
        public bool IsLocked => this.isLocked;
        public bool HasParent => this.Parent != null;
        public bool CanBeEquipped => !this.IsLocked || !this.HasParent;

        protected virtual void OnValidate() => CheckPlayerUsableValid();

        private void CheckPlayerUsableValid()
        {
            if (Application.isPlaying || !this.playerUsable) return;
            if (this.playerUsable is not ItemUtil.PlayerUsable) this.playerUsable = null;
        }

        private void Update()
        {
            if (!this.Parent) return;
            WhileEquipped();
        }

        protected abstract void WhileEquipped();
        
        public virtual void OnEquip(EquipmentInventory parent) => this.Parent = parent;
        public virtual void OnUnEquip() => this.Parent = null;

        public void DoUnEquip()
        {
            if (!this.Parent) return;
            this.Parent.UnEquip();
        }
        
        public void LockItem() => this.isLocked = true;
        public void UnlockItem() => this.isLocked = false;
    }
}