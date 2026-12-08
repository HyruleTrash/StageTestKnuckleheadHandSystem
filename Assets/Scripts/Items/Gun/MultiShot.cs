using UnityEngine;

namespace Items.Gun
{
    public class MultiShot : SimpleShot
    {
        [SerializeField] private float coneRadius;
        [SerializeField, Tooltip("MinMax for variance in damage per ray")] private Vector2 damageVariance;
        [SerializeField, Tooltip("MinMax for for amount of bullets")] private Vector2 bulletCount;
        
        protected override void DoShoot(AmmoClip clip, float damage)
        {
            float[] damageList = new float[(int)Random.Range(this.bulletCount.x, this.bulletCount.y)];
            for (int i = 0; i < damageList.Length; i++) 
                damageList[i] = damage + Random.Range(this.damageVariance.x, this.damageVariance.y);
            
            this.onShot?.Invoke(new ShotData (Time.time)
            {
                damage = damageList,
                range = this.range,
                coneRadius = this.coneRadius,
                shotFrame = Time.frameCount,
            });
        }
    }
}