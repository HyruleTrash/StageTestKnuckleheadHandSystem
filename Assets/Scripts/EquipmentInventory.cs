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
    private enum PalmDirection
    {
        Positive,
        Negative
    }
    [SerializeField] private PalmDirection palmNormalDirection;
    public int PalmNormalDirection => (this.palmNormalDirection == PalmDirection.Positive ? 1 : -1);
    
    public string InventoryUniqueIdentifier => this.inventoryUniqueIdentifier;
    [SerializeField] private string inventoryUniqueIdentifier;

    [SerializeField]
    private Component currentEquip;
    private BaseEquipable currentEquipAsIBaseEquipable;
    public BaseEquipable CurrentEquip => this.currentEquipAsIBaseEquipable;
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
        this.onUnEquip.Invoke();
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(this.transform.position, this.transform.position + this.transform.forward);
    }
}