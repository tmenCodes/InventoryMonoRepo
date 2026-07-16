using IMS.Application.Projections;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Infrastructure.Configurations
{
    public class ItemNotificationProjectionConfiguration : IEntityTypeConfiguration<ItemNotificationProjection>
    {
        public void Configure(EntityTypeBuilder<ItemNotificationProjection> builder)
        {
            builder.ToTable("ItemNotificationProjections");
            builder.HasKey(nameof(ItemNotificationProjection.ItemId));

            builder.Property(i => i.ItemId)
                .IsRequired()
                .HasColumnType("uuid");

            builder.Property(i => i.DepartmentId)
                .IsRequired()
                .HasColumnType("uuid");

            builder.Property(i => i.DisplayName)
                .IsRequired()
                .HasColumnType("varchar");

            builder.Property(i => i.LotNumber)
                .IsRequired()
                .HasColumnType("varchar");

            builder.Property(i => i.IsCurrent)
                .IsRequired()
                .HasColumnType("boolean");

            builder.Property(i => i.IsNew)
                .IsRequired()
                .HasColumnType("boolean");

            builder.Property(i => i.IsDeactive)
                .IsRequired()
                .HasColumnType("boolean");

            builder.Property(i => i.Warning)
                .IsRequired()
                .HasColumnType("int");

            builder.Property(i => i.Critical)
                .IsRequired()
                .HasColumnType("int");

            builder.Property(i => i.Expiration)
                .IsRequired(false)
                .HasColumnType("timestamp with time zone");

            builder.Property(i => i.NotificationType)
                .IsRequired();

            builder.Property(i => i.NotificationPreviewMessage)
                .IsRequired()
                .HasColumnType("varchar");

            builder.Property(i => i.NotificationFullMessage)
                .IsRequired()
                .HasColumnType("varchar");
        }
    }
}
