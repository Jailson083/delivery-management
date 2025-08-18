using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using DeliveryRental.Domain.Entities;


namespace DeliveryRental.Infrastructure.Data.Configurations
{
    public class RentalContractConfiguration : IEntityTypeConfiguration<RentalContract>
    {
        public void Configure(EntityTypeBuilder<RentalContract> builder)
        {
            builder.ToTable("rental_contracts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Plan)
                   .IsRequired()
                   .HasConversion<int>();  

            builder.Property(x => x.StartDate).IsRequired();
            builder.Property(x => x.EndDate).IsRequired(false);

            builder.HasOne<DeliveryDriver>()
                   .WithMany()
                   .HasForeignKey(x => x.DeliveryDriverId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<Motorcycle>()
                   .WithMany()
                   .HasForeignKey(x => x.MotorcycleId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.MotorcycleId, x.StartDate });
        }
    }
}
