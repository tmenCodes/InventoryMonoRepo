using IMS.Application.Contracts.Persistence;
using IMS.Application.Exceptions;
using IMS.Domain.Entities;
using IMS.Domain.Events;
using IMS.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;



namespace IMS.Infrastructure.Repositories
{
    internal class DepartmentRepository : IBaseCRUDRepository<Department>
    {
        private readonly IMSDbContext _context;
        private readonly IEventsRepository _eventsRepo;
         private readonly ILogger<DepartmentRepository> _logger;
        public DepartmentRepository(IMSDbContext context, IEventsRepository eventsRepository , ILogger<DepartmentRepository> logger)
        {
            _context = context;
            _eventsRepo = eventsRepository;
            _logger = logger;
        }
        public Task<Department> AddAsync(Department entity)
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<Department>> GetAllAsync()
        {
            return await _context.Set<Department>()
                                 .AsNoTracking()
                                 .Include(d => d.Instruments)
                                 .Include(d => d.Items)
                                 .ToListAsync();
        }

        public async Task<Department> GetByIdAsync(Guid id)
        {
            try
            {

                var items = await _context.Set<Department>()
                    .Include(d => d.Instruments)
                    .Include(d => d.Items)
                    .FirstAsync(d => d.Id == id);

         

                return items; 
            }
            catch (InvalidOperationException)
            {
                throw new DepartmentNotFoundException(id);
            }
        }

        public async Task<Department> UpdateAsync(Department entity)
        {            
            IEnumerable<Event> eventsToAdd = entity.Events.Where(evt => evt.Id == default);

            _context.Update(entity);
            _context.AddRange(eventsToAdd);
            await _context.SaveChangesAsync();
            return entity;
        }
    }
}
