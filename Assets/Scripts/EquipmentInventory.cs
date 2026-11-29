using System;
using Items.ItemUtil;

public class EquipmentInventory
{
    public string InventoryUnieqeIdentifier;
    public IEquipable currentEquip;
    public Action OnEquip;
    public Action OnUnEquip;
    public virtual void Equip(IEquipable newEquip)
    {
        throw new System.NotImplementedException();
    }
    public virtual void UnEquip()
    {
        throw new System.NotImplementedException();
    }
}