using Ardalis.GuardClauses;

namespace IMS.Domain.Events
{
    public class ItemUsedEventMetadata : IEventMetadata
    {
        private int _quantity;
        public Guid ItemId { get; set; }
        public int Quantity
        {
            get
            {
                return _quantity;
            }
            set
            {
                _quantity = Guard.Against.NegativeOrZeroQuantity(value, nameof(Quantity));
            }
        }

        public ItemUsedEventMetadata() { }
        public ItemUsedEventMetadata(Guid itemId, int quantity)
        {
            ItemId = itemId;
            Quantity = Guard.Against.NegativeOrZeroQuantity(quantity, nameof(Quantity));
        }
    }
}
