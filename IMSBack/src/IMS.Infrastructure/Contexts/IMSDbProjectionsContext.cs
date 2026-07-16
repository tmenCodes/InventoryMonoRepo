using IMS.Application.Projections;
using IMS.Domain.Entities;
using IMS.Domain.Events;
using Microsoft.EntityFrameworkCore;

namespace IMS.Infrastructure.Contexts
{
    public class IMSDbProjectionsContext : DbContext
    {
        public DbSet<ItemQuantityProjection> ItemQuantityProjections { get; set; }
        public DbSet<ItemNotificationProjection> ItemNotifications { get; set; }
        public IMSDbProjectionsContext(DbContextOptions<IMSDbProjectionsContext> options) : base(options) { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(IMSDbProjectionsContext).Assembly);
            modelBuilder.Ignore<Department>();
            modelBuilder.Ignore<Instrument>();
            modelBuilder.Ignore<Item>();
            modelBuilder.Ignore<Event>();
            modelBuilder.HasPostgresEnum<ENotificationTypes>(); // TODO - BS - figure out how to get this into the configuration file instead.
        }
    }
}
