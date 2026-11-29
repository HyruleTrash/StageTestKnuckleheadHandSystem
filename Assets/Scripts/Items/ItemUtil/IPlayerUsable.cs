using Input;

namespace Items.ItemUtil
{
    public interface IPlayerUsable
    {
        void OnPlayerInput(PlayerInputEvent playerInputEvent);
    }
}