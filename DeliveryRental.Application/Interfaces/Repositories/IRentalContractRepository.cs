using DeliveryRental.Domain.Entities;

namespace DeliveryRental.Domain.Interfaces
{
    public interface IRentalContractRepository
    {
        Task AddAsync(RentalContract rentalContract);
        Task<RentalContract?> GetByIdAsync(Guid id);
        Task UpdateAsync(RentalContract rentalContract);

        Task<bool> HasActiveContractForMotorcycle(Guid motorcycleId);
    }
}


