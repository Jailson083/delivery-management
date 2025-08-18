using DeliveryRental.Application.DTOs.Rentals;
using DeliveryRental.Domain.Entities;

namespace DeliveryRental.Domain.Interfaces
{
    public interface IRentalContractService
    {
        Task<RentalContract> CreateAsync(Guid driverId, Guid motorcycleId, DateTime startDate, RentalPlan plan);
        Task<RentalContract> FinalizeAsync(Guid contractId, DateTime returnDate);

        Task<RentalContractResponse?> GetByIdAsync(Guid id);

    }
}

