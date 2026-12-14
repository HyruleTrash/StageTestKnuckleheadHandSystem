using Input;

namespace PlayerHandActions
{
    /// <summary>
    /// Action called when the player tries to let go of an equipable
    /// </summary>
    public class PlayerHandLetGo : BasePlayerHandAction
    {
        protected void Start()
        {
            this.consumableInputHandler.AddToOnActionTriggered(OnTryLetGo);
            this.equipmentInventory?.onEquip.AddListener(OnEquip);
            this.enabled = false;
        }

        private void OnEquip() => this.enabled = true;

        private bool OnTryLetGo(InputEventData eventData)
        {
            if (this.equipmentInventory.CanEquip || !this.enabled) return false;
            this.equipmentInventory.CurrentEquip.UnlockItem();
            this.equipmentInventory.UnEquip();
            this.enabled = false;
            return true;
        }
    }
}