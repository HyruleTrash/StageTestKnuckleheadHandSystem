using System.Collections.Generic;
using Input;
using UnityEngine;
using UnityEngine.Events;

namespace Items.Gun
{
    /// <summary>
    /// Used for most types of shooting
    /// automatic, multishot, single fire
    /// </summary>
    public class SimpleShot : MonoBehaviour, IShootStrategy
    {
        [SerializeField, Tooltip("How often the gun should release a bullet when input is down")] 
        private float interval = 0.5f;
        
        [SerializeField] private float defaultDamage;
        [SerializeField] private int requiredAmmo;
        [SerializeField] protected float range = float.MaxValue;
        [SerializeField] private bool requiresRePress;
        public bool RequiresRePress
        {
            get => this.requiresRePress;
            set => this.requiresRePress = value;
        }

        [Space, SerializeField] protected UnityEvent<ShotData> onShot;
        
        private float lastShotTime;

        public bool ShouldBulletFireThisFrame(AmmoClip clip, ShotData shotData)
        {
            if (!(Time.time - this.lastShotTime > this.interval)) return false;
            
            if (clip.currentAmmo < this.requiredAmmo) return false;
            this.lastShotTime = Time.time;
            return true;
        }

        public void CalculateDamage(AmmoClip clip, ShotData shotData)
        {
            float damage = shotData.baseDamage == null ? shotData.baseDamage.Value : this.defaultDamage;
            damage *= shotData.damageModifier == null ? shotData.damageModifier.Value : 1;
            shotData.damage = new []{damage};
        }

        public void SubtractAmmo(AmmoClip clip, ShotData shotData) => clip.currentAmmo -= this.requiredAmmo;

        public void DoShoot(AmmoClip clip, ShotData shotData)
        {
            shotData.range = this.range;
            this.onShot?.Invoke(shotData);
        }
    }
}