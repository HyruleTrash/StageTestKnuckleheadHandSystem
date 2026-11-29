namespace Items.ItemUtil.MetaData
{
    public interface IItemMetadata
    {
        string ItemName { get; set; }
        ItemType Type { get; set; }
    }
}