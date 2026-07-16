using IMS.Domain.Events;
using IMS.Domain.Exceptions;

namespace Ardalis.GuardClauses
{
    public static class ItemEventMetadataGuards
    {
        public static int NegativeOrZeroQuantity(this IGuardClause guardClause, int quantity, string parameterName)
        {            
            if (quantity <= 0)
            {
                throw new NegativeOrZeroItemEventMetadataQuantityException();
            }
            return quantity;
        }

        public static EItemEventTypes UnsupportedEventType(this IGuardClause guardClause, int type, string parameterName)
        {
            EItemEventTypes eventType;
            if (Enum.IsDefined(typeof(EItemEventTypes), type))
            {
                eventType = (EItemEventTypes)type;
                return eventType;
            }
            else
            {
                throw new UnsupportedEventTypeException();
            }
        }
    }
}
