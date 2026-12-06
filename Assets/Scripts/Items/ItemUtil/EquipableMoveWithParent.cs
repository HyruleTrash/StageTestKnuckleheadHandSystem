using System;
using UnityEngine;

namespace Items.ItemUtil
{
    /// <summary>
    /// Makes an item move with its inventory when equipped
    /// </summary>
    public class EquipableMoveWithParent : BaseEquipable
    {
        [SerializeField]
        private bool hasFixedRotation;
        [SerializeField]
        private Quaternion rotationOffset = Quaternion.identity;
        [SerializeField]
        protected Vector3 translationOffset;
        
        private Quaternion previousRotation;

        private void Start()
        {
            this.OnEquipped.AddListener(SetPreviousRotation);
            this.OnUnEquipped.AddListener(ResetRotation);
        }

        private void SetPreviousRotation() => this.previousRotation = this.transform.rotation;
        private void ResetRotation() => this.previousRotation = Quaternion.identity;

        /// <summary>
        /// sets position to parent position + offset
        /// And applies rotation relative to parent
        /// </summary>
        protected override void WhileEquipped()
        {
            Quaternion frameRotation = Quaternion.LookRotation(this.Parent.transform.forward, this.Parent.transform.up);
            Vector3 offset = new(this.translationOffset.x, this.translationOffset.y, this.translationOffset.z * this.Parent.PalmNormalDirection);
            
            Vector3 rotatedOffset = frameRotation * offset;
            
            this.transform.position = rotatedOffset + this.Parent.transform.position;
            this.transform.rotation = GetInHandRotation();
        }
        
        private Quaternion GetInHandRotation()
        {
            Quaternion frameRotation = Quaternion.LookRotation(this.Parent.transform.forward, this.Parent.transform.up);
            if (this.hasFixedRotation) return frameRotation * this.rotationOffset;
            return frameRotation * this.previousRotation * this.rotationOffset;
        }
    }
}