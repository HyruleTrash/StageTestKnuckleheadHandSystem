using System;

namespace Items.Gun
{
    [Serializable]
    public class ShotData
    {
        public float? baseDamage;
        public float? damageModifier;
        
        public float[] damage;
        public float range;
        public float coneRadius;

        public float shotFrame;

        public ShotData(float time) => this.shotFrame = time;
    }
}