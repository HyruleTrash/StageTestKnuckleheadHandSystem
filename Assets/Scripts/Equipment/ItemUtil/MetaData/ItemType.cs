using System;

namespace Equipment.ItemUtil.MetaData
{
    /// <summary>
    /// Represents different item types, so that inventories can discriminate
    /// </summary>
    [Serializable]
    public enum ItemType
    {
        None,
        Ammo,
        Hat
    }
}