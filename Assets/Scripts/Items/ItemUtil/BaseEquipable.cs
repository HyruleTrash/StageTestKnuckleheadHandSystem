using System;
using UnityEngine;
using UnityEngine.Events;

namespace Items.ItemUtil
{
    /// <summary>
    /// Inherited class with basic reused functionality for when this item is equipped
    /// </summary>
    public abstract class BaseEquipable : MonoBehaviour
    {
        [SerializeField, Tooltip("Not required")]
        private ColliderController colliderController;
        public ColliderController ColliderController => this.colliderController;
        [SerializeField, Tooltip("Not required")]
        private Rigidbody rb;
        public Rigidbody Rigidbody => this.rb;
        
        [Header("Events"), SerializeField]
        protected UnityEvent OnEquipped = new();
        [SerializeField]
        protected UnityEvent OnUnEquipped = new();
        
        protected EquipmentInventory Parent { get; private set; }
        public bool CanEquip => this.Parent == null;

        private void Update()
        {
            if (!this.Parent) return;
            WhileEquipped();
        }

        protected abstract void WhileEquipped();
        public virtual void OnEquip(EquipmentInventory parent)
        {
            this.Parent = parent;
            this.OnEquipped.Invoke();
        }

        public virtual void OnUnEquip()
        {
            this.Parent = null;
            this.OnUnEquipped.Invoke();
        }

        public void DoUnEquip()
        {
            if (!this.Parent) return;
            this.Parent.UnEquip();
        }
    }
}