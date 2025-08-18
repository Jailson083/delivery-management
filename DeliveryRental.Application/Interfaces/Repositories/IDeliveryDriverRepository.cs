using DeliveryRental.Domain.Entities;

namespace Application.Interfaces.Repositories
{
    public interface IDeliveryDriverRepository
    {
        Task AddAsync(DeliveryDriver driver);
        Task<DeliveryDriver?> GetByIdAsync(Guid id);
        Task<DeliveryDriver?> GetByCnpjAsync(string cnpj);
        Task<IEnumerable<DeliveryDriver>> GetAllAsync();

        Task<DeliveryDriver?> GetByCnhNumberAsync(string cnhNumber);
    }
}

