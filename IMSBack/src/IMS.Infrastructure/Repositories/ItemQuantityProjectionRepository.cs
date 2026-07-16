using IMS.Application.Contracts.Persistence;
using IMS.Application.Projections;
using IMS.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IMS.Infrastructure.Repositories
{
    public class ItemQuantityProjectionRepository : IBaseProjectionRepository<ItemQuantityProjection>
    {
        IMSDbProjectionsContext _context;
        ILogger<ItemQuantityProjectionRepository> _logger;
        public ItemQuantityProjectionRepository(IMSDbProjectionsContext context, ILogger<ItemQuantityProjectionRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<List<ItemQuantityProjection>> GetProjectionsForDepartment(Guid departmentId)
        {
            // TODO - include a check to see if departmentId exists.
            //        Cover the case where a bad departmentId is given.
            //        Also cover when a new department is created but it does
            //        not yet have any items/itemProjections.
            return await _context.ItemQuantityProjections.Where(i => i.DepartmentId == departmentId)
                                                         .AsNoTracking()
                                                         .ToListAsync();
        }

        public async Task CreateItemQuantityProjection(ItemQuantityProjection itemQuantityProjection)
        {
            
            _context.ItemQuantityProjections.Add(itemQuantityProjection);
            await _context.SaveChangesAsync();
         
        }
        
        
        
        public async Task SaveAsync(List<ItemQuantityProjection> itemQuantityProjections)
        {
            Guid? departmentId;
            List<ItemQuantityProjection> existingItemQuantityProjections;
            List<ItemQuantityProjection> itemQuantityProjectionsToUpdate;
            List<ItemQuantityProjection> itemQuantityProjectionsToAdd;

            departmentId = itemQuantityProjections.FirstOrDefault()?.DepartmentId;
            itemQuantityProjectionsToUpdate = new List<ItemQuantityProjection>();
            itemQuantityProjectionsToAdd = new List<ItemQuantityProjection>();

            if (departmentId.HasValue && itemQuantityProjections.All(i => i.DepartmentId == departmentId))
            {
                existingItemQuantityProjections = await GetProjectionsForDepartment(departmentId.Value);
                foreach (var itemQuantityProjection in itemQuantityProjections)
                {
                    if (existingItemQuantityProjections.Any(i => i.ItemId == itemQuantityProjection.ItemId))
                    {
                        itemQuantityProjectionsToUpdate.Add(itemQuantityProjection);
                    }
                    else
                    {
                        itemQuantityProjectionsToAdd.Add(itemQuantityProjection);
                    }
                }

                _context.AddRange(itemQuantityProjectionsToAdd);
                _context.UpdateRange(itemQuantityProjectionsToUpdate);
                await _context.SaveChangesAsync();
            }
        }
    }
}
