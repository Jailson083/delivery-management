using Microsoft.EntityFrameworkCore;
using DeliveryRental.Domain.Entities;

namespace DeliveryRental.Infrastructure.Data
{
    public class DeliveryRentalDbContext : DbContext
    {
        public DeliveryRentalDbContext(DbContextOptions<DeliveryRentalDbContext> options)
            : base(options)
        {
        }

        public DbSet<DeliveryDriver> DeliveryDrivers { get; set; }
        public DbSet<Motorcycle> Motorcycles { get; set; }
        public DbSet<RentalContract> RentalContracts { get; set; }
        public DbSet<MotorcycleNotification> MotorcycleNotifications { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(DeliveryRentalDbContext).Assembly);
            base.OnModelCreating(modelBuilder);
        }

    }
}
