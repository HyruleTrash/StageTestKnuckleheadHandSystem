using System;
using System.Collections;
using Items.ItemUtil;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// An inventory consisting of a single slot.
/// Where Equipables can be stored
/// </summary>
public class EquipmentInventory : MonoBehaviour
{
    public string InventoryUniqueIdentifier => this.inventoryUniqueIdentifier;
    [SerializeField] private string inventoryUniqueIdentifier;
    
    public BaseEquipable CurrentEquip { get; private set; }
    [SerializeField] private Component currentEquip;
    
    public bool CanEquip => this.currentEquip == null;
    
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
    public void Equip(Component newEquip)
    {
        if (this.currentEquip == newEquip) return;
        if (newEquip is not BaseEquipable newEquipAsBaseEquipable) return;
        this.currentEquip = newEquip;
        this.CurrentEquip = newEquipAsBaseEquipable;

        if (this.colliderController && newEquipAsBaseEquipable.ColliderController) 
            newEquipAsBaseEquipable.ColliderController.Ignore(this.inventoryUniqueIdentifier, this.colliderController.Colliders);
        
        if (this.CurrentEquip.Rigidbody)
            this.CurrentEquip.Rigidbody.isKinematic = true;
        
        newEquipAsBaseEquipable.OnEquip(this);
        this.onEquip.Invoke();
    }
    
    /// <summary>
    /// Makes the inventory unequip the current item
    /// </summary>
    public void UnEquip()
    {
        if (!this.currentEquip)  return;
        
        if (this.CurrentEquip.Rigidbody)
        {
            this.CurrentEquip.Rigidbody.isKinematic = false;
            if (this.velocityTracker)
            {
                Debug.Log(this.velocityTracker.Velocity);
                this.CurrentEquip.Rigidbody.AddForce(this.velocityTracker.Velocity, ForceMode.Impulse);
            }
        }

        if (this.colliderController && this.CurrentEquip.ColliderController)
            StartCoroutine(UnsetCollidersEquipment(this.CurrentEquip, this.colliderController, this.enableAfterSeconds));
        
        this.CurrentEquip.OnUnEquip();
        
        this.currentEquip = null;
        this.CurrentEquip = null;
        
        this.onUnEquip.Invoke();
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