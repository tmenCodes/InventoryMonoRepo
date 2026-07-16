using IMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Infrastructure.Configurations
{
    public class ItemConfiguration : IEntityTypeConfiguration<Item>
    {
        public void Configure(EntityTypeBuilder<Item> builder)
        {
            builder.ToTable("Items");
            builder.HasKey(nameof(Item.Id));

            builder.Property(item => item.Id)
                .IsRequired()
                .HasColumnType("uuid");

            builder.Property(item => item.Description)
                .IsRequired(false)
                .HasColumnType("varchar");

            builder.Property(item => item.CountPerShippingBox)
                .IsRequired()
                .HasColumnType("int");

            builder.Property(item => item.ExpirationDate)
                .IsRequired(false)
                .HasColumnType("date");

            builder.Ignore(item => item.Quantity);

            builder.OwnsOne(item => item.Name, nameVO =>
            {
                nameVO.Property(nameVO => nameVO.Display)
                    .IsRequired()
                    .HasColumnName("DisplayName")
                    .HasColumnType("varchar");
                nameVO.Property(nameVO => nameVO.Technical)
                    .IsRequired()
                    .HasColumnName("TechnicalName")
                    .HasColumnType("varchar");
            });

            builder.OwnsOne(item => item.LotNumber, lotNumberVO =>
            {
                lotNumberVO.Property(lotNumberVO => lotNumberVO.LotNumber)
                    .IsRequired()
                    .HasColumnName("LotNumber")
                    .HasColumnType("varchar");
                lotNumberVO.Property(lotNumberVO => lotNumberVO.IsCurrent)
                    .IsRequired()
                    .HasColumnName("IsCurrent")
                    .HasColumnType("boolean");
                lotNumberVO.Property(lotNumberVO => lotNumberVO.IsNew)
                    .IsRequired()
                    .HasColumnName("IsNew")
                    .HasColumnType("boolean");

            });

            builder.OwnsOne(item => item.Par, parVO =>
            {
                parVO.Property(parVO => parVO.Warning)
                    .IsRequired()
                    .HasColumnName("WarningThreshold")
                    .HasColumnType("int");
                parVO.Property(parVO => parVO.Critical)
                    .IsRequired()
                    .HasColumnName("CriticalThreshold")
                    .HasColumnType("int");
            });

            builder.HasOne(i => i.Department)
                .WithMany(d => d.Items)
                .HasForeignKey(i => i.DepartmentId);

        }
    }
}
