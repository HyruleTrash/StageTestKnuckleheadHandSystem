namespace Items
{
    public interface IShootStrategy
    {
        void TryShoot(AmmoClip? ammo);
    }
}