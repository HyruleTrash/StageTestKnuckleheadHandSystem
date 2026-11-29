using Input;
using Items.ItemUtil;

namespace Items
{
    public class Gun : EquipableMoveWithParent, IPlayerUsable
    {
        public AmmoClip currentClip;
        public IShootStrategy[] possibleShootModes;
        public IShootStrategy currentShootMode;
    
        public void OnPlayerInput(PlayerInputEvent playerInputEvent)
        {
            throw new System.NotImplementedException();
        }
    }
}