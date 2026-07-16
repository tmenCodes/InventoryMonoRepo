using IMS.Domain.Events;

namespace IMS.Application.Contracts.Persistence
{
    public interface IEventsRepository
    {
        Task Add(Event evt);
        Task<IReadOnlyList<Event>> GetByStreamId(Guid streamId);
    }
}
