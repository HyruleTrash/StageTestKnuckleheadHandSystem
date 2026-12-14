using Input;
using UnityEngine;
using UnityEngine.Events;

namespace Equipment.Gun
{
    /// <summary>
    /// Otherwise called a mag-dump
    /// Empties entire clip, converting it into a single bullet
    /// </summary>
    public class FullClipShot : MonoBehaviour, IShootStrategy
    {
        [SerializeField] protected float range = float.MaxValue;
        [Space, SerializeField] protected UnityEvent<ShotData> onShot;
        
        [SerializeField] private InputType preferredInputType;
        public InputType PreferredInputType => this.preferredInputType;

        public bool ShouldBulletFireThisFrame(AmmoClip clip, ShotData shotData) => clip.CurrentAmmo > 0;

        public void CalculateDamage(AmmoClip clip, ShotData shotData)
        {
            float damage = (shotData.baseDamage ?? 1) * clip.CurrentAmmo;
            damage *= shotData.damageModifier ?? 1;
            shotData.damage = new []{damage};
        }

        public void SubtractAmmo(AmmoClip clip, ShotData shotData) => clip.CurrentAmmo = 0;

        public void DoShoot(AmmoClip clip, ShotData shotData)
        {
            shotData.range = this.range;
            this.onShot?.Invoke(shotData);
        }
    }
}