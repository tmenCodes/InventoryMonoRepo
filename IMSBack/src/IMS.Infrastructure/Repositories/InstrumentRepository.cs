using IMS.Application.Contracts.Persistence;
using IMS.Domain.Entities;
using IMS.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace IMS.Infrastructure.Repositories
{
    internal class InstrumentRepository : IBaseCRUDRepository<Instrument>
    {
        private readonly IMSDbContext _context;
        public InstrumentRepository(IMSDbContext context)
        {
            _context = context;
        }
        public Task<Instrument> AddAsync(Instrument entity)
        {
            throw new NotImplementedException();
        }

        public async Task<IReadOnlyList<Instrument>> GetAllAsync()
        {
            return await _context.Set<Instrument>()
                                 .AsNoTracking()
                                 .Include(i => i.Items)
                                 .ToListAsync();
        }

        public async Task<Instrument> GetByIdAsync(Guid id)
        {
            return await _context.Set<Instrument>()
                                 .AsNoTracking()
                                 .Include(i => i.Items)
                                 .Include(i => i.Department)
                                 .FirstAsync(i => i.Id == id);
        }

        public Task<Instrument> UpdateAsync(Instrument entity)
        {
            throw new NotImplementedException();
        }
    }
}
