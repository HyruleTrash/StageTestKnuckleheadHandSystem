using System;
using Items.ItemUtil;
using Items.ItemUtil.MetaData;
using UnityEngine;

namespace Items
{
    public class AmmoClip : ItemMetadata
    {
        public BaseEquipable Equipable { get => this.equipable; private set => this.equipable = value; }

        [SerializeField] private BaseEquipable equipable;
        
        [Space]
        public int maxAmmo;
        [SerializeField] private int currentAmmo;

        public int CurrentAmmo
        {
            get => this.currentAmmo;
            set => this.currentAmmo = value <= this.maxAmmo ? value : this.maxAmmo;
        }

        [Space]
        [SerializeField] private DamageType ammoType;

        public DamageType AmmoType => this.ammoType;

        private void OnValidate()
        {
            if (Application.isPlaying) return;
            if (this.currentAmmo > this.maxAmmo) this.currentAmmo = this.maxAmmo;
        }
        
        
    }
}