using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Items.ItemUtil
{
    /// <summary>
    /// Makes an item move with its inventory when equipped
    /// </summary>
    public class EquipableMoveWithParent : BaseEquipable
    {
        /// <summary>
        /// Represents an offset used by EquipableMoveWithParent
        /// Unique per identifier, so that each inventory can have its own set offset/offset logic
        /// </summary>
        [Serializable]
        private class OffsetData
        {
            public string identifier;
            public bool hasFixedRotation;
            public Vector3 translationOffset;
            public Quaternion rotationOffset;

            public OffsetData(string identifier, bool hasFixedRotation, Vector3 translationOffset, Quaternion rotationOffset = default)
            {
                this.identifier = identifier;
                this.hasFixedRotation = hasFixedRotation;
                this.translationOffset = translationOffset;
                this.rotationOffset = rotationOffset == default ? Quaternion.identity : rotationOffset;
            }
        }
        
        [SerializeField]
        private List<OffsetData> offsets;
        
        private Quaternion previousRotation;
        private OffsetData currentOffset;

        private void OnValidate()
        {
            bool found = this.offsets.Any(offset => offset.identifier == "default");
            if (!found) this.offsets.Add(new OffsetData("default", true, Vector3.zero, Quaternion.identity));
        }

        private void Start()
        {
            base.OnEquipped.AddListener(OnEquipped);
            base.OnUnEquipped.AddListener(OnUnEquipped);
        }

        private new void OnEquipped()
        {
            this.previousRotation = this.transform.rotation;
            this.currentOffset = GetOffset(this.Parent.InventoryUniqueIdentifier);
        }

        private new void OnUnEquipped()
        {
            this.previousRotation = Quaternion.identity;
            this.currentOffset = null;
        }

        /// <summary>
        /// sets position to parent position + offset
        /// And applies rotation relative to parent
        /// </summary>
        protected override void WhileEquipped()
        {
            Vector3 translationOffset = this.currentOffset.translationOffset;
            Quaternion frameRotation = Quaternion.LookRotation(this.Parent.transform.forward, this.Parent.transform.up);
            Vector3 offset = new(translationOffset.x, translationOffset.y, translationOffset.z * this.Parent.ForwardNormalDirection);
            
            Vector3 rotatedOffset = frameRotation * offset;
            
            this.transform.position = rotatedOffset + this.Parent.transform.position;
            this.transform.rotation = GetInHandRotation();
        }
        
        /// <returns>Rotation wanted for current inventory</returns>
        private Quaternion GetInHandRotation()
        {
            Quaternion rotationOffset = this.currentOffset.rotationOffset;
            bool hasFixedRotation = this.currentOffset.hasFixedRotation;
            Quaternion frameRotation = Quaternion.LookRotation(this.Parent.transform.forward, this.Parent.transform.up);
            if (hasFixedRotation) return frameRotation * rotationOffset;
            return frameRotation * this.previousRotation * rotationOffset;
        }
        
        private OffsetData GetOffset(string parentInventoryUniqueIdentifier)
        {
            OffsetData result = this.offsets.FirstOrDefault(o => o.identifier == parentInventoryUniqueIdentifier);
            return result ?? this.offsets.First(o => o.identifier == "default");
        }
    }
}