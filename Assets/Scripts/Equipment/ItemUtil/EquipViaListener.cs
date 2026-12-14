using Equipment.ItemUtil.MetaData;
using UnityEngine;

namespace Equipment.ItemUtil
{
    /// <summary>
    /// This component subscribes to a metadata listener, and makes the equipable automatically equipped
    /// if this item isn't already equipped
    ///
    /// Used by player head for hats, but can also be used by other things that collect items
    /// </summary>
    [RequireComponent(typeof(ItemMetaDataListener), typeof(EquipmentInventory))]
    public class EquipViaListener : MonoBehaviour
    {
        [SerializeField] private ItemMetaDataListener listener;
        [SerializeField] private EquipmentInventory inventory;

        private void Start() => this.listener?.AddListener(TryEquip);

        private void TryEquip(GameObject obj)
        {
            if (!obj.TryGetComponent(out BaseEquipable equipable)) return;
            if (!equipable.CanBeEquipped) return;
            this.inventory.Equip(equipable);
        }
    }
}