using System;
using Input;
using UnityEngine;

namespace Items.ItemUtil
{
    public abstract class PlayerUsable : MonoBehaviour
    {
        public string RegisteredInputSenderId { get; set; }
        
        protected abstract InputType PreferredInputTypeUseItem { get; set; }
        protected abstract InputType PreferredInputTypeUseItemAlt { get; set; }

        public void UseItem(InputEventData inputEventData)
        {
            bool senderCorrect = inputEventData.senderId == this.RegisteredInputSenderId;
            bool inputTypeCorrect = inputEventData.inputType == this.PreferredInputTypeUseItem || this.PreferredInputTypeUseItem == InputType.None;
            if (!senderCorrect || !inputTypeCorrect) return;
            OnUseItem(inputEventData);
        }

        protected abstract void OnUseItem(InputEventData inputEventData);
        
        public void UseAltItem(InputEventData inputEventData)
        {
            bool senderCorrect = inputEventData.senderId == this.RegisteredInputSenderId;
            bool inputTypeCorrect = inputEventData.inputType == this.PreferredInputTypeUseItemAlt || this.PreferredInputTypeUseItemAlt == InputType.None;
            if (!senderCorrect || !inputTypeCorrect) return;
            OnAltUseItem(inputEventData);
        }

        protected virtual void OnAltUseItem(InputEventData inputEventData)
        {
        }
    }
}