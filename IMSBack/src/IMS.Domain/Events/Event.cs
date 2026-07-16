using System.Text.Json;

namespace IMS.Domain.Events
{
    public class Event
    {
        public Guid Id { get; set; }
        public Guid StreamId { get; }
        public EItemEventTypes Type { get; }
        public DateTimeOffset Timestamp { get; }
        public JsonDocument Metadata { get; }

        public Event(Guid streamId, EItemEventTypes type, JsonDocument metadata)
        {
            StreamId = streamId;
            Type = type;
            Timestamp = DateTimeOffset.UtcNow;
            Metadata = metadata;
        }
    }
}
