using IMS.Domain.Events;

namespace IMS.Application.Events
{
    public class EventDTO
    {
        public EItemEventTypes Type { get; set; }
        public DateTimeOffset Timestamp { get; set; }
        public object Metadata { get; set; }
    }
}
