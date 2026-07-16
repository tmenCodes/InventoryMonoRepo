using IMS.Application.Projections;
using IMS.Domain.Entities;
using IMS.Domain.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace IMS.Infrastructure.Contexts
{
    public class IMSDbContext : DbContext
    {
        public DbSet<Department> Departments{ get; set; }
        public DbSet<Instrument> Instruments { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<Event> Events { get; set; }
        public IMSDbContext(DbContextOptions<IMSDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(IMSDbContext).Assembly);
            modelBuilder.Ignore<ItemQuantityProjection>();
            modelBuilder.HasPostgresExtension("pgcrypto");
            modelBuilder.HasPostgresEnum<EItemEventTypes>(); // TODO - BS - figure out how to get this into the EventsConfiguration file instead.
        }
    }
}
