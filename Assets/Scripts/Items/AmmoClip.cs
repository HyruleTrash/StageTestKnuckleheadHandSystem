using Items.ItemUtil;
using Items.ItemUtil.MetaData;

namespace Items
{
    public class AmmoClip : EquipableMoveWithParent, IItemMetadata
    {
        public string ItemName { get; set; }
        public ItemType Type { get; set; }

        public int maxAmmo;
        public int currentAmmo;
    }
}