using System;
using Input;

namespace Equipment.Gun
{
    /// <summary>
    /// Replaces a blackboard that's passed along the shoot pipeline
    /// Contains all data relevant to a single shot (not a single bullet)
    /// </summary>
    [Serializable]
    public class ShotData
    {
        public float? baseDamage;
        public float? damageModifier;
        
        public float[] damage; // each damage point, is one bullet
        public float range;
        public float coneRadius;

        public float shotFrame;
        public InputEventData inputEventData;

        public ShotData(float time) => this.shotFrame = time;
    }
}