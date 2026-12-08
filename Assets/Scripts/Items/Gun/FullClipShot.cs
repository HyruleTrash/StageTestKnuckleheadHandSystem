using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Items.Gun
{
    public class FullClipShot : MonoBehaviour, IShootStrategy
    {
        [SerializeField] protected float range = float.MaxValue;
        
        [SerializeField] private bool requiresRePress;
        public bool RequiresRePress
        {
            get => this.requiresRePress;
            set => this.requiresRePress = value;
        }
        
        [Space, SerializeField] protected UnityEvent<ShotData> onShot;

        public bool ShouldBulletFireThisFrame(AmmoClip clip, ShotData shotData) => clip.currentAmmo > 0;

        public void CalculateDamage(AmmoClip clip, ShotData shotData)
        {
            // TODO: make based on how much ammo was used
            float damage = shotData.baseDamage == null ? shotData.baseDamage.Value : 0;
            damage *= shotData.damageModifier == null ? shotData.damageModifier.Value : 1;
            shotData.damage = new []{damage};
        }

        public void SubtractAmmo(AmmoClip clip, ShotData shotData) => clip.currentAmmo = 0;

        public void DoShoot(AmmoClip clip, ShotData shotData)
        {
            shotData.range = this.range;
            this.onShot?.Invoke(shotData);
        }
    }
}