using AutoMapper;
using FluentAssertions;
using IMS.API.ViewModels;
using IMS.Domain.Entities;
using IMS.Infrastructure.Contexts;
using IMS.Tests.Integration.Utilities;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using System;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace IMS.Tests.Integration
{
    [TestFixture]
    public class ProjectionControllerIntegrationTests
    {
        private const string BASE_PATH = "api/Departments";
        private const string HTTP_ROUTE_ITEM_QUANTITIES = "ItemQuantities";
        private const string HTTP_ROUTE_SEPARATOR = "/";
        private readonly Uri _baseUri;
        private readonly Uri _baseUriWithTrailingSlash;
        private readonly IMSApplicationFactory _appFactory;
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _serializerOptions;

        public ProjectionControllerIntegrationTests()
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
        public async Task GetItemQuantityProjections_Returns_All_Active_Item_Quantity_Projections_For_A_Department()
        {
            Department department;
            string requestPath;
            Uri requestUri;
            HttpResponseMessage response;
            string strResponse;
            ItemQuantityProjectionsVM projectionResponse;

            department = DbContextManager.Departments.First();
            requestPath = Path.Combine(_baseUriWithTrailingSlash.AbsoluteUri,
                                       department.Id.ToString() + HTTP_ROUTE_SEPARATOR,
                                       HTTP_ROUTE_ITEM_QUANTITIES);
            requestUri = new Uri(requestPath);

            response = await _http.GetAsync(requestUri);

            strResponse = await response.Content.ReadAsStringAsync();
            projectionResponse = JsonSerializer.Deserialize<ItemQuantityProjectionsVM>(strResponse, _serializerOptions);

            response.Should().BeSuccessful();
            projectionResponse.Items.Should().HaveCount(1);
            projectionResponse.Items.Should().BeEquivalentTo(DbContextManager.ItemQuantityProjections, options =>
            {
                return options.ExcludingMissingMembers();
            });
        }
    }
}
