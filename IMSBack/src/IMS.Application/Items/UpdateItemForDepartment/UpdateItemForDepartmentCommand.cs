using IMS.Domain.Entities;
using MediatR;

namespace IMS.Application.Items.UpdateItemForDepartment
{
    public record struct UpdateItemForDepartmentCommand(ItemDTO ItemDto) : IRequest<Item>
    {

    }
}