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
        public int currentAmmo;
        
        [Space]
        [SerializeField] private DamageType ammoType;
        public DamageType AmmoType => this.ammoType;
    }
}