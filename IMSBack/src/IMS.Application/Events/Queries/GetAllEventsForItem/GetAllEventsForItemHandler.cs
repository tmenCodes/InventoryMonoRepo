using IMS.Application.Contracts.Persistence;
using IMS.Application.Exceptions;
using IMS.Domain.Entities;
using IMS.Domain.Events;
using MediatR;
using System.Text.Json;

namespace IMS.Application.Events.Queries.GetAllEventsForItem
{
    internal class GetAllEventsForItemHandler : IRequestHandler<GetAllEventsForItemQuery, GetAllEventsForItemResponse>
    {
        private readonly IEventsRepository _eventsRepository;
        private readonly IBaseCRUDRepository<Department> _departmentsRepository;
        private readonly IBaseCRUDRepository<Item> _itemsRepository;
        public GetAllEventsForItemHandler(IEventsRepository eventsRepository, 
                                          IBaseCRUDRepository<Department> departmentsRepository,
                                          IBaseCRUDRepository<Item> itemsRepository)
        {
            _eventsRepository = eventsRepository;
            _departmentsRepository = departmentsRepository;
            _itemsRepository = itemsRepository;
        }

        public async Task<GetAllEventsForItemResponse> Handle(GetAllEventsForItemQuery request, CancellationToken cancellationToken)
        {
            const string UNSUPPORTED_EVENT_TYPE = "Unsupported event type found. Unable to retrieve event list.";            
            EventDTO eventDto;
            List<EventDTO> itemEvents = new();

            Department selectedDepartment = await _departmentsRepository.GetByIdAsync(request.DepartmentId);
            IReadOnlyList<Event> departmentEvents = await _eventsRepository.GetByStreamId(selectedDepartment.Id);

            foreach (var departmentEvent in departmentEvents)
            {
                switch (departmentEvent.Type)
                {
                    case EItemEventTypes.ItemReceived:
                        var receivedEvent = JsonSerializer.Deserialize<ItemReceivedEventMetadata>(departmentEvent.Metadata);
                        if (receivedEvent != null && receivedEvent.ItemId == request.ItemId)
                        {
                            eventDto = new EventDTO
                            {
                                Type = EItemEventTypes.ItemReceived,
                                Timestamp = departmentEvent.Timestamp,
                                Metadata = receivedEvent
                            };
                            itemEvents.Add(eventDto);
                        }
                        break;
                    case EItemEventTypes.ItemUsed:
                        var usedEvent = JsonSerializer.Deserialize<ItemUsedEventMetadata>(departmentEvent.Metadata);
                        if (usedEvent != null && usedEvent.ItemId == request.ItemId)
                        {
                            eventDto = new EventDTO
                            {
                                Type = EItemEventTypes.ItemUsed,
                                Timestamp = departmentEvent.Timestamp,
                                Metadata = usedEvent
                            };
                            itemEvents.Add(eventDto);
                        }
                        break;
                    case EItemEventTypes.ItemAdjusted:
                        var adjustedEvent = JsonSerializer.Deserialize<ItemAdjustedEventMetadata>(departmentEvent.Metadata);
                        if (adjustedEvent != null && adjustedEvent.ItemId == request.ItemId)
                        {
                            eventDto = new EventDTO
                            {
                                Type = EItemEventTypes.ItemAdjusted,
                                Timestamp = departmentEvent.Timestamp,
                                Metadata = adjustedEvent
                            };
                            itemEvents.Add(eventDto);
                        }
                        break;
                    default:
                        throw new ArgumentException(UNSUPPORTED_EVENT_TYPE);
                }
            }

            if (itemEvents.Count == 0)
            {
                try
                {
                    await _itemsRepository.GetByIdAsync(request.ItemId);
                }
                catch (InvalidOperationException)
                {
                    throw new ItemNotFoundException(request.ItemId);
                }
            }

            return new GetAllEventsForItemResponse { Events = itemEvents };
        }
    }
}
