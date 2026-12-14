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
        public PlayerUsable PlayerUsable => this.playerUsable as PlayerUsable;
        
        [SerializeField]
        private bool isLockedToParent;
        
        protected EquipmentInventory Parent { get; private set; }
        public bool IsLockedToParent => this.isLockedToParent;
        public bool HasParent => this.Parent;
        public bool CanBeEquipped => !this.IsLockedToParent || !this.HasParent;

        protected virtual void OnValidate() => CheckPlayerUsableValid();

        private void CheckPlayerUsableValid()
        {
            if (Application.isPlaying || !this.playerUsable) return;
            if (this.playerUsable is not ItemUtil.PlayerUsable) this.playerUsable = null;
        }

        protected virtual void Update()
        {
            if (!this.Parent) return;
            WhileEquipped();
        }

        public virtual bool Equip(EquipmentInventory parent) => this.Parent = parent;
        public virtual void UnEquip() => this.Parent = null;
        protected virtual void WhileEquipped() {}

        public void MakeParentUnEquip()
        {
            if (!this.Parent) return;
            this.Parent.UnEquip();
        }
        
        public void LockItem()
        {
            if (!this.Parent) return;
            this.isLockedToParent = true;
        }

        public void UnlockItem() => this.isLockedToParent = false;
    }
}