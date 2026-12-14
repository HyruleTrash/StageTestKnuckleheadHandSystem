using Equipment.ItemUtil;
using UnityEngine;
using UnityEngine.Events;

namespace Equipment
{
    /// <summary>
    /// Uses equipable system to catch player input
    /// Triggers an onClick function
    /// </summary>
    public class Button : BaseEquipable
    {
        [SerializeField] private UnityEvent onClick;
        [SerializeField] private float interval;
        [SerializeField] private bool isListening = true;
        
        public override bool Equip(EquipmentInventory parent)
        {
            if (!this.isListening) return false;
            parent.UnEquip();
            this.onClick?.Invoke();
            this.isListening = false;
            Invoke(nameof(StartListening), this.interval);
            return false;
        }

        private void StartListening() => this.isListening = true;
    }
}