using AutoMapper;
using IMS.Application.ItemNotificationProjections;
using IMS.Application.ItemQuantityProjections;
using IMS.Application.Items;
using IMS.Application.Projections;
using IMS.Domain.Entities;
using IMS.Domain.ValueObjects;
using Microsoft.AspNetCore.Http.Metadata;

namespace IMS.Application
{
    internal class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Item, ItemDTO>()
                .ConstructUsing(item => new ItemDTO(item.Name.Technical, 
                                                    item.Name.Display, 
                                                    item.Description, 
                                                    item.LotNumber.LotNumber, 
                                                    item.LotNumber.IsCurrent, 
                                                    item.LotNumber.IsNew, 
                                                    item.Par.Warning, 
                                                    item.Par.Critical, 
                                                    item.CountPerShippingBox, 
                                                    item.ExpirationDate,
                                                    item.Id));

            //this will work when you want to do an http post, but when doingn httpput you do not want to generate new guid
            CreateMap<ItemDTO, Item>().ConstructUsing(itemDto =>
                new Item(itemDto.Id, new NameVO(itemDto.TechnicalName, itemDto.DisplayName),
                    itemDto.Description,
                    new LotNumberVO(itemDto.LotNumber.ToString(), itemDto.IsCurrent, itemDto.IsNew),
                    new ParVO(itemDto.Warning, itemDto.Critical),
                    itemDto.CountPerShippingBox,
                    itemDto.ExpirationDate,
                    new List<Instrument>(),
                    null)) .ForMember(
                       dest => dest.LotNumber,
                opt => opt.MapFrom(src => new LotNumberVO(src.LotNumber, src.IsCurrent, src.IsNew))
            ).ForMember(dest => dest.Id, opt => opt.Ignore());    
            
            

            CreateMap<ItemQuantityProjection, ItemQuantityProjectionDTO>()
                .ConstructUsing(projection => new ItemQuantityProjectionDTO(projection.ItemId,
                                                                            projection.DisplayName,
                                                                            projection.Description,
                                                                            projection.LotNumber,
                                                                            projection.IsCurrent,
                                                                            projection.IsNew,
                                                                            projection.WarningThreshold,
                                                                            projection.CriticalThreshold,
                                                                            projection.CountPerShippingBox,
                                                                            projection.DepartmentName,
                                                                            projection.DepartmentId,
                                                                            projection.CurrentQuantity,
                                                                            projection.Expiration,
                                                                            projection.LastUsed,
                                                                            projection.LastReceived));

           
             CreateMap<ItemQuantityProjectionDTO, ItemQuantityProjection>().ConstructUsing( itemdto => new ItemQuantityProjection(itemdto.ItemId,
                itemdto.DisplayName,
                 itemdto.Description,
                 itemdto.LotNumber,
                 itemdto.IsCurrent,
                 itemdto.IsNew,
                 itemdto.WarningThreshold,
                 itemdto.CriticalThreshold,
                 itemdto.CountPerShippingBox,
                 itemdto.DepartmentName,
                 itemdto.DepartmentId,
                 itemdto.CurrentQuantity,
                  DateTime.Now,
                DateTime.Now,
                 DateTime.Now));
                 
                 
            
            //Itemnotifcationprecit and the DTO look the same 
            CreateMap<ItemNotificationProjection, ItemNotificationProjectionDTO>()
                .ConstructUsing(projection => new ItemNotificationProjectionDTO(projection.DepartmentId,
                                                                                projection.ItemId,
                                                                                projection.DisplayName,
                                                                                projection.LotNumber,
                                                                                projection.IsCurrent,
                                                                                projection.IsNew,
                                                                                projection.IsDeactive,
                                                                                projection.Warning,
                                                                                projection.Critical,
                                                                                projection.Expiration,
                                                                                projection.NotificationType,
                                                                                projection.NotificationPreviewMessage,
                                                                                projection.NotificationFullMessage));
        }
    }
}
