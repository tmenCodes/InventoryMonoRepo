using IMS.Application.Projections;

namespace IMS.Application.Contracts.Persistence
{
    public interface IBaseProjectionRepository<T> where T: IBaseProjection
    {
        Task SaveAsync(List<T> projections);
        Task<List<T>> GetProjectionsForDepartment(Guid departmentId);

        Task CreateItemQuantityProjection(ItemQuantityProjection itemQuantityProjection);

    }
}
