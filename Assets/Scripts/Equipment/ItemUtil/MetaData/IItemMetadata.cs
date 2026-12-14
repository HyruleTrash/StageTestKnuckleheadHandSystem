using UnityEngine;

namespace Equipment.ItemUtil.MetaData
{
    /// <summary>
    /// Used as base,and as something to inherit
    /// Represents an item's properties
    /// </summary>
    public class ItemMetadata : MonoBehaviour
    {
        public string itemName;
        public ItemType type;
    }
}