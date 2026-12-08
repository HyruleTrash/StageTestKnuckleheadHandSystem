using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Items.Gun
{
    /// <summary>
    /// Has duplicated code between simple shot
    /// Burst shoot shots of bullets within incremented bursts
    /// Isn't inherited from simple shot to avoid over abstraction
    /// </summary>
    public class BurstShot : MonoBehaviour, IShootStrategy
    {
        [SerializeField, Tooltip("How often the gun should release a bullet when input is down")] 
        private float intervalBetweenBullets = 0.2f;
        [SerializeField] private float intervalBetweenBursts = 0.5f;

        [SerializeField] private int bulletsPerBurst;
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
        private float lastBurstTime;
        private float currentBurstCount;

        public bool ShouldBulletFireThisFrame(AmmoClip clip, ShotData shotData)
        {
            if (this.currentBurstCount >= this.bulletsPerBurst)
            {
                this.currentBurstCount = 0;
                this.lastBurstTime = Time.time;
            }

            // Wait for burst cooldown between bursts
            if (this.currentBurstCount == 0 && Time.time - this.lastBurstTime < this.intervalBetweenBursts) return false;

            // Only shoot bullets at the bullet interval
            if (Time.time - this.lastShotTime < this.intervalBetweenBullets) return false;
            if (clip.currentAmmo < this.requiredAmmo)
            {
                Debug.Log("Not enough ammo to shoot within this mode");
                return false;
            }

            this.currentBurstCount++;
            this.lastShotTime = Time.time;

            // If current burst shot completed the burst, record lastBurstTime
            if (this.currentBurstCount >= this.bulletsPerBurst) this.lastBurstTime = Time.time;

            // Debug.Log(this.currentBurstCount);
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