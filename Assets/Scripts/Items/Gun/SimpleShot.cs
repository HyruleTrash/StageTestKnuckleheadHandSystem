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

        public void TryShoot(AmmoClip clip, Dictionary<string, object> blackboard)
        {
            if (!(Time.time - this.lastShotTime > this.interval)) return;
            
            if (clip.currentAmmo < this.requiredAmmo) return;
            this.lastShotTime = Time.time;

            float damage = CalculateDamage(blackboard);
            clip.currentAmmo -= this.requiredAmmo;
            
            DoShoot(clip, damage);
        }

        protected virtual float CalculateDamage(Dictionary<string, object> blackboard)
        {
            float damage = blackboard.TryGetValue("Damage", out object foundDmg) ? (float)foundDmg : this.defaultDamage;
            damage *= blackboard.TryGetValue("DamageModifier", out object foundMod) ? (float)foundMod : 1;
            return damage;
        }

        protected virtual void DoShoot(AmmoClip clip, float damage) => 
            this.onShot?.Invoke(new ShotData (Time.time){damage = new []{damage}, range = this.range});
    }
}