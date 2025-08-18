using DeliveryRental.Application.DTOs.DeliveryDrivers;

namespace DeliveryRental.Application.Interfaces.Services
{
    public interface IDeliveryDriverService
    {
        Task<DeliveryDriverResponse> CreateAsync(CreateDeliveryDriverRequest request);
        Task<IEnumerable<DeliveryDriverResponse>> GetAllAsync();
        Task<DeliveryDriverResponse?> GetByIdAsync(Guid id);
    }
}

