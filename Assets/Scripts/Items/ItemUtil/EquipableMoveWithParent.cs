using UnityEngine;

namespace Items.ItemUtil
{
    public class EquipableMoveWithParent : BaseEquipable
    {
        [SerializeField]
        protected Vector3 offset;
        
        // sets position to parent.position + offset
        protected override void WhileEquipped()
        {
            Vector3 forward = this.Parent.DirectionNormal;
            Quaternion frameRotation = Quaternion.LookRotation(forward, Vector3.up);

            Vector3 rotatedOffset = frameRotation * this.offset;
            
            this.transform.position = rotatedOffset + this.Parent.transform.position;
        }
    }
}