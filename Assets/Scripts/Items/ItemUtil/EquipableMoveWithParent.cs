using UnityEngine;

namespace Items.ItemUtil
{
    public abstract class EquipableMoveWithParent : IEquipable
    {
        public Vector3 offset;
        public virtual void WhileEquipped()
        {
            // sets position to parent.position + offset
            throw new System.NotImplementedException();
        }
    
        public virtual void OnEquip(EquipmentInventory parent)
        {
            throw new System.NotImplementedException();
        }
    
        public virtual void OnUnEquip()
        {
            throw new System.NotImplementedException();
        }
    }
}