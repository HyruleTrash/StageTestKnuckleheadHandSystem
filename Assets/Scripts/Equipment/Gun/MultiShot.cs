using Input;
using UnityEngine;
using UnityEngine.Events;

namespace Equipment.Gun
{
    /// <summary>
    /// Used for when each bullet should be shot in a cone
    /// </summary>
    public class MultiShot : MonoBehaviour, IShootStrategy
    {
        [SerializeField, Tooltip("How often the gun should release a bullet when input is down")] 
        private float interval = 0.5f;
        
        [SerializeField] private float defaultDamage;
        [SerializeField] private int requiredAmmo;
        [SerializeField] protected float range = float.MaxValue;

        [Space, SerializeField] protected UnityEvent<ShotData> onShot;
        
        [Space, SerializeField] private float coneRadius;
        [SerializeField, Tooltip("MinMax for variance in damage per ray")] private Vector2 damageVariance;
        [SerializeField, Tooltip("MinMax for for amount of bullets")] private Vector2 bulletCount;
        
        [SerializeField] private InputType preferredInputType;
        public InputType PreferredInputType => this.preferredInputType;
        
        private float lastShotTime;

        public bool ShouldBulletFireThisFrame(AmmoClip clip, ShotData shotData)
        {
            if (!(Time.time - this.lastShotTime > this.interval)) return false;
            
            if (clip.CurrentAmmo < this.requiredAmmo) return false;
            this.lastShotTime = Time.time;
            return true;
        }

        public void CalculateDamage(AmmoClip clip, ShotData shotData)
        {
            float damage = shotData.baseDamage ?? this.defaultDamage;
            damage *= shotData.damageModifier ?? 1;
            
            float[] damageList = new float[(int)Random.Range(this.bulletCount.x, this.bulletCount.y)];
            for (int i = 0; i < damageList.Length; i++) 
                damageList[i] = damage + Random.Range(this.damageVariance.x, this.damageVariance.y);
            
            shotData.damage = damageList;
        }

        public void SubtractAmmo(AmmoClip clip, ShotData shotData) => clip.CurrentAmmo -= this.requiredAmmo;

        public void DoShoot(AmmoClip clip, ShotData shotData)
        {
            shotData.range = this.range;
            shotData.coneRadius = this.coneRadius;
            this.onShot?.Invoke(shotData);
        }
    }
}