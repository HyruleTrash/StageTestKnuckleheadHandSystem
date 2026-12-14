using System;
using Items.ItemUtil;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Input
{
    [RequireComponent(typeof(EquipmentInventory))]
    public class PlayerUsableItemConnector : MonoBehaviour
    {
        [SerializeField] private EquipmentInventory equipmentInventoryRef;

        [SerializeField] protected InputActionReference useItemActionReference;
        [SerializeField] protected InputActionReference altUseItemActionReference;
        
#if UNITY_EDITOR
        [Header("Debug"), SerializeField] private GameObject inputHandlerHolder;
        [SerializeField] private bool getInputHandlers;
#endif
        [Space, SerializeField, Tooltip("BaseInputHandler with IOnInputTriggered")] 
        private BaseInputHandler[] inputHandlers;
        
        private PlayerUsable currentPlayerUsable;

        private void OnValidate()
        {
            if (Application.isPlaying) return;
            if (!this.equipmentInventoryRef) 
                this.equipmentInventoryRef = GetComponent<EquipmentInventory>();
            
#if UNITY_EDITOR
            if (!this.getInputHandlers) return;
            this.inputHandlers = this.inputHandlerHolder.GetComponentsInChildren<BaseInputHandler>();
            this.getInputHandlers = false;
#endif
        }

        private void Start()
        {
            this.equipmentInventoryRef.onEquip.AddListener(OnEquip);
            this.equipmentInventoryRef.onUnEquip.AddListener(OnUnEquip);

            foreach (BaseInputHandler inputHandler in this.inputHandlers)
            {
                if (inputHandler is not IOnInputTriggered onInputTriggered) continue;
                
                if (inputHandler.ActionName == this.useItemActionReference.name)
                    onInputTriggered.OnInputTriggered.AddListener(OnUseItem);
                else if (inputHandler.ActionName == this.altUseItemActionReference.name)
                    onInputTriggered.OnInputTriggered.AddListener(OnAltUseItem);
            }
        }

        private void OnEquip()
        {
            if (!this.equipmentInventoryRef.CurrentEquip || !this.equipmentInventoryRef.CurrentEquip.PlayerUsable) return;
            this.currentPlayerUsable = this.equipmentInventoryRef.CurrentEquip.PlayerUsable;
            this.currentPlayerUsable.RegisteredInputSenderId = this.equipmentInventoryRef.InventoryUniqueIdentifier;
        }
        private void OnUnEquip()
        {
            PlayerUsable usable = this.currentPlayerUsable;
            if (usable) usable.RegisteredInputSenderId = "";
            this.currentPlayerUsable = null;
        }

        private void OnUseItem(InputEventData inputEventData)
        {
            inputEventData.senderId = this.equipmentInventoryRef.InventoryUniqueIdentifier;
            this.currentPlayerUsable?.UseItem(inputEventData);
        }

        private void OnAltUseItem(InputEventData inputEventData)
        {
            inputEventData.senderId = this.equipmentInventoryRef.InventoryUniqueIdentifier;
            this.currentPlayerUsable?.UseAltItem(inputEventData);
        }
    }
}
