using System;
using Input;
using Items.ItemUtil;
using Items.ItemUtil.MetaData;
using UnityEngine;

namespace Items
{
    public class Gun : MonoBehaviour, IPlayerUsable
    {
        [SerializeField] private EquipmentInventory inventory;
        [SerializeField] private ItemMetaDataListener listener;
        
        private AmmoClip currentClip;
        private IShootStrategy[] possibleShootModes;
        private IShootStrategy currentShootMode;

        private void OnValidate() => this.listener?.SetType(ItemType.Ammo);
        private void Start() => this.listener?.AddListener(OnAmmoInserted);

        private void OnAmmoInserted(GameObject obj)
        {
            if (this.currentClip) return;
            if (!obj.TryGetComponent(out AmmoClip clip)) return;
            Debug.Log("SettingClip");
            this.currentClip = clip;
            this.inventory.Equip(clip.Equipable);
        }

        public void OnPlayerInput(PlayerInputEvent playerInputEvent)
        {
            if (!this.currentClip) return;
            Debug.Log("SHOOTING");
        }
    }
}