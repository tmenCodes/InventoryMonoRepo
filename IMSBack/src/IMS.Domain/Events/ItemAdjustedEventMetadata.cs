using Ardalis.GuardClauses;
using System.Text.Json;

namespace IMS.Domain.Events
{
    public class ItemAdjustedEventMetadata : IEventMetadata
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
        public EItemAdjustedReasons Reason { get; set; }

        public ItemAdjustedEventMetadata() { }
        public ItemAdjustedEventMetadata(Guid itemId, int quantity, EItemAdjustedReasons reason)
        {
            ItemId = itemId;
            Quantity = Guard.Against.NegativeOrZeroQuantity(quantity, nameof(Quantity));
            Reason = reason;
        }
    }
}
