using IMS.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace IMS.Infrastructure.Configurations
{
    public class InstrumentConfiguration : IEntityTypeConfiguration<Instrument>
    {
        public void Configure(EntityTypeBuilder<Instrument> builder)
        {
            builder.ToTable("Instruments");
            builder.HasKey(nameof(Instrument.Id));

            builder.Property(instrument => instrument.Id)
                .IsRequired()
                .HasColumnType("uuid");
            
            builder.OwnsOne(instrument => instrument.Name, nameVO =>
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

        }
    }
}
