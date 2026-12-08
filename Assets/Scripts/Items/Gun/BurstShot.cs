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

        public void TryShoot(AmmoClip clip, Dictionary<string, object> blackboard)
        {
            if (this.currentBurstCount >= this.bulletsPerBurst)
            {
                this.currentBurstCount = 0;
                this.lastBurstTime = Time.time;
            }

            // Wait for burst cooldown between bursts
            if (this.currentBurstCount == 0 && Time.time - this.lastBurstTime < this.intervalBetweenBursts) return;

            // Only shoot bullets at the bullet interval
            if (Time.time - this.lastShotTime < this.intervalBetweenBullets) return;
            if (clip.currentAmmo < this.requiredAmmo) return;

            this.currentBurstCount++;
            this.lastShotTime = Time.time;

            // If current burst shot completed the burst, record lastBurstTime
            if (this.currentBurstCount >= this.bulletsPerBurst) this.lastBurstTime = Time.time;

            Debug.Log(this.currentBurstCount);
            
            float damage = blackboard.TryGetValue("Damage", out object foundDmg) ? (float)foundDmg : this.defaultDamage;
            damage *= blackboard.TryGetValue("DamageModifier", out object foundMod) ? (float)foundMod : 1;
            
            clip.currentAmmo -= this.requiredAmmo;
            
            this.onShot?.Invoke(new ShotData (Time.time){damage = new []{damage}, range = this.range});
        }
    }
}