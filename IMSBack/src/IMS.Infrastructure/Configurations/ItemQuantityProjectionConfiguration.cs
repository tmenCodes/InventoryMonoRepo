using IMS.Application.Projections;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Infrastructure.Configurations
{
    public class ItemQuantityProjectionConfiguration : IEntityTypeConfiguration<ItemQuantityProjection>
    {
        public void Configure(EntityTypeBuilder<ItemQuantityProjection> builder)
        {
            builder.ToTable("ItemQuantityProjections");
            builder.HasKey(nameof(ItemQuantityProjection.ItemId));

            builder.Property(i => i.ItemId)
                .IsRequired()
                .HasColumnType("uuid");

            builder.Property(i => i.DisplayName)
                .IsRequired()
                .HasColumnType("varchar");

            builder.Property(i => i.Description)
                .IsRequired(false)
                .HasColumnType("varchar");

            builder.Property(i => i.CountPerShippingBox)
                .IsRequired()
                .HasColumnType("int");

            builder.Property(i => i.Expiration)
                .IsRequired(false)
                .HasColumnType("timestamp with time zone");

            builder.Property(i => i.LotNumber)
                .IsRequired()
                .HasColumnType("varchar");

            builder.Property(i => i.IsCurrent)
                .IsRequired()
                .HasColumnType("boolean");

            builder.Property(i => i.IsNew)
                .IsRequired()
                .HasColumnType("boolean");

            builder.Property(i => i.WarningThreshold)
                .IsRequired()
                .HasColumnType("int");

            builder.Property(i => i.CriticalThreshold)
                .IsRequired()
                .HasColumnType("int");

            builder.Property(i => i.DepartmentName)
                .IsRequired()
                .HasColumnType("varchar");

            builder.Property(i => i.DepartmentId)
                .IsRequired()
                .HasColumnType("uuid");

            builder.Property(i => i.CurrentQuantity)
                .IsRequired()
                .HasColumnType("int");

            builder.Property(i => i.LastUsed)
                .IsRequired(false)
                .HasColumnType("timestamp with time zone");

            builder.Property(i => i.LastReceived)
                .IsRequired(false)
                .HasColumnType("timestamp with time zone");
        }
    }
}
