using System;
using Items.ItemUtil;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// An inventory consisting of a single slot.
/// Where Equipables can be stored
/// </summary>
public class EquipmentInventory : MonoBehaviour
{
    [Serializable]
    private enum ForwardDirection
    {
        Positive,
        Negative
    }
    
    [SerializeField] private ColliderController colliderController;
    
    public int ForwardNormalDirection => (this.forwardNormalDirection == ForwardDirection.Positive ? 1 : -1);
    [Space, SerializeField] private ForwardDirection forwardNormalDirection;
    
    public string InventoryUniqueIdentifier => this.inventoryUniqueIdentifier;
    [SerializeField] private string inventoryUniqueIdentifier;

    [SerializeField] private Component currentEquip;
    public BaseEquipable CurrentEquip => this.currentEquipAsIBaseEquipable;
    private BaseEquipable currentEquipAsIBaseEquipable;
    private ColliderController currentEquipColliderController;
    
    public bool CanEquip => this.currentEquip == null;

    [Space]
    public UnityEvent onEquip = new();
    public UnityEvent onUnEquip = new();

    /// <summary>
    /// Makes the inventory equip the desired item
    /// </summary>
    /// <param name="newEquip">Component as Equipable</param>
    public void Equip(Component newEquip)
    {
        if (this.currentEquip == newEquip) return;
        if (newEquip is not BaseEquipable newEquipAsIEquipable) return;
        this.currentEquip = newEquip;
        this.currentEquipAsIBaseEquipable = newEquipAsIEquipable;

        if (this.colliderController && newEquip.gameObject.TryGetComponent(out ColliderController otherColliderController))
        {
            this.currentEquipColliderController = otherColliderController;
            otherColliderController.Ignore(this.inventoryUniqueIdentifier, this.colliderController.Colliders);
        }
        
        newEquipAsIEquipable.OnEquip(this);
        this.onEquip.Invoke();
    }
    
    /// <summary>
    /// Makes the inventory unequip the current item
    /// </summary>
    public void UnEquip()
    {
        if (!this.currentEquip)  return;
        this.currentEquipAsIBaseEquipable.OnUnEquip();
        
        this.currentEquip = null;
        this.currentEquipAsIBaseEquipable = null;
        
        if (this.currentEquipColliderController)
        {
            this.currentEquipColliderController.UnIgnore(this.inventoryUniqueIdentifier);
            this.currentEquipColliderController = null;
        }
        
        this.onUnEquip.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(this.transform.position, this.transform.position + this.transform.forward);
    }
}