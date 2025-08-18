using DeliveryRental.Domain.Entities;
using DeliveryRental.Domain.Interfaces;
using DeliveryRental.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeliveryRental.Infrastructure.Repositories
{
    public class RentalContractRepository : IRentalContractRepository
    {
        private readonly DeliveryRentalDbContext _context;

        public RentalContractRepository(DeliveryRentalDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(RentalContract rentalContract)
        {
            await _context.RentalContracts.AddAsync(rentalContract);
            await _context.SaveChangesAsync();
        }

        public async Task<RentalContract?> GetByIdAsync(Guid id)
        {
            return await _context.RentalContracts.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task UpdateAsync(RentalContract rentalContract)
        {
            _context.RentalContracts.Update(rentalContract);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasActiveContractForMotorcycle(Guid motorcycleId)
        {
            return await _context.RentalContracts
                .AnyAsync(c => c.MotorcycleId == motorcycleId && c.EndDate == null);
        }
    }
}
