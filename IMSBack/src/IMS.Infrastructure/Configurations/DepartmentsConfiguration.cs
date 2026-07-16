using IMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Infrastructure.Configurations
{
    public class DepartmentsConfiguration : IEntityTypeConfiguration<Department>
    {
        public void Configure(EntityTypeBuilder<Department> builder)
        {
            builder.ToTable("Departments");
            builder.HasKey(nameof(Department.Id));

            builder.Property(d => d.Id)
                .IsRequired()
                .HasColumnType("uuid");

            builder.Ignore(d => d.Events);

            builder.OwnsOne(d => d.Name, n => {
                n.Property(vo => vo.Display)
                 .IsRequired()
                 .HasColumnName("DisplayName")
                 .HasColumnType("varchar");
                n.Property(vo => vo.Technical)
                 .IsRequired()
                 .HasColumnName("TechnicalName")
                 .HasColumnType("varchar");
            });

            builder.HasMany(department => department.Instruments)
                   .WithOne(instrument => instrument.Department);
            builder.HasMany(department => department.Items)
                   .WithOne();
        }
    }
}
