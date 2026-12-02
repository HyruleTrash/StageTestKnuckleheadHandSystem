using System;
using UnityEngine;
using UnityEngine.Events;

namespace Items.ItemUtil
{
    public abstract class BaseEquipable : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent OnEquipped = new();
        [SerializeField]
        private UnityEvent OnUnEquipped = new();
        
        protected EquipmentInventory Parent { get; private set; }

        private void Update()
        {
            if (this.Parent) WhileEquipped();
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
    }
}