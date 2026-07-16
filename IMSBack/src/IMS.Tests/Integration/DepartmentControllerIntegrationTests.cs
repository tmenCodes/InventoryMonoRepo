using AutoMapper;
using FluentAssertions;
using IMS.API.ViewModels;
using IMS.Domain.Entities;
using IMS.Infrastructure.Contexts;
using IMS.Tests.Integration.Utilities;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace IMS.Tests.Integration
{
    [TestFixture]
    public class DepartmentControllerIntegrationTests : IDisposable
    {
        private const string JSON_CONTENT_TYPE = "application/json";
        private const string UTF_8_CHARSET = "utf-8";
        private const string _basePath = "api/Departments";
        private readonly Uri _baseUri;
        private readonly Uri _baseUriWithTrailingSlash;
        private readonly IMSApplicationFactory _appFactory;
        private readonly HttpClient _http;
        private readonly JsonSerializerOptions _serializerOptions;
        public DepartmentControllerIntegrationTests()
        {
            _appFactory = new IMSApplicationFactory();
            _http = _appFactory.CreateClient();
            _serializerOptions = new JsonSerializerOptions();
            _serializerOptions.PropertyNameCaseInsensitive = true;

            _baseUri = new Uri(Path.Combine(_http.BaseAddress.AbsoluteUri, _basePath));
            _baseUriWithTrailingSlash = new Uri(_baseUri.AbsoluteUri + "/");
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
        public async Task Get_All_Departments_Returns_JSON_Content_Type_Header()
        {     
            HttpResponseMessage response;
            
            response = await _http.GetAsync(_baseUri);

            response.Should().BeSuccessful();
            response.Content.Headers.ContentType.MediaType.Should().Be(JSON_CONTENT_TYPE);
            response.Content.Headers.ContentType.CharSet.Should().Be(UTF_8_CHARSET);
        }

        [Test]
        public async Task Get_All_Departments_Returns_Correct_Data()
        {
            HttpResponseMessage response;
            string strResponse;
            DepartmentsVM departmentResponse;
            IReadOnlyList<DepartmentVM> departments;

            response = await _http.GetAsync(_baseUri);
            strResponse = await response.Content.ReadAsStringAsync();
            departmentResponse = JsonSerializer.Deserialize<DepartmentsVM>(strResponse, _serializerOptions);
            departments = departmentResponse.Departments;

            departments.Should().HaveCount(2);
            departments.Should().BeEquivalentTo(DbContextManager.DepartmentViewModels);
        }

        [Test]
        public async Task Get_Department_By_Id_Returns_JSON_Content_Type_Header()
        {
            string requestPath;
            Uri requestUri;
            DepartmentVM department;
            HttpResponseMessage response;

            department = DbContextManager.DepartmentViewModels.First();
            requestPath = Path.Combine(_baseUriWithTrailingSlash.AbsoluteUri, department.Id.ToString());
            requestUri = new Uri(requestPath);
            
            response = await _http.GetAsync(requestUri);

            response.Should().BeSuccessful();
            response.Content.Headers.ContentType.MediaType.Should().Be(JSON_CONTENT_TYPE);
            response.Content.Headers.ContentType.CharSet.Should().Be(UTF_8_CHARSET);
        }

        [Test]
        public async Task Get_Department_By_Id_Returns_Correct_Department_Object()
        {
            DepartmentVM departmentVM;
            string requestPath;
            Uri requestUri;        
            HttpResponseMessage response;
            string strResponse;
            DepartmentVM departmentResponse;

            departmentVM = DbContextManager.DepartmentViewModels.First();
            requestPath = Path.Combine(_baseUriWithTrailingSlash.AbsoluteUri, departmentVM.Id.ToString());
            requestUri = new Uri(requestPath);
            
            response = await _http.GetAsync(requestUri);

            strResponse = await response.Content.ReadAsStringAsync();
            departmentResponse = JsonSerializer.Deserialize<DepartmentVM>(strResponse, _serializerOptions);

            response.Should().BeSuccessful();
            departmentResponse.Should().BeEquivalentTo(departmentVM);
        }

        [Test]
        public async Task Invalid_Department_Id_Returns_HTTP_404_Status()
        {
            Department department;
            string requestPath;
            Uri requestUri;
            HttpResponseMessage response;

            department = new Department();
            requestPath = Path.Combine(_baseUriWithTrailingSlash.AbsoluteUri, department.Id.ToString());
            requestUri = new Uri(requestPath);

            response = await _http.GetAsync(requestUri);

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.NotFound);
        }

        public void Dispose()
        {
            _appFactory.Dispose();
            _http.Dispose();
        }
    }
}
