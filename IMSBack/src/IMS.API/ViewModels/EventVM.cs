using IMS.Domain.Events;

namespace IMS.API.ViewModels
{
    public class EventVM
    {
        public EItemEventTypes Type { get; init; }
        public DateTimeOffset Timestamp { get; init; }
        public object Metadata { get; init; }

    }
}
