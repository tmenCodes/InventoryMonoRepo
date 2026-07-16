using AutoMapper;
using IMS.API.Utilities;
using IMS.API.ViewModels;
using IMS.API.Contracts;
using IMS.Application.Projections;
using IMS.Domain.Entities;
using IMS.Domain.ValueObjects;
using IMS.Infrastructure.Contexts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using IMS.API.Utilities.LinkProviders;
using Moq;
using Microsoft.AspNetCore.Http;
using IMS.Application.Items;
using IMS.Domain.Events;
using System.Text.Json;
using IMS.Application.Events;

namespace IMS.Tests.Integration.Utilities
{
    internal static class DbContextManager
    {
        public static IMapper _mapper { get; private set; }
        const string HTTP_SCHEME = "http";
        const string HTTP_HOST = "localhost";
        const string HTTP_DEPARTMENTS_PATH = "/api/Departments";
        const string HTTP_ROUTE_SEPARATOR = "/";
        const string HTTP_ITEMS_ROUTE = "Items";
        const string HTTP_EVENTS_ROUTE = "Events";

        #region Departments and viewModels
        private const string CHEMISTRY_DPT_NAME = "Chemistry";
        private const string HEMATOLOGY_DPT_NAME = "Hematology";

        private static List<Department> _departments;
        public static IReadOnlyList<Department> Departments
        {
            get
            {
                if (_departments?.Count > 0)
                {
                    return _departments.AsReadOnly();
                }
                else
                {
                    var (departments, items, events) = getIMSDbSeedData();
                    _departments = departments;
                    _items = items;
                    _events = events;

                    return _departments.AsReadOnly();
                }
            }
        }

        public static IReadOnlyList<DepartmentVM> DepartmentViewModels
        {
            get
            {
                IReadOnlyList<DepartmentVM> departmentsVM;
                LinkProvider linkProvider;
                Mock<HttpRequest> requestMock;
                Uri departmentUri;

                if (Departments?.Count > 0)
                {
                    requestMock = new Mock<HttpRequest>();
                    requestMock.SetupGet(request => request.Scheme).Returns(HTTP_SCHEME);
                    requestMock.SetupGet(request => request.Host).Returns(HostString.FromUriComponent(HTTP_HOST));
                    requestMock.SetupGet(request => request.Path).Returns(HTTP_DEPARTMENTS_PATH);

                    departmentsVM = _mapper.Map<IReadOnlyList<Department>, IReadOnlyList<DepartmentVM>>(Departments);

                    foreach (var departmentVM in departmentsVM)
                    {
                        departmentUri = HttpUtils.GetUri(requestMock.Object);
                        linkProvider = LinkProviderFactory.GetLinkProvider(departmentVM, departmentUri);
                        departmentVM.Links = linkProvider.GetLinks();
                    }

                    return departmentsVM;
                }
                else
                {
                    var (departments, items, events) = getIMSDbSeedData();
                    _departments = departments;
                    _items = items;
                    _events = events;

                    requestMock = new Mock<HttpRequest>();
                    requestMock.SetupGet(request => request.Scheme).Returns(HTTP_SCHEME);
                    requestMock.SetupGet(request => request.Host.ToString()).Returns(HTTP_HOST);
                    requestMock.SetupGet(request => request.Path).Returns(HTTP_DEPARTMENTS_PATH);

                    departmentsVM = _mapper.Map<IReadOnlyList<Department>, IReadOnlyList<DepartmentVM>>(Departments);

                    foreach (var departmentVM in departmentsVM)
                    {
                        departmentUri = HttpUtils.GetUri(requestMock.Object);
                        linkProvider = LinkProviderFactory.GetLinkProvider(departmentVM, departmentUri);
                        departmentVM.Links = linkProvider.GetLinks();
                    }

                    return departmentsVM;
                }
            }
        }
        #endregion Departments and viewModels

        #region Items and viewModels
        private const string TSH_NAME = "TSH";
        private const string TSH_DESCRIPTION = "TSH, Total";
        private const string TSH_LOTNUMBER = "ASDF-234-XKDOF";
        private const int TSH_WARNING = 23;
        private const int TSH_CRITICAL = 5;
        private const int TSH_COUNTER_PER_SHIPPING_BOX = 1;

        private static List<Item> _items;
        public static IReadOnlyList<Item> Items
        {
            get
            {
                if (_items?.Count > 0)
                {
                    return _items.AsReadOnly();
                }
                else
                {
                    var (departments, items, events) = getIMSDbSeedData();
                    _departments = departments;
                    _items = items;
                    _events = events;

                    return _items.AsReadOnly();
                }
            }
        }

        public static IReadOnlyList<ItemVM> ItemViewModels
        {
            get
            {
                List<ItemDTO> itemDtos;
                Department parentDepartment;
                Mock<HttpRequest> requestMock;
                IReadOnlyList<ItemVM> itemsVM;
                string requestMockPath;
                Uri itemUri;
                LinkProvider linkProvider;

                if (Items?.Count > 0)
                {
                    itemDtos = Items.Select(i =>
                    {
                        return new ItemDTO(
                            i.Name.Technical,
                            i.Name.Display,
                            i.Description,
                            i.LotNumber.LotNumber,
                            i.LotNumber.IsCurrent,
                            i.LotNumber.IsNew,
                            i.Par.Warning,
                            i.Par.Critical,
                            i.CountPerShippingBox,
                            i.ExpirationDate,
                            i.Id
                        );
                    }).ToList();

                    itemsVM = _mapper.Map<IReadOnlyList<ItemDTO>, IReadOnlyList<ItemVM>>(itemDtos);

                    foreach (var itemVM in itemsVM)
                    {
                        parentDepartment = Departments.First(d => d.Items.Where(i => i.Id == itemVM.Id)
                                                                         .Any());

                        requestMockPath = HTTP_DEPARTMENTS_PATH + 
                                          HTTP_ROUTE_SEPARATOR + 
                                          parentDepartment.Id.ToString() +
                                          HTTP_ROUTE_SEPARATOR +
                                          HTTP_ITEMS_ROUTE +
                                          HTTP_ROUTE_SEPARATOR +
                                          itemVM.Id.ToString();

                        requestMock = new Mock<HttpRequest>();
                        requestMock.SetupGet(request => request.Scheme).Returns(HTTP_SCHEME);
                        requestMock.SetupGet(request => request.Host).Returns(HostString.FromUriComponent(HTTP_HOST));
                        requestMock.SetupGet(request => request.Path).Returns(requestMockPath);

                        itemUri = HttpUtils.GetUri(requestMock.Object);
                        linkProvider = LinkProviderFactory.GetLinkProvider(itemVM, itemUri);
                        itemVM.Links = linkProvider.GetLinks();
                    }

                    return itemsVM;
                }
                else
                {
                    var (departments, items, events) = getIMSDbSeedData();
                    _departments = departments;
                    _items = items;
                    _events = events;

                    itemsVM = _mapper.Map<IReadOnlyList<Item>, IReadOnlyList<ItemVM>>(Items);

                    foreach (var itemVM in itemsVM)
                    {
                        parentDepartment = Departments.First(d => d.Items.Where(i => i.Id == itemVM.Id)
                                                                         .Any());

                        requestMockPath = HTTP_DEPARTMENTS_PATH + HTTP_ROUTE_SEPARATOR + parentDepartment.Id.ToString();
                        requestMock = new Mock<HttpRequest>();
                        requestMock.SetupGet(request => request.Scheme).Returns(HTTP_SCHEME);
                        requestMock.SetupGet(request => request.Host).Returns(HostString.FromUriComponent(HTTP_HOST));
                        requestMock.SetupGet(request => request.Path).Returns(requestMockPath);

                        itemUri = HttpUtils.GetUri(requestMock.Object);
                        linkProvider = LinkProviderFactory.GetLinkProvider(itemVM, itemUri);
                        itemVM.Links = linkProvider.GetLinks();
                    }

                    return itemsVM;
                }
            }
        }
        #endregion Items and viewModels

        #region Events and viewModels
        private static List<Event> _events;
        public static IReadOnlyList<Event> Events
        {
            get
            {
                if (_events?.Count > 0)
                {
                    return _events.AsReadOnly();
                }
                else
                {
                    var (departments, items, events) = getIMSDbSeedData();
                    _departments = departments;
                    _items = items;
                    _events = events;

                    return _events;
                }
            }
        }

        public static IReadOnlyList<EventVM> EventViewModels
        {
            get
            {
                if (Events?.Count > 0)
                {
                    List<EventVM> eventsVM;
                    List<EventDTO> eventDtos;
                    
                    eventDtos = Events.Select(e =>
                    {
                        return new EventDTO
                        {
                            Type = e.Type,
                            Timestamp = e.Timestamp,
                            Metadata = e.Metadata
                        };
                    }).ToList();

                    eventsVM = _mapper.Map<List<EventDTO>, List<EventVM>>(eventDtos);
                    return eventsVM;
                }
                else
                {
                    List<EventDTO> eventDtos;
                    List<EventVM> eventsVM;

                    var (departments, items, events) = getIMSDbSeedData();
                    _departments = departments;
                    _items = items;
                    _events = events;

                    eventDtos = Events.Select(e =>
                    {
                        return new EventDTO
                        {
                            Type = e.Type,
                            Timestamp = e.Timestamp,
                            Metadata = e.Metadata
                        };
                    }).ToList();

                    eventsVM = _mapper.Map<List<EventDTO>, List<EventVM>>(eventDtos);
                    return eventsVM;
                }
            }
        }
        #endregion Events and viewModels

        #region ItemQuantityProjections
        private static List<ItemQuantityProjection> _itemQuantityProjections;
        public static IReadOnlyList<ItemQuantityProjection> ItemQuantityProjections
        {
            get
            {
                if (_itemQuantityProjections?.Count > 0)
                {
                    return _itemQuantityProjections.AsReadOnly();
                }
                else
                {
                    _itemQuantityProjections = getSeedItemQuantityProjections();
                    return _itemQuantityProjections;
                }
            }
        }
        #endregion ItemQuantityProjections

        internal async static Task SeedDatabase(IMSDbContext context)
        {
            context.Departments.AddRange(Departments);
            context.Items.AddRange(Items);
            context.Events.AddRange(Events);

            await context.SaveChangesAsync();
        }

        internal async static Task RemoveData(IMSDbContext context)
        {
            foreach (var item in context.Items)
            {
                context.Remove(item);
            }

            foreach (var instrument in context.Instruments)
            {
                context.Remove(instrument);
            }

            foreach (var department in context.Departments)
            {
                context.Remove(department);
            }

            await context.SaveChangesAsync();
        }

        internal static async Task SeedDatabase(IMSDbProjectionsContext context)
        {
            context.ItemQuantityProjections.AddRange(ItemQuantityProjections);

            await context.SaveChangesAsync();
        }

        internal static async Task RemoveData(IMSDbProjectionsContext context)
        {
            foreach (var projection in context.ItemQuantityProjections)
            {
                context.Remove(projection);
            }

            await context.SaveChangesAsync();
        }

        public static void SetAutoMapper(IMapper mapper)
        {
            _mapper = mapper;
        }

        #region IMSDb Helpers
        private static Tuple<List<Department>, List<Item>, List<Event>> getIMSDbSeedData()
        {
            const int ITEM_QUANTITY = 15;
            Department chemistryDpt;
            Department hematologyDpt;
            Item tshItem;
            Event tshItemEvent;
            object tshItemEventMetadata;
            List<Department> departments;
            List<Item> items;
            List<Event> events;
            Item discardItem;

            departments = new List<Department>();
            items = new List<Item>();
            events = new List<Event>();

            chemistryDpt = new Department(new NameVO(CHEMISTRY_DPT_NAME, CHEMISTRY_DPT_NAME));
            hematologyDpt = new Department(new NameVO(HEMATOLOGY_DPT_NAME, HEMATOLOGY_DPT_NAME));

            departments.AddRange(new[] { chemistryDpt, hematologyDpt });

            tshItem = new Item(
                new NameVO(TSH_NAME, TSH_NAME),
                TSH_DESCRIPTION,
                new LotNumberVO(TSH_LOTNUMBER, true, false),
                new ParVO(TSH_WARNING, TSH_CRITICAL),
                TSH_COUNTER_PER_SHIPPING_BOX,
                null,
                new List<Instrument>(),
                chemistryDpt);

            tshItemEventMetadata = new
            {
                ItemId = tshItem.Id,
                Quantity = ITEM_QUANTITY
            };
            tshItemEvent = new Event(
                chemistryDpt.Id,
                EItemEventTypes.ItemReceived,
                JsonDocument.Parse(JsonSerializer.Serialize(tshItemEventMetadata))
            );

            chemistryDpt.AddItem(tshItem);
            chemistryDpt.ApplyEvent(tshItemEvent, out discardItem);
            
            items.Add(tshItem);
            events.Add(tshItemEvent);

            return new (departments, items, events);
        }
        #endregion IMSDb Helpers

        #region IMSDbProjections Helpers
        private static List<ItemQuantityProjection> getSeedItemQuantityProjections()
        {
            List<ItemQuantityProjection> projections = new List<ItemQuantityProjection>();
            ItemQuantityProjection tshItemQuantityProjection;
            Item tshItem;

            if (Items.Any())
            {
                tshItem = Items.First();
            }
            else
            {
                var (departments, items, events) = getIMSDbSeedData();
                _departments = departments;
                _items = items;
                _events = events;
                tshItem = Items.First();
            }
            

            tshItemQuantityProjection = 
                new ItemQuantityProjection(
                    tshItem.Id,
                    tshItem.Name.Display,
                    tshItem.Description,
                    tshItem.LotNumber.LotNumber,
                    tshItem.LotNumber.IsCurrent,
                    tshItem.LotNumber.IsNew,
                    tshItem.Par.Warning,
                    tshItem.Par.Critical,
                    tshItem.CountPerShippingBox,
                    tshItem.Department.Name.Display,
                    tshItem.Department.Id,
                    tshItem.Quantity,
                    tshItem.ExpirationDate,
                    null,
                    null
                );

            projections.Add(tshItemQuantityProjection);

            return projections;
        }
        #endregion IMSDbProjections Helpers

    }
}
