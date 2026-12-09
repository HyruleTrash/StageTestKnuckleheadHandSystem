using System;
using Input;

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
        public InputEventData inputEventData;

        public ShotData(float time) => this.shotFrame = time;
    }
}