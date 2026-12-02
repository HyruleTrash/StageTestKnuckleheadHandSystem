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
    public class PlayerLetGo : PlayerInputHandler
    {
        protected override void Start()
        {
            base.Start();
            this.onActionTriggered.AddListener(OnTryLetGo);
            this.equipmentInventory?.onEquip.AddListener(OnEquip);
            this.enabled = false;
        }

        private void OnEquip() => this.enabled = true;

        private void OnTryLetGo()
        {
            if (this.equipmentInventory.CanEquip || !this.enabled) return;
            this.equipmentInventory.UnEquip();
            this.enabled = false;
        }
    }
}