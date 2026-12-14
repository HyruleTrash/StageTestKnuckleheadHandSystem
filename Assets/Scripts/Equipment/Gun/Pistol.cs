using System;
using System.Linq;
using Equipment.ItemUtil;
using Equipment.ItemUtil.MetaData;
using Input;
using UnityEngine;

namespace Equipment.Gun
{
    /// <summary>
    /// Allows the user to trigger a shoot strategy when holding this equipable
    /// </summary>
    public class Pistol : PlayerUsable
    {
        [Serializable]
        public class DamagePerType
        {
            public DamageType damageType;
            public float damageModifier;
        }
        
        [SerializeField] private float baseDamage;
        [SerializeField] private DamagePerType[] damageTypeModifiers = {};
        
        [SerializeField] private EquipmentInventory inventory;
        [SerializeField] private ItemMetaDataListener listener;
        
        private AmmoClip currentClip;
        
        [SerializeField] private Component[] possibleShootModes = {};
        private IShootStrategy currentShootMode;
        private int currentShootModeId;

        protected override InputType PreferredInputTypeUseItem { get; set; } = InputType.None;
        protected override InputType PreferredInputTypeUseItemAlt { get; set; } = InputType.None;

        private void OnValidate()
        {
            if (Application.isPlaying) return;
            this.listener?.SetType(ItemType.Ammo);

            if (this.possibleShootModes.Length == 0) return;
            for (int i = 0; i < this.possibleShootModes.Length; i++)
            {
                if (this.possibleShootModes[i] == null) continue;
                if (this.possibleShootModes[i] is not IShootStrategy) this.possibleShootModes[i] = null;
            }
        }

        private void Start() => this.listener?.AddListener(OnAmmoInserted);

        private void OnAmmoInserted(GameObject obj)
        {
            if (this.currentClip) return;
            if (!obj.TryGetComponent(out AmmoClip clip)) return;
            if (clip.Equipable.IsLockedToParent) clip.Equipable.UnlockItem();
            clip.Equipable.MakeParentUnEquip();
            this.currentClip = clip;
            this.inventory.Equip(clip.Equipable);
            clip.Equipable.LockItem();
        }
        
        protected override void OnUseItem(InputEventData inputEventData) => TryShoot(inputEventData);
        public void TryShoot(InputEventData inputEventData)
        {
            if (!this.currentClip) return;
            if (this.currentClip.CurrentAmmo <= 0)
            {
                RemoveCurrentClip();
                return;
            }
            
            if (this.currentShootMode == null)
            {
                SetShootMode();
                if (this.currentShootMode == null) return;
            }
            
            DamagePerType damageModifier = this.damageTypeModifiers.FirstOrDefault(a => a.damageType == this.currentClip.AmmoType);
            
            this.currentShootMode.TryShoot(this.currentClip, new ShotData(Time.time){baseDamage = this.baseDamage, damageModifier = damageModifier?.damageModifier ?? 1, inputEventData = inputEventData});
            if (this.currentClip.CurrentAmmo <= 0) RemoveCurrentClip();
        }

        private void RemoveCurrentClip()
        {
            Debug.Log("Ejecting current clip");
            this.currentClip.Equipable.UnlockItem();
            this.currentClip = null;
            this.inventory.UnEquip();

            this.listener.enabled = false;
            Invoke(nameof(EnableAmmoListener), 0.5f);
        }
        
        private void EnableAmmoListener() => this.listener.enabled = true;

        private void SetShootMode(int i = 0) => this.currentShootMode = this.possibleShootModes[i] as IShootStrategy;

        protected override void OnAltUseItem(InputEventData inputEventData) => IncrementShootMode();
        public void IncrementShootMode()
        {
            if (this.currentShootModeId >= this.possibleShootModes.Length - 1)
                this.currentShootModeId = 0;
            else
                this.currentShootModeId++;
            
            SetShootMode(this.currentShootModeId);
        }
    }
}