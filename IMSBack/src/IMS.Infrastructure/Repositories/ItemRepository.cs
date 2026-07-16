using IMS.Application.Contracts.Persistence;
using IMS.Application.Exceptions;
using IMS.Application.Items;
using IMS.Domain.Entities;
using IMS.Domain.ValueObjects;
using IMS.Infrastructure.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace IMS.Infrastructure.Repositories
{
    internal class ItemRepository : IBaseCRUDRepository<Item>
    {
        private readonly IMSDbContext _context;
        private readonly IMSDbProjectionsContext _IMSDbProjectionsContext;
        private readonly ILogger _logger;
        public ItemRepository(IMSDbContext context, IMSDbProjectionsContext iMSDbProjectionsContext, ILogger<ItemRepository> logger)
        {
            _context = context;
            _IMSDbProjectionsContext = iMSDbProjectionsContext;
            _logger = logger;
        }

     

        public async Task<IReadOnlyList<Item>> GetAllAsync()
        {
           return await _context.Set<Item>().ToListAsync();
    
        }

        public async Task<Item> AddAsync(Item item)
        {
            try
            {
                _context.Set<Item>().Add(item);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException e)
            {
                throw new Exception($"An error occured while adding item: {e.Message}");
            }

            return item;
        }

        public async Task<Item> GetByIdAsync(Guid id)
        {
            try
            {
             return await _context.Set<Item>()
                                     .AsNoTracking()
                                     .FirstAsync(i => i.Id == id);
                
            }
            catch (InvalidOperationException)
            {
                throw new ItemNotFoundException(id);
            }
        }

        public async Task<Item> UpdateAsync(Item newItem)
        {
              var oldItem =  await _context.Set<Item>().FirstOrDefaultAsync(value => value.Id.ToString() == newItem.Id.ToString());
              _logger.LogInformation($"Updating item with id: {oldItem?.LotNumber.LotNumber} and name: {oldItem?.Name}");
              var itemprojection = await _IMSDbProjectionsContext.ItemQuantityProjections.FirstOrDefaultAsync(value => value.ItemId == newItem.Id);
              if (oldItem != null && itemprojection != null)
              {
                  //update item 
            
                  oldItem.Par.Warning = newItem.Par.Warning;
                  oldItem.Par.Critical = newItem.Par.Critical;
                  oldItem.CountPerShippingBox = newItem.CountPerShippingBox;
                  oldItem.CreateLotNumberVo(oldItem.LotNumber.LotNumber, newItem.LotNumber.IsCurrent, newItem.LotNumber.IsNew);
                  
            

            //updating itemprojections
                  itemprojection.CountPerShippingBox = newItem.CountPerShippingBox;
                  itemprojection.WarningThreshold = newItem.Par.Warning;
                  itemprojection.CriticalThreshold = newItem.Par.Critical;  
                //  itemprojection.IsNew =  newItem.LotNumber.IsCurrent;
                //  itemprojection.IsCurrent = false;
         
              
                  
                  await _context.SaveChangesAsync();
                  await _IMSDbProjectionsContext.SaveChangesAsync();
                  return oldItem;
              }
              throw new ItemNotFoundException(newItem.Id);
              
        }
    }
}
