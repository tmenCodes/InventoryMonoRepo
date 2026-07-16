using IMS.Application.Contracts.Persistence;
using IMS.Domain.Events;
using IMS.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace IMS.Infrastructure.Repositories
{
    public class EventRepository : IEventsRepository
    {
        private readonly IMSDbContext _context;
        public EventRepository(IMSDbContext context)
        {
            _context = context;
        }

        public async Task Add(Event evt)
        {
            _context.Set<Event>().Add(evt);
            await _context.SaveChangesAsync();
        }

        public async Task<IReadOnlyList<Event>> GetByStreamId(Guid streamId)
        {
            return await _context.Set<Event>()
                .AsNoTracking()
                .Where(evt => evt.StreamId == streamId)
                .OrderBy(evt => evt.Timestamp)
                .ToListAsync();
        }
    }
}
