using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DeliveryRental.Domain.Entities;

namespace DeliveryRental.Infrastructure.Data.Configurations
{
    public class MotorcycleConfiguration : IEntityTypeConfiguration<Motorcycle>
    {
        public void Configure(EntityTypeBuilder<Motorcycle> builder)
        {
            builder.ToTable("motorcycles");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Year)
                   .IsRequired();

            builder.Property(x => x.Model)
                   .IsRequired()
                   .HasMaxLength(60);

            builder.Property(x => x.Plate)
                   .IsRequired()
                   .HasMaxLength(10);

            builder.HasIndex(x => x.Plate).IsUnique();
        }
    }
}

