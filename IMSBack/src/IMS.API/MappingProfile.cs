using AutoMapper;
using IMS.API.ViewModels;
using IMS.Application.Events;
using IMS.Application.Items;
using IMS.Domain.Entities;
using IMS.Domain.ValueObjects;

namespace IMS.API
{
    internal class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Department, DepartmentVM>()
                .ConstructUsing(department => new DepartmentVM(department.Id, 
                                                               department.Name.Technical, 
                                                               department.Name.Display));
            CreateMap<ItemDTO, ItemVM>();
            CreateMap<EventDTO, EventVM>();

      
         }
    }
}
