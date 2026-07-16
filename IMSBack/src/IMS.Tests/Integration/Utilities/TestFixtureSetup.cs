using NUnit.Framework;
using System.Threading.Tasks;
using Testcontainers.PostgreSql;

namespace IMS.Tests.Integration
{
    [SetUpFixture]
    public class TestFixtureSetup
    {
        private PostgreSqlContainer _dbContainer;

        public TestFixtureSetup() { }

        [OneTimeSetUp]
        public async Task GlobalSetup()
        {
            _dbContainer = new PostgreSqlBuilder()
                .WithImage("postgres:15")
                .WithDatabase("IMSDbTest")
                .WithUsername("postgres")
                .WithPassword("postgres")
                .WithPortBinding(5555, 5432)
                .WithCleanUp(true)
                .Build();

            await _dbContainer.StartAsync();
        }

        [OneTimeTearDown]
        public async Task GlobalTearDown()
        {
            await _dbContainer.StopAsync();
        }
    }
}
