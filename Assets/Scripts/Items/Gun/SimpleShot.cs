using System.Collections.Generic;
using Input;
using UnityEngine;

namespace Items.Gun
{
    /// <summary>
    /// Used for single fire and automatic shooting
    /// Only difference is interval
    /// </summary>
    public class SimpleShot : MonoBehaviour, IShootStrategy
    {
        [SerializeField, Tooltip("How often the gun should release a bullet when input is down")] 
        private float interval = 0.5f;
        
        [SerializeField] private float defaultDamage;
        
        [SerializeField] private bool requiresRePress;
        public bool RequiresRePress
        {
            get => this.requiresRePress;
            set => this.requiresRePress = value;
        }

        private float lastShotTime;

        public void TryShoot(AmmoClip clip, Dictionary<string, object> blackboard)
        {
            if (this.RequiresRePress &&
                blackboard.TryGetValue("InputEventData", out object inputEventData) &&
                !Mathf.Approximately(Time.time, ((InputEventData)inputEventData).inputStartTime))
                return;
            
            if (!(Time.time - this.lastShotTime > this.interval)) return;
            this.lastShotTime = Time.time;
            
            float damage = blackboard.TryGetValue("Damage", out object foundDmg) ? (float)foundDmg : this.defaultDamage;
            damage *= blackboard.TryGetValue("DamageModifier", out object foundMod) ? (float)foundMod : 1;
            
            clip.currentAmmo--;
            Debug.Log($"Shooting with dmg: {damage}, {clip.currentAmmo}");
        }
    }
}