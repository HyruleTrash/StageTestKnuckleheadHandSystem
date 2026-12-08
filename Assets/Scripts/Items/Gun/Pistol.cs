using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Input;
using Items.ItemUtil.MetaData;
using UnityEngine;

namespace Items.Gun
{
    public class Pistol : MonoBehaviour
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
        private int currentShootModeId = 0;

        private void OnValidate()
        {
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
            clip.Equipable.DoUnEquip();
            this.currentClip = clip;
            this.inventory.Equip(clip.Equipable);
        }

        public void TryShoot(InputEventData inputEventData)
        {
            if (!this.currentClip) return;
            if (this.currentClip.currentAmmo <= 0)
            {
                RemoveCurrentClip();
                return;
            }
            
            if (this.currentShootMode == null)
            {
                SetShootMode();
                if (this.currentShootMode == null) return;
            }

            if (this.currentShootMode.RequiresRePress)
            {
                if (!Mathf.Approximately(Time.time, inputEventData.inputStartTime)) return;
            }
            
            DamagePerType damageModifier = this.damageTypeModifiers.FirstOrDefault(a => a.damageType == this.currentClip.AmmoType);
            
            this.currentShootMode.TryShoot(this.currentClip, new Dictionary<string, object>()
            {
                {"Damage", this.baseDamage},
                {"DamageModifier", damageModifier?.damageModifier ?? 1},
            });
            if (this.currentClip.currentAmmo <= 0) RemoveCurrentClip();
        }

        private void RemoveCurrentClip()
        {
            Debug.Log("Ejecting current clip");
            this.currentClip = null;
            this.inventory.UnEquip();

            this.listener.enabled = false;
            Invoke(nameof(EnableAmmoListener), 0.5f);
        }
        private void EnableAmmoListener() => this.listener.enabled = true;

        private void SetShootMode(int i = 0) => this.currentShootMode = this.possibleShootModes[i] as IShootStrategy;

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