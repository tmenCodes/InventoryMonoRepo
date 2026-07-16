using IMS.Application.ItemQuantityProjections;

namespace IMS.API.ViewModels
{
    public class ItemQuantityProjectionsVM
    {
        public IReadOnlyList<ItemQuantityProjectionDTO> Items { get; }
        public ItemQuantityProjectionsVM(IReadOnlyList<ItemQuantityProjectionDTO> items)
        {
            Items = items;
        }
    }
}
