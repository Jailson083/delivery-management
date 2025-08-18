using Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;
using DeliveryRental.Domain.Entities;
using DeliveryRental.Infrastructure.Data;

namespace DeliveryRental.Infrastructure.Repositories
{
    public class DeliveryDriverRepository : IDeliveryDriverRepository
    {
        private readonly DeliveryRentalDbContext _context;

        public DeliveryDriverRepository(DeliveryRentalDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(DeliveryDriver driver)
        {
            await _context.DeliveryDrivers.AddAsync(driver);
            await _context.SaveChangesAsync();
        }

        public async Task<DeliveryDriver?> GetByIdAsync(Guid id)
        {
            return await _context.DeliveryDrivers.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<DeliveryDriver?> GetByCnpjAsync(string cnpj)
        {
            return await _context.DeliveryDrivers.FirstOrDefaultAsync(x => x.Cnpj == cnpj);
        }

        public async Task<IEnumerable<DeliveryDriver>> GetAllAsync()
        {
            return await _context.DeliveryDrivers.ToListAsync();
        }

        public async Task<DeliveryDriver?> GetByCnhNumberAsync(string cnhNumber)
        {
            return await _context.DeliveryDrivers.FirstOrDefaultAsync(x => x.CnhNumber == cnhNumber);
        }

    }
}
