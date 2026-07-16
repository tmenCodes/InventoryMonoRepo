namespace IMS.API.ViewModels
{
    public class ItemEventsVM
    {
        public List<EventVM> Events { get; init; }
        public ItemEventsVM(List<EventVM> events)
        {
            Events = events;
        }
    }
}
