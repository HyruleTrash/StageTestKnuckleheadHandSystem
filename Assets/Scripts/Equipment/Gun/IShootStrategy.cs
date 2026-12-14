using Input;

namespace Equipment.Gun
{
    /// <summary>
    /// Base interface for shooting
    /// Handles each step before a bullet is actually fired
    /// TODO: Could be improved as to make every step a strategy, held within a scriptable object
    /// </summary>
    public interface IShootStrategy
    {
        InputType PreferredInputType { get; }

        /// <summary>
        /// Tries to use shoot strategy, with ammo clip and given properties
        /// </summary>
        /// <param name="clip">hold ammo count</param>
        /// <param name="shotData"></param>
        void TryShoot(AmmoClip clip, ShotData shotData)
        {
            bool inputTypeCorrect = shotData.inputEventData.inputType == this.PreferredInputType || this.PreferredInputType == InputType.None;
            if (!ShouldBulletFireThisFrame(clip, shotData) || !inputTypeCorrect) return;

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