using System.Collections.Generic;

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
        void TryShoot(AmmoClip clip, Dictionary<string, object> blackboard);
    }
}