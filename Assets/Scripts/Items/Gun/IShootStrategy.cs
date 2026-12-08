using System.Collections.Generic;
using UnityEngine;

namespace Items.Gun
{
    public interface IShootStrategy
    {
        public bool RequiresRePress { get; set; }
        
        /// <summary>
        /// Tries to use shoot strategy, with ammo clip and given properties
        /// </summary>
        /// <param name="clip">hold ammo count</param>
        /// <param name="blackboard">a list of properties that might be different per gun and shoot strat</param>
        void TryShoot(AmmoClip clip, ShotData shotData)
        {
            if (!ShouldBulletFireThisFrame(clip, shotData)) return;

            CalculateDamage(clip, shotData);
            SubtractAmmo(clip, shotData);
            
            DoShoot(clip, shotData);
        }

        bool ShouldBulletFireThisFrame(AmmoClip clip, ShotData shotData);
        void CalculateDamage(AmmoClip clip, ShotData shotData);
        void SubtractAmmo(AmmoClip clip, ShotData shotData);
        void DoShoot(AmmoClip clip, ShotData shotData);
    }
}