using System.Collections;
using Equipment.ItemUtil;
using UnityEngine;
using UnityEngine.Events;

namespace Equipment
{
    /// <summary>
    /// An inventory consisting of a single slot.
    /// It's where BaseEquipable (s) can be stored
    /// </summary>
    public class EquipmentInventory : MonoBehaviour
    {
        public string InventoryUniqueIdentifier => this.inventoryUniqueIdentifier;
        [SerializeField] private string inventoryUniqueIdentifier;
    
        public BaseEquipable CurrentEquip { get; private set; }
        [SerializeField] private Component currentEquip;
    
        public bool CanEquip
        {
            get
            {
                Debug.Log(this.currentEquip);
                return this.currentEquip == null;
            }
        }

        [Header("Component references")]
        [SerializeField, Tooltip("Not required")] private VelocityTracker velocityTracker;
        [SubHeader("Collider logic")] 
        [SerializeField, Tooltip("Not required")] private ColliderController colliderController;
        [SerializeField] private float enableAfterSeconds = 1f;

        [Space, Header("Events")]
        public UnityEvent onEquip = new();
        public UnityEvent onUnEquip = new();

        /// <summary>
        /// Makes the inventory equip the desired item
        /// </summary>
        /// <param name="newEquip">Component as Equipable</param>
        public bool Equip(Component newEquip)
        {
            if (this.currentEquip == newEquip) return false;
            if (newEquip is not BaseEquipable newEquipAsBaseEquipable) return false;
            if (!newEquipAsBaseEquipable.Equip(this)) return false;
            this.currentEquip = newEquip;
            this.CurrentEquip = newEquipAsBaseEquipable;

            if (this.colliderController && newEquipAsBaseEquipable.ColliderController) 
                newEquipAsBaseEquipable.ColliderController.Ignore(this.inventoryUniqueIdentifier, this.colliderController.Colliders);
        
            if (this.CurrentEquip.Rigidbody)
                this.CurrentEquip.Rigidbody.isKinematic = true;
        
            this.onEquip.Invoke();
            return true;
        }
    
        /// <summary>
        /// Makes the inventory unequip the current item
        /// </summary>
        public void UnEquip()
        {
            if (!this.currentEquip) return;
        
            this.CurrentEquip.UnEquip();
            this.onUnEquip.Invoke();
        
            if (this.CurrentEquip.Rigidbody)
            {
                this.CurrentEquip.Rigidbody.isKinematic = false;
                if (this.velocityTracker) 
                    this.CurrentEquip.Rigidbody.linearVelocity = this.velocityTracker.Velocity;
            }

            if (this.colliderController && this.CurrentEquip.ColliderController)
                StartCoroutine(UnsetCollidersEquipment(this.CurrentEquip, this.colliderController, this.enableAfterSeconds));
        
            this.currentEquip = null;
            this.CurrentEquip = null;
        }

        private IEnumerator UnsetCollidersEquipment(BaseEquipable equip, ColliderController colliderCtrl, float delay)
        {
            yield return new WaitForSeconds(delay);

            if (!equip || !equip.ColliderController || !colliderCtrl) yield break;
            equip.ColliderController.UnIgnore(this.inventoryUniqueIdentifier);
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(this.transform.position, this.transform.position + this.transform.forward);
        }
    }
}