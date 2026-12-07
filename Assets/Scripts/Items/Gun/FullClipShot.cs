using System.Collections.Generic;
using UnityEngine;

namespace Items.Gun
{
    public class FullClipShot : MonoBehaviour, IShootStrategy
    {
        [SerializeField] private bool requiresRePress;
        public bool RequiresRePress
        {
            get => this.requiresRePress;
            set => this.requiresRePress = value;
        }
        
        public void TryShoot(AmmoClip clip, Dictionary<string, object> blackboar)
        {
            throw new System.NotImplementedException();
        }
    }
}