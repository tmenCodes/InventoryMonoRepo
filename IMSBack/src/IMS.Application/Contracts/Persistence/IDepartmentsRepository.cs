using IMS.Domain.Entities;

namespace IMS.Application.Contracts.Persistence
{
    public interface IDepartmentsRepository
    {
        Task SaveAsync<Department>();
    }
}
