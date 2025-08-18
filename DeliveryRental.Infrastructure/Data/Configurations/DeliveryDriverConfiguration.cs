using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DeliveryRental.Domain.Entities;

namespace DeliveryRental.Infrastructure.Data.Configurations
{
    public class DeliveryDriverConfiguration : IEntityTypeConfiguration<DeliveryDriver>
    {
        public void Configure(EntityTypeBuilder<DeliveryDriver> builder)
        {
            builder.ToTable("delivery_drivers");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Name)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.Cnpj)
                   .IsRequired()
                   .HasMaxLength(14);

            builder.Property(x => x.BirthDate)
                   .IsRequired();

            builder.Property(x => x.CnhNumber)
                   .IsRequired()
                   .HasMaxLength(11);

            builder.Property(x => x.CnhType)          
                   .IsRequired()
                   .HasConversion<int>();             

            builder.Property(x => x.CnhImagePath)
                   .HasMaxLength(256);

            builder.HasIndex(x => x.Cnpj).IsUnique();
            builder.HasIndex(x => x.CnhNumber).IsUnique();
        }
    }
}
