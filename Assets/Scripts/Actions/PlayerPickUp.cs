using System;
using Input;
using Items.ItemUtil;
using UnityEngine;

namespace Actions
{
    /// <summary>
    /// Action called when the player tries to pick up an equipable
    /// </summary>
    public class PlayerPickUp : BasePlayerAction
    {
        [SerializeField] private PickupField pickupField = new(Quaternion.identity);

        [Serializable]
        private struct PickupField
        {
            [SerializeField] public Vector3 center;
            [SerializeField] public Vector3 halfExtents;
            [SerializeField] public Quaternion orientation;
            [SerializeField] public LayerMask layerMask;

            public PickupField(Quaternion orientation = default)
            {
                this.orientation = orientation == default ? Quaternion.identity : orientation;
                this.center = default;
                this.halfExtents = default;
                this.layerMask = default;
            }
        }
        
        private void OnValidate()
        {
            if (Application.isPlaying) return;
            Quaternion q = this.pickupField.orientation;
            float sqrMag = q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w;
            this.pickupField.orientation = sqrMag < 1e-6f ? Quaternion.identity : q.normalized;
        }

        protected void Start()
        {
            this.consumableInputHandler.AddToOnActionTriggered(OnTryPickup);
            this.equipmentInventory?.onUnEquip.AddListener(OnUnEquip);
        }

        private void OnUnEquip() => this.enabled = true;

        private bool OnTryPickup(InputEventData eventData)
        {
            if (!this.equipmentInventory.CanEquip || !this.enabled) return false;
            
            Vector3 worldCenter = this.transform.TransformPoint(this.pickupField.center);
            Vector3 scaledHalfExtents = Vector3.Scale(this.pickupField.halfExtents, this.transform.lossyScale);
            Quaternion worldOrientation = this.transform.rotation * this.pickupField.orientation;

            Collider[] hits = Physics.OverlapBox(
                worldCenter,
                scaledHalfExtents,
                worldOrientation,
                this.pickupField.layerMask
            );
            
            if (hits.Length == 0) return false;
            
            float closestDist = float.MaxValue;
            BaseEquipable closestEquipable = null;
            foreach (Collider hit in hits)
            {
                if (!hit.TryGetComponent(out BaseEquipable equipable))
                {
                    equipable = hit.GetComponentInParent<BaseEquipable>();
                    if (!equipable || !equipable.CanBeEquipped) continue;
                }

                if (equipable.HasParent) equipable.MakeParentUnEquip();
                float newDist = Vector3.Distance(equipable.transform.position, this.transform.position);
                if (newDist >= closestDist) continue;
                closestDist = newDist;
                closestEquipable = equipable;
            }
            
            if (!closestEquipable) return false;
            if (!this.equipmentInventory.Equip(closestEquipable)) return false;
            closestEquipable.LockItem();
            this.enabled = false;
            return true;
        }
        
        private void OnDrawGizmosSelected()
        {
            Vector3 worldStartCenter = this.transform.TransformPoint(this.pickupField.center);
            Vector3 scaledHalfExtents = Vector3.Scale(this.pickupField.halfExtents, this.transform.lossyScale);
            Quaternion worldOrientation = this.transform.rotation * this.pickupField.orientation;

            Matrix4x4 previousMatrix = Gizmos.matrix;
            Color previousColor = Gizmos.color;

            // Draw start box
            Gizmos.color = new Color(0.15f, 0.85f, 0.45f, 0.9f);
            Gizmos.matrix = Matrix4x4.TRS(worldStartCenter, worldOrientation, Vector3.one);
            Gizmos.DrawWireCube(Vector3.zero, scaledHalfExtents * 2f);

            Gizmos.matrix = previousMatrix;
            Gizmos.color = previousColor;
        }
    }
}