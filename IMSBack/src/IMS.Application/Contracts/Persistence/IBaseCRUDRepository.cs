using IMS.Domain.Shared;

namespace IMS.Application.Contracts.Persistence
{
    public interface IBaseCRUDRepository<T> where T : BaseEntity
    {
        Task<T> AddAsync(T entity);
        Task<T> UpdateAsync(T entity);
        Task<T> GetByIdAsync(Guid id);
        Task<IReadOnlyList<T>> GetAllAsync();
    }
}
