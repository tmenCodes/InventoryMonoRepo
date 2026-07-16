using IMS.Application.ItemNotificationProjections;

namespace IMS.API.ViewModels
{
    public class ItemNotificationProjectionsVM
    {
        public IReadOnlyList<ItemNotificationProjectionDTO> ItemNotificationProjections { get; init; }
        public ItemNotificationProjectionsVM(IReadOnlyList<ItemNotificationProjectionDTO> itemNotificationProjections)
        {
            ItemNotificationProjections = itemNotificationProjections;
        }
    }
}
