using Items.ItemUtil;
using Items.ItemUtil.MetaData;

namespace Items
{
    public class Hat : EquipableMoveWithParent, IItemMetadata
    {
        public string ItemName { get; set; }
        public ItemType Type { get; set; }
    }
}