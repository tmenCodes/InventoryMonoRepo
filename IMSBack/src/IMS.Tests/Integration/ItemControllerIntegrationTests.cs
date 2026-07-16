using AutoMapper;
using FluentAssertions;
using IMS.API.ViewModels;
using IMS.Domain.Entities;
using IMS.Domain.Events;
using IMS.Infrastructure.Contexts;
using IMS.Tests.Integration.Utilities;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace IMS.Tests.Integration
{
    [TestFixture]
    public class ItemControllerIntegrationTests
    {
        private const string JSON_CONTENT_TYPE = "application/json";
        private const string PNG_CONTENT_TYPE = "image/png";
        private const string UTF_8_CHARSET = "utf-8";
        private const string BASE_PATH = "api/Departments";
        private const string HTTP_ROUTE_ITEMS = "Items";
        private const string HTTP_ROUTE_EVENTS = "Events";
        private const string HTTP_ROUTE_BARCODE = "Barcode";
        private const string HTTP_ROUTE_SEPARATOR = "/";
        private readonly Uri _baseUri;
        private readonly Uri _baseUriWithTrailingSlash;
        private readonly IMSApplicationFactory _appFactory;
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _serializerOptions;
        public ItemControllerIntegrationTests()
        {
            _appFactory = new IMSApplicationFactory();
            _http = _appFactory.CreateClient();

            _baseUri = new Uri(Path.Combine(_http.BaseAddress.AbsoluteUri, BASE_PATH));
            _baseUriWithTrailingSlash = new Uri(_baseUri.AbsoluteUri + "/");

            _serializerOptions = new JsonSerializerOptions();
            _serializerOptions.PropertyNameCaseInsensitive = true;
            _serializerOptions.Converters.Add(new JsonStringEnumConverter());

            AssertionOptions.AssertEquivalencyUsing(options =>
            {
                return options.Using<DateTimeOffset>(ctx => ctx.Subject.Should()
                                                                       .BeCloseTo(ctx.Expectation, TimeSpan.FromMilliseconds(100)))
                                                                       .WhenTypeIs<DateTimeOffset>();
            });
        }

        [SetUp]
        public async Task Init()
        {
            using (var scope = _appFactory.Services.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                var imsDbContext = scopedServices.GetRequiredService<IMSDbContext>();
                var imsDbProjectionsContext = scopedServices.GetRequiredService<IMSDbProjectionsContext>();
                var mapper = scopedServices.GetRequiredService<IMapper>();

                DbContextManager.SetAutoMapper(mapper);
                await DbContextManager.SeedDatabase(imsDbContext);
                await DbContextManager.SeedDatabase(imsDbProjectionsContext);
            }
        }

        [TearDown]
        public async Task Cleanup()
        {
            using (var scope = _appFactory.Services.CreateScope())
            {
                var scopedServices = scope.ServiceProvider;
                var imsDbContext = scopedServices.GetRequiredService<IMSDbContext>();
                var imsDbProjectionsContext = scopedServices.GetRequiredService<IMSDbProjectionsContext>();

                await DbContextManager.RemoveData(imsDbContext);
                await DbContextManager.RemoveData(imsDbProjectionsContext);
            }
        }

        [Test]
        public async Task GetItemsForDepartment_Returns_All_Active_Items_For_Valid_Department_Id()
        {
            Department department;
            string requestPath;
            Uri requestUri;
            HttpResponseMessage response;
            string strResponse;
            ItemsVM itemsResponse;
            List<Guid> expectedItemIds;
            IReadOnlyList<ItemVM> expectedItems;

            department = DbContextManager.Departments.First();
            requestPath = GetRequestPath(department);
            requestUri = new Uri(requestPath);

            response = await _http.GetAsync(requestUri);

            strResponse = await response.Content.ReadAsStringAsync();
            itemsResponse = JsonSerializer.Deserialize<ItemsVM>(strResponse, _serializerOptions);
            expectedItemIds = DbContextManager.Departments.First(d => d.Id == department.Id)
                                                          .Items
                                                          .Select(i => i.Id)
                                                          .ToList();
            expectedItems = DbContextManager.ItemViewModels.Where(i => expectedItemIds.Contains(i.Id))
                                                           .ToList();

            response.Should().BeSuccessful();
            response.Content.Headers.ContentType.MediaType.Should().Be(JSON_CONTENT_TYPE);
            response.Content.Headers.ContentType.CharSet.Should().Be(UTF_8_CHARSET);
            itemsResponse.Items.Should().BeEquivalentTo(expectedItems);
        }

        [Test]
        public async Task GetItemsForDepartment_Returns_HTTP_404_For_Invalid_Department_Id()
        {
            Department invalidDepartment;
            string requestPath;
            Uri requestUri;
            HttpResponseMessage response;

            invalidDepartment = new Department();
            requestPath = GetRequestPath(invalidDepartment);
            requestUri = new Uri(requestPath);

            response = await _http.GetAsync(requestUri);

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        [Test]
        public async Task GetItemById_Returns_Item_With_Correct_Id()
        {
            Department department;
            Item item;
            string requestPath;
            Uri requestUri;
            HttpResponseMessage response;
            string strResponse;
            ItemVM itemResponse;
            ItemVM expectedItem;

            department = DbContextManager.Departments.First();
            item = department.Items.First();

            requestPath = GetRequestPath(department, item);
            requestUri = new Uri(requestPath);

            response = await _http.GetAsync(requestUri);

            strResponse = await response.Content.ReadAsStringAsync();
            itemResponse = JsonSerializer.Deserialize<ItemVM>(strResponse, _serializerOptions);
            expectedItem = DbContextManager.ItemViewModels.First(i => i.Id == item.Id);

            response.Should().BeSuccessful();
            response.Content.Headers.ContentType.MediaType.Should().Be(JSON_CONTENT_TYPE);
            response.Content.Headers.ContentType.CharSet.Should().Be(UTF_8_CHARSET);
            itemResponse.Should().BeEquivalentTo(expectedItem);            
        }

        [Test]
        public async Task GetItemById_Returns_HTTP_404_For_Invalid_Department_Id()
        {
            Department invalidDepartment;
            Item item;
            string requestPath;
            Uri requestUri;
            HttpResponseMessage response;

            invalidDepartment = new Department();
            item = DbContextManager.Items.First();
            requestPath = GetRequestPath(invalidDepartment, item);
            requestUri = new Uri(requestPath);

            response = await _http.GetAsync(requestUri);

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        [Test]
        public async Task GetItemById_Returns_HTTP_404_For_Invalid_Item_Id()
        {
            Department department;
            Item invalidItem;
            string requestPath;
            Uri requestUri;
            HttpResponseMessage response;

            department = DbContextManager.Departments.First();
            invalidItem = new Item();
            requestPath = GetRequestPath(department, invalidItem);
            requestUri = new Uri(requestPath);

            response = await _http.GetAsync(requestUri);

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        [Test]
        public async Task GetBarcode_Returns_An_Item_Barcode_As_A_PNG()
        {
            Department department;
            Item item;
            string requestPath;
            Uri requestUri;
            HttpResponseMessage response;

            department = DbContextManager.Departments.First();
            item = DbContextManager.Items.First();
            requestPath = GetRequestPath(department, item, HTTP_ROUTE_BARCODE);
            requestUri = new Uri(requestPath);

            response = await _http.GetAsync(requestUri);

            response.Should().BeSuccessful();
            response.Content.Headers.ContentType.MediaType.Should().Be(PNG_CONTENT_TYPE);
        }

        [Test]
        public async Task GetEventsForItem_Returns_Events_With_Correct_Item_Id()
        {
            Department department;
            Item item;
            string requestPath;
            Uri requestUri;
            HttpResponseMessage response;
            string strResponse;
            ItemEventsVM eventsResponse;
            List<EventVM> expectedEvents;
            List<string> expectedEventMetadata;
            List<string> actualEventMetadata;

            department = DbContextManager.Departments.First();
            item = department.Items.First();
            requestPath = GetRequestPath(department, item, HTTP_ROUTE_EVENTS);
            requestUri = new Uri(requestPath);

            response = await _http.GetAsync(requestUri);

            strResponse = await response.Content.ReadAsStringAsync();
            eventsResponse = JsonSerializer.Deserialize<ItemEventsVM>(strResponse, _serializerOptions);

            expectedEvents = new List<EventVM>();
            foreach (var @event in DbContextManager.EventViewModels)
            {
                if (@event.Metadata is JsonDocument jsonMetadata &&
                    jsonMetadata.RootElement.GetProperty("ItemId").TryGetGuid(out Guid itemId) &&
                    itemId == item.Id)
                {
                    expectedEvents.Add(new EventVM
                    {
                        Type = @event.Type,
                        Timestamp = @event.Timestamp,
                        Metadata = jsonMetadata.RootElement // NOTE - BS - API results come back as a JSON element.
                    });
                }
            }

            // NOTE - BS - API returns lowercased property names. Also, there's not a great way to do case-insensitive
            //             matches on JsonElements with FluentAssertions. Just compare JSON strings for now.
            expectedEventMetadata = new List<string>();
            foreach (var expectedEvent in expectedEvents)
            {
                if (expectedEvent.Metadata is JsonElement jsonMetadata)
                {
                    expectedEventMetadata.Add(jsonMetadata.GetRawText().ToLower());
                }
            }

            actualEventMetadata = new List<string>();
            foreach (var actualEvent in eventsResponse.Events)
            {
                if (actualEvent.Metadata is JsonElement jsonMetadata)
                {
                    actualEventMetadata.Add(jsonMetadata.GetRawText().ToLower());
                }
            }

            response.Should().BeSuccessful();
            response.Content.Headers.ContentType.MediaType.Should().Be(JSON_CONTENT_TYPE);
            response.Content.Headers.ContentType.CharSet.Should().Be(UTF_8_CHARSET);
            eventsResponse.Events.Should().BeEquivalentTo(expectedEvents, opt => opt.Excluding(o => o.Metadata));
            actualEventMetadata.Should().BeEquivalentTo(expectedEventMetadata);
        }

        [Test]
        public async Task GetEventsForItem_Returns_HTTP_404_For_Invalid_Department_Id()
        {
            Department invalidDepartment;
            Item item;
            string requestPath;
            Uri requestUri;
            HttpResponseMessage response;

            invalidDepartment = new Department();
            item = DbContextManager.Items.First();
            requestPath = GetRequestPath(invalidDepartment, item, HTTP_ROUTE_EVENTS);
            requestUri = new Uri(requestPath);

            response = await _http.GetAsync(requestUri);

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        [Test]
        public async Task GetEventsForItem_Returns_HTTP_404_For_Invalid_Item_Id()
        {
            Department department;
            Item invalidItem;
            string requestPath;
            Uri requestUri;
            HttpResponseMessage response;

            department = DbContextManager.Departments.First();
            invalidItem = new Item();
            requestPath = GetRequestPath(department, invalidItem, HTTP_ROUTE_EVENTS);
            requestUri = new Uri(requestPath);

            response = await _http.GetAsync(requestUri);

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        [Test]
        public async Task CreateNewEvent_Adds_Valid_Event_And_Returns_HTTP_201()
        {
            Department department;
            Item item;
            string requestPath;
            Uri requestUri;
            EItemEventTypes eventType;
            int quantity;
            EventFromClientVM requestVM;
            JsonContent postRequest;
            HttpResponseMessage postResponse;
            HttpResponseMessage getResponse;
            string strGetResponse;
            ItemEventsVM eventsGetResponse;

            eventType = EItemEventTypes.ItemReceived;
            quantity = 3;

            department = DbContextManager.Departments.First();
            item = DbContextManager.Items.First();
            requestPath = GetRequestPath(department, item, HTTP_ROUTE_EVENTS);
            requestUri = new Uri(requestPath);
            requestVM = new EventFromClientVM(eventType, new
            {
                ItemId = item.Id.ToString(),
                Quantity = quantity
            });
            postRequest = JsonContent.Create(requestVM, 
                                             typeof(EventFromClientVM), 
                                             MediaTypeHeaderValue.Parse(JSON_CONTENT_TYPE),
                                             new JsonSerializerOptions
                                             {
                                                 PropertyNameCaseInsensitive = true
                                             });
            
            postResponse = await _http.PostAsync(requestUri.AbsoluteUri, postRequest);
            getResponse = await _http.GetAsync(requestUri);

            strGetResponse = await getResponse.Content.ReadAsStringAsync();
            eventsGetResponse = JsonSerializer.Deserialize<ItemEventsVM>(strGetResponse, _serializerOptions);

            postResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Created);
            eventsGetResponse.Events.Should().HaveCount(2);
            eventsGetResponse.Events.Should().ContainEquivalentOf(requestVM, options =>
            {
                return options.ExcludingMissingMembers();
            });
        }

        [Test, TestCaseSource(typeof(MalformedPostEventRequest), nameof(MalformedPostEventRequest.Request))]
        public async Task CreateNewEvent_Returns_HTTP_400_For_Malformed_Event_Metadata(EventFromClientVM requestVM)
        {
            Department department;
            Item item;
            string requestPath;
            Uri requestUri;
            JsonContent postRequest;
            HttpResponseMessage postResponse;

            department = DbContextManager.Departments.First();
            item = DbContextManager.Items.First();
            requestPath = GetRequestPath(department, item, HTTP_ROUTE_EVENTS);
            requestUri = new Uri(requestPath);
            postRequest = JsonContent.Create(requestVM,
                                             typeof(EventFromClientVM),
                                             MediaTypeHeaderValue.Parse(JSON_CONTENT_TYPE),
                                             new JsonSerializerOptions
                                             {
                                                 PropertyNameCaseInsensitive = true
                                             });

            postResponse = await _http.PostAsync(requestUri.AbsoluteUri, postRequest);

            postResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.BadRequest);
        }

        private class MalformedPostEventRequest
        {
            private static readonly string INVALID_ITEM_ID = "NotAValidItemId";
            private const int INVALID_QUANTITY = -5;

            internal static object[] Request =
            {
                new EventFromClientVM(EItemEventTypes.ItemReceived, null),
                new EventFromClientVM(EItemEventTypes.ItemUsed, new
                {
                    ItemId = INVALID_ITEM_ID,
                    Quantity = 1
                }),
                new EventFromClientVM(EItemEventTypes.ItemAdjusted, new
                {
                    ItemId = DbContextManager.Items.First().Id,
                    Quantity = INVALID_QUANTITY
                })
            };
        }

        private string GetRequestPath(Department department, Item item = null, string lastRouteParam = null)
        {
            if (item is null)
            {
                return Path.Combine(_baseUriWithTrailingSlash.AbsoluteUri,
                                    department.Id.ToString() + HTTP_ROUTE_SEPARATOR,
                                    HTTP_ROUTE_ITEMS);
            }
            if (string.IsNullOrEmpty(lastRouteParam))
            {
                return Path.Combine(_baseUriWithTrailingSlash.AbsoluteUri,
                                department.Id.ToString() + HTTP_ROUTE_SEPARATOR,
                                HTTP_ROUTE_ITEMS,
                                item.Id.ToString());
            }
            return Path.Combine(_baseUriWithTrailingSlash.AbsoluteUri,
                                department.Id.ToString() + HTTP_ROUTE_SEPARATOR,
                                HTTP_ROUTE_ITEMS,
                                item.Id.ToString() + HTTP_ROUTE_SEPARATOR,
                                lastRouteParam);
        }
    }
}
