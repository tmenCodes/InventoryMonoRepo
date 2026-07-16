namespace IMS.Application.Events.Queries.GetAllEventsForItem
{
    public readonly record struct GetAllEventsForItemResponse(List<EventDTO> Events);
}
