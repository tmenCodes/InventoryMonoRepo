using IMS.Domain.Entities;
using MediatR;

namespace IMS.Application.Items.CreateItemForDepartment
{

    public  record struct CreateItemForDepartmentCommand(Guid DepartmentGuid, ItemDTO ItemDto) : IRequest<Item>;
}