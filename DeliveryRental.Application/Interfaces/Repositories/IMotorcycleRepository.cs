using DeliveryRental.Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IMotorcycleRepository
    {
        Task<Motorcycle?> GetByIdAsync(Guid id);
        Task<Motorcycle?> GetByPlateAsync(string plate);
        Task<IEnumerable<Motorcycle>> GetAllAsync(string? plateFilter = null);
        Task AddAsync(Motorcycle motorcycle);
        Task UpdateAsync(Motorcycle motorcycle);
        Task DeleteAsync(Motorcycle motorcycle);
        
        Task<bool> HasActiveRentalsAsync(Guid motorcycleId);

        Task<bool> HasAnyRentalsAsync(Guid motorcycleId);
    }
}

