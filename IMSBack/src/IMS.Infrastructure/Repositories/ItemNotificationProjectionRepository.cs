using IMS.Application.Contracts.Persistence;
using IMS.Application.Projections;
using IMS.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;

namespace IMS.Infrastructure.Repositories
{
    public class ItemNotificationProjectionRepository : IBaseProjectionRepository<ItemNotificationProjection>
    {
        private readonly IMSDbProjectionsContext _context;
        public ItemNotificationProjectionRepository(IMSDbProjectionsContext context)
        {
            _context = context;
        }

        public async Task CreateItemQuantityProjection(ItemQuantityProjection itemQuantityProjection)
        {
            throw new NotImplementedException("not impleented yet"); 
        }
        
   
        public async Task<List<ItemNotificationProjection>> GetProjectionsForDepartment(Guid departmentId)
        {
            // TODO - include a check to see if departmentId exists.
            //        Cover the case where a bad departmentId is given.
            //        Also cover when a new department is created but it does
            //        not yet have any items/itemProjections.
            return await _context.ItemNotifications.Where(i => i.DepartmentId == departmentId)
                                                   .AsNoTracking()
                                                   .ToListAsync();
        }

        
        
        public async Task SaveAsync(List<ItemNotificationProjection> itemQuantityProjections)
        {
            Guid? departmentId;
            List<ItemNotificationProjection> allExistingItemNotificationProjections;
            List<ItemNotificationProjection> itemNotificationProjectionsToUpdate;
            List<ItemNotificationProjection> itemNotificationProjectionsToAdd;

            departmentId = itemQuantityProjections.FirstOrDefault()?.DepartmentId;
            itemNotificationProjectionsToUpdate = new List<ItemNotificationProjection>();
            itemNotificationProjectionsToAdd = new List<ItemNotificationProjection>();

            if (departmentId.HasValue && itemQuantityProjections.All(i => i.DepartmentId == departmentId)) {
                
                allExistingItemNotificationProjections = await GetProjectionsForDepartment(departmentId.Value);

                if (allExistingItemNotificationProjections.Count == 0)
                {
                    itemNotificationProjectionsToAdd.AddRange(itemQuantityProjections);
                }
                else
                {
                    foreach (var existingItemNotificationProjection in allExistingItemNotificationProjections)
                    {
                        if (itemQuantityProjections.Any(i => i.ItemId == existingItemNotificationProjection.ItemId))
                        {
                            itemNotificationProjectionsToUpdate.Add(existingItemNotificationProjection);
                        }
                        else
                        {
                            itemNotificationProjectionsToAdd.Add(existingItemNotificationProjection);
                        }
                    }
                }                

                _context.AddRange(itemNotificationProjectionsToAdd);
                _context.UpdateRange(itemNotificationProjectionsToUpdate);
                await _context.SaveChangesAsync();
            }
        }
    }
}
