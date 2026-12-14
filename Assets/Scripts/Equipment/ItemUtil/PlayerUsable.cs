using Input;
using UnityEngine;

namespace Equipment.ItemUtil
{
    /// <summary>
    /// A base class for making an equipable usable by a player when equipped
    /// </summary>
    public abstract class PlayerUsable : MonoBehaviour
    {
        protected abstract InputType PreferredInputTypeUseItem { get; set; }
        protected abstract InputType PreferredInputTypeUseItemAlt { get; set; }

        public void UseItem(InputEventData inputEventData)
        {
            bool inputTypeCorrect = inputEventData.inputType == this.PreferredInputTypeUseItem || this.PreferredInputTypeUseItem == InputType.None;
            if (!inputTypeCorrect) return;
            OnUseItem(inputEventData);
        }

        protected abstract void OnUseItem(InputEventData inputEventData);
        
        public void UseAltItem(InputEventData inputEventData)
        {
            bool inputTypeCorrect = inputEventData.inputType == this.PreferredInputTypeUseItemAlt || this.PreferredInputTypeUseItemAlt == InputType.None;
            if (!inputTypeCorrect) return;
            OnAltUseItem(inputEventData);
        }

        protected virtual void OnAltUseItem(InputEventData inputEventData) { }
    }
}