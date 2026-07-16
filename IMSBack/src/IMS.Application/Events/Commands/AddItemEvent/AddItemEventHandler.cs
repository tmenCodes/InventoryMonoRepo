using IMS.Application.Contracts.Persistence;
using IMS.Application.Projections;
using IMS.Domain.Entities;
using IMS.Domain.Events;
using MediatR;

namespace IMS.Application.Events.Commands
{
    internal class AddItemEventHandler : IRequestHandler<AddItemEventCommand, AddItemEventResponse>
    {
        private readonly IEventsRepository _eventsRepository;
        private readonly IBaseCRUDRepository<Department> _departmentsRepository;
        private readonly IBaseProjectionRepository<ItemQuantityProjection> _projectionsRepository;
        public AddItemEventHandler(IEventsRepository eventsRepository, 
                                   IBaseCRUDRepository<Department> departmentsRepository, 
                                   IBaseProjectionRepository<ItemQuantityProjection> projectionsRepository)
        {
            _eventsRepository = eventsRepository;
            _departmentsRepository = departmentsRepository;
            _projectionsRepository = projectionsRepository;
        }
        public async Task<AddItemEventResponse> Handle(AddItemEventCommand request, CancellationToken cancellationToken)
        {
            AddItemEventResponse response;
            IEnumerable<Event> departmentEvents;
            List<Event> allDepartmentEventsToAdd;
            Department department;
            Item departmentItem;
            ItemQuantitiesProjection projection;

            projection = new ItemQuantitiesProjection(_projectionsRepository);
            department = await _departmentsRepository.GetByIdAsync(request.Event.StreamId);
            departmentEvents = await _eventsRepository.GetByStreamId(request.Event.StreamId);

            allDepartmentEventsToAdd = new List<Event>(departmentEvents);
            allDepartmentEventsToAdd.Add(request.Event);

            foreach (Event departmentEvent in allDepartmentEventsToAdd)
            {
                department.ApplyEvent(departmentEvent, out departmentItem);
                projection.Update(departmentItem, departmentEvent);
            }            

            await _departmentsRepository.UpdateAsync(department);
            await projection.SaveAsync();

            response = new AddItemEventResponse();
            return response;
        }
    }
}
