using IMS.Domain.Events;

namespace IMS.API.ViewModels
{
    public class EventFromClientVM
    {
        public EItemEventTypes Type { get; init; }
        public object Metadata { get; init; }
        public EventFromClientVM(EItemEventTypes type, object metadata)
        {
            Type = type;
            Metadata = metadata;
        }
    }
}
