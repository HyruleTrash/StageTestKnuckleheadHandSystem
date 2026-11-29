namespace Items.ItemUtil
{
    public interface IEquipable
    {
        void WhileEquipped();
        void OnEquip(EquipmentInventory parent);
        void OnUnEquip();
    }
}