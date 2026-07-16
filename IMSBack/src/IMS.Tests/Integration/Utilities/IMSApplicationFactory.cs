using IMS.API;
using IMS.Infrastructure.Contexts;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Linq;

namespace IMS.Tests.Integration.Utilities
{
    internal class IMSApplicationFactory : WebApplicationFactory<Program>
    {
        private const string TEST_ENVIRONMENT = "Test";

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.ConfigureTestServices(services =>
            {
                var descriptor = services.SingleOrDefault(
                    d => d.ServiceType == typeof(DbContextOptions<IMSDbContext>));

                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContextPool<IMSDbContext>(options =>
                {
                    options.UseNpgsql("Server=127.0.0.1;Port=5555;Database=IMSDbTest;Username=postgres;Password=postgres");
                });

                var serviceProvider = services.BuildServiceProvider();

                using var scope = serviceProvider.CreateScope();
                var scopedServices = scope.ServiceProvider;
                var context = scopedServices.GetRequiredService<IMSDbContext>();
                
            });

            builder.UseEnvironment(TEST_ENVIRONMENT);
        }
    }
}
