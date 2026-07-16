using IMS.Domain.Entities;
using IMS.Domain.Events;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Infrastructure.Configurations
{
    public class EventsConfiguration : IEntityTypeConfiguration<Event>
    {
        public void Configure(EntityTypeBuilder<Event> builder)
        {
            builder.ToTable("Events");
            builder.HasKey(nameof(Event.Id));
            builder.HasOne(typeof(Department))
                   .WithMany()
                   .HasForeignKey(nameof(Event.StreamId));

            builder.Property(e => e.Id)
                .IsRequired()
                .HasColumnType("uuid")
                .HasDefaultValueSql("gen_random_uuid()");

            builder.Property(e => e.StreamId)
                .IsRequired()
                .HasColumnType("uuid");

            builder.Property(e => e.Type)
                .IsRequired();

            builder.Property(e => e.Timestamp)
                .IsRequired()
                .HasColumnType("timestamp with time zone");

            builder.Property(e => e.Metadata)
                .IsRequired()
                .HasColumnType("jsonb");
        }
    }
}
