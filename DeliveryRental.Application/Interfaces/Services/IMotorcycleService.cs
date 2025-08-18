using Application.DTOs.Motorcycles;
using Application.DTOs.Requests;

public interface IMotorcycleService
{
    Task<MotorcycleResponse> GetByIdAsync(Guid id);
    Task<IEnumerable<MotorcycleResponse>> GetAllAsync(string? plateFilter = null);
    Task<MotorcycleResponse> CreateAsync(CreateMotorcycleRequest request);
    Task UpdatePlateAsync(Guid id, UpdateMotorcyclePlateRequest request);
    Task<bool> DeleteAsync(Guid id);

    Task<MotorcycleResponse?> GetByPlateAsync(string plate);

}



