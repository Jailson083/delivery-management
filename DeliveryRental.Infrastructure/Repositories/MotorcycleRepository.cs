using Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using DeliveryRental.Domain.Entities;
using DeliveryRental.Infrastructure.Data;

namespace DeliveryRental.Infrastructure.Repositories
{
    public class MotorcycleRepository : IMotorcycleRepository
    {
        private readonly DeliveryRentalDbContext _context;

        public MotorcycleRepository(DeliveryRentalDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Motorcycle motorcycle)
        {
            await _context.Motorcycles.AddAsync(motorcycle);
            await _context.SaveChangesAsync();
        }

        public async Task<Motorcycle?> GetByIdAsync(Guid id)
        {
            return await _context.Motorcycles.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Motorcycle?> GetByPlateAsync(string plate)
        {
            return await _context.Motorcycles.FirstOrDefaultAsync(x => x.Plate == plate);
        }

        public async Task<IEnumerable<Motorcycle>> GetAllAsync(string? plateFilter = null)
        {
            var query = _context.Motorcycles.AsQueryable();

            if (!string.IsNullOrWhiteSpace(plateFilter))
                query = query.Where(x => x.Plate.Contains(plateFilter));

            return await query.ToListAsync();
        }

        public async Task UpdateAsync(Motorcycle motorcycle)
        {
            _context.Motorcycles.Update(motorcycle);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Motorcycle motorcycle)
        {
            _context.Motorcycles.Remove(motorcycle);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> HasActiveRentalsAsync(Guid motorcycleId)
        {
            return await _context.RentalContracts
                .AnyAsync(r =>
                    r.MotorcycleId == motorcycleId &&
                    (!r.EndDate.HasValue || r.EndDate > DateTime.UtcNow)
                );
        }

        public async Task<bool> HasAnyRentalsAsync(Guid motorcycleId)
        {
            return await _context.RentalContracts
                .AnyAsync(r => r.MotorcycleId == motorcycleId);
        }


    }
}
