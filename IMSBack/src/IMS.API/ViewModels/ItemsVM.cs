namespace IMS.API.ViewModels
{
    public class ItemsVM
    {
        public IReadOnlyList<ItemVM> Items { get; }
        public ItemsVM(IReadOnlyList<ItemVM> items)
        {
            Items = items;
        }
    }
}
