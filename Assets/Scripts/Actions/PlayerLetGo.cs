using System;
using Input;
using Items.ItemUtil;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Actions
{
    /// <summary>
    /// Action called when the player tries to let go of an equipable
    /// </summary>
    public class PlayerLetGo : BasePlayerAction
    {
        protected void Start()
        {
            this.consumableInputHandler.AddToOnActionTriggered(OnTryLetGo);
            this.equipmentInventory?.onEquip.AddListener(OnEquip);
            this.enabled = false;
        }

        private void OnEquip() => this.enabled = true;

        private bool OnTryLetGo()
        {
            if (this.equipmentInventory.CanEquip || !this.enabled) return false;
            this.equipmentInventory.UnEquip();
            this.enabled = false;
            return true;
        }
    }
}