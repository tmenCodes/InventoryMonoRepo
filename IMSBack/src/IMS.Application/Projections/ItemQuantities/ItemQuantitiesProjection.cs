using IMS.Application.Contracts.Persistence;
using IMS.Application.Exceptions;
using IMS.Domain.Entities;
using IMS.Domain.Events;

namespace IMS.Application.Projections
{
    public class ItemQuantitiesProjection
    {
        private readonly IBaseProjectionRepository<ItemQuantityProjection> _projectionRepo;
        public List<ItemQuantityProjection> ItemQuantities { get; }
        public ItemQuantitiesProjection(IBaseProjectionRepository<ItemQuantityProjection> projectionRepo)
        {
            _projectionRepo = projectionRepo;
            ItemQuantities = new List<ItemQuantityProjection>();
        }
        public async Task SaveAsync()
        {
            await _projectionRepo.SaveAsync(ItemQuantities);
        }
        public void Update(Item item, Event @event)
        {
            if (item is null)
            {
                throw new ItemNotFoundException();
            }

            ItemQuantityProjection foundItemQuantity = ItemQuantities.FirstOrDefault(itemQuantity => AreEquivalent(item, itemQuantity));

            if (foundItemQuantity != null)
            {
                foundItemQuantity.CurrentQuantity = item.Quantity;

                if (@event.Type == EItemEventTypes.ItemUsed)
                {
                    foundItemQuantity.LastUsed = @event.Timestamp;
                }
                else if (@event.Type == EItemEventTypes.ItemReceived)
                {
                    foundItemQuantity.LastReceived = @event.Timestamp;
                }
            }
            else
            {
                ItemQuantityProjection newItemQuantity = 
                    new ItemQuantityProjection(item.Id,
                                               item.Name.Display,
                                               item.Description,
                                               item.LotNumber.LotNumber,
                                               item.LotNumber.IsCurrent,
                                               item.LotNumber.IsNew,
                                               item.Par.Warning,
                                               item.Par.Critical,
                                               item.CountPerShippingBox,                                     
                                               item.Department.Name.Display,
                                               item.Department.Id,
                                               item.Quantity,
                                               item.ExpirationDate);

                if (@event.Type == EItemEventTypes.ItemUsed)
                {
                    newItemQuantity.LastUsed = @event.Timestamp;
                }
                else if (@event.Type == EItemEventTypes.ItemReceived)
                {
                    newItemQuantity.LastReceived = @event.Timestamp;
                }

                ItemQuantities.Add(newItemQuantity);
            }
        }

        private bool AreEquivalent(Item item, ItemQuantityProjection itemQuantity)
        {
            return item.Name.Display == itemQuantity.DisplayName &&
                   item.Description == itemQuantity.Description &&
                   item.ExpirationDate == itemQuantity.Expiration &&
                   item.LotNumber.LotNumber == itemQuantity.LotNumber;
        }
    }
}
