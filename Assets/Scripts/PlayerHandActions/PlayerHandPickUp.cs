using System;
using Equipment.ItemUtil;
using Input;
using UnityEngine;

namespace PlayerHandActions
{
    /// <summary>
    /// Action called when the player tries to pick up an equipable
    /// </summary>
    public class PlayerHandPickUp : BasePlayerHandAction
    {
        [SerializeField] private PickupField pickupField = new(Quaternion.identity);

        /// <summary>
        /// Used for defining the bounds of pickup
        /// </summary>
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

            public void GetWorldField(Transform transform, out Vector3 worldCenter, out Vector3 scaledHalfExtents, out Quaternion worldOrientation)
            {
                worldCenter = transform.TransformPoint(this.center);
                scaledHalfExtents = Vector3.Scale(this.halfExtents, transform.lossyScale);
                worldOrientation = transform.rotation * this.orientation;
            }

            public void DrawGizmo(Vector3 worldCenter, Quaternion worldOrientation, Vector3 scaledHalfExtents)
            {
                Matrix4x4 previousMatrix = Gizmos.matrix;
                Color previousColor = Gizmos.color;
                
                Gizmos.color = new Color(0.15f, 0.85f, 0.45f, 0.9f);
                Gizmos.matrix = Matrix4x4.TRS(worldCenter, worldOrientation, Vector3.one);
                Gizmos.DrawWireCube(Vector3.zero, scaledHalfExtents * 2f);

                Gizmos.matrix = previousMatrix;
                Gizmos.color = previousColor;
            }
        }

        protected void Start()
        {
            this.consumableInputHandler.AddToOnActionTriggered(OnTryPickup);
            this.equipmentInventory?.onUnEquip.AddListener(OnUnEquip);
        }

        private void OnUnEquip() => this.enabled = true;

        /// <summary>
        /// Method triggered on player input, tries to pick up in field
        /// </summary>
        /// <param name="eventData"></param>
        /// <returns>true if input should be consumed</returns>
        private bool OnTryPickup(InputEventData eventData)
        {
            if (!this.equipmentInventory.CanEquip || !this.enabled) return false;

            this.pickupField.GetWorldField(this.transform, out Vector3 worldCenter, out Vector3 scaledHalfExtents, out Quaternion worldOrientation);
            if (!GetNearestEquipableInField(worldCenter, scaledHalfExtents, worldOrientation, out BaseEquipable closestEquipable)) return false;
            
            if (!this.equipmentInventory.Equip(closestEquipable)) return false;
            closestEquipable.LockItem();
            this.enabled = false;
            return true;
        }

        private bool GetNearestEquipableInField(Vector3 worldCenter, Vector3 scaledHalfExtents, Quaternion worldOrientation, out BaseEquipable closestEquipable)
        {
            Collider[] hits = Physics.OverlapBox(
                worldCenter,
                scaledHalfExtents,
                worldOrientation,
                this.pickupField.layerMask
            );
            
            closestEquipable = null;
            if (hits.Length == 0) return false;
            
            float closestDist = float.MaxValue;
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

            return closestEquipable;
        }

        private void OnDrawGizmosSelected()
        {
            this.pickupField.GetWorldField(this.transform, out Vector3 worldCenter, out Vector3 scaledHalfExtents, out Quaternion worldOrientation);
            this.pickupField.DrawGizmo(worldCenter, worldOrientation, scaledHalfExtents);
        }
    }
}