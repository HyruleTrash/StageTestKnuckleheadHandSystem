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
        private Quaternion previousParentRotation;

        private void Start()
        {
            this.OnEquipped.AddListener(SetPreviousRotation);
            this.OnUnEquipped.AddListener(ResetRotation);
        }

        private void SetPreviousRotation() => this.previousRotation = this.transform.rotation;

        private void ResetRotation()
        {
            this.transform.rotation = GetInHandRotation();
            this.previousRotation = Quaternion.identity;
            this.previousParentRotation = Quaternion.identity;
        }
        
        /// <summary>
        /// sets position to parent position + offset
        /// And applies rotation relative to parent
        /// </summary>
        protected override void WhileEquipped()
        {
            Vector3 forward = this.Parent.DirectionNormal;
            Quaternion frameRotation = Quaternion.LookRotation(forward, Vector3.up);

            Vector3 rotatedOffset = frameRotation * this.translationOffset;
            
            this.transform.position = rotatedOffset + this.Parent.transform.position;
            this.previousParentRotation = this.Parent.transform.rotation;
            this.transform.rotation = GetInHandRotation();
        }
        
        private Quaternion GetInHandRotation()
        {
            if (this.hasFixedRotation) return this.previousParentRotation * this.rotationOffset;
            return this.previousRotation * this.previousParentRotation * this.rotationOffset;
        }
    }
}