using Application.Interfaces.Repositories;
using DeliveryRental.Application.DTOs.DeliveryDrivers;
using DeliveryRental.Application.Interfaces.Services;
using DeliveryRental.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace DeliveryRental.Application.Services
{
    public class DeliveryDriverService : IDeliveryDriverService
    {
        private readonly IDeliveryDriverRepository _repository;
        private readonly ILogger<DeliveryDriverService> _logger;

        public DeliveryDriverService(IDeliveryDriverRepository repository, ILogger<DeliveryDriverService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<DeliveryDriverResponse> CreateAsync(CreateDeliveryDriverRequest request)
        {
            _logger.LogInformation("Attempting to create a new delivery driver with CNPJ {Cnpj}", request.Cnpj);

            var exists = await _repository.GetByCnpjAsync(request.Cnpj);
            if (exists != null)
            {
                _logger.LogWarning("CNPJ {Cnpj} already exists.", request.Cnpj);
                throw new InvalidOperationException("CNPJ already registered.");
            }

            var cnhExists = await _repository.GetByCnhNumberAsync(request.CnhNumber);
            if (cnhExists != null)
            {
                _logger.LogWarning("CNH number {CnhNumber} already exists.", request.CnhNumber);
                throw new InvalidOperationException("CNH number already registered.");
            }

            var imagePath = SaveCnhImage(request.CnhImageBase64, Guid.NewGuid().ToString());

            var driver = new DeliveryDriver(
                Guid.NewGuid(),
                request.Name,
                request.Cnpj,
                request.BirthDate.ToUniversalTime(),
                request.CnhNumber,
                request.CnhType,
                imagePath
            );

            await _repository.AddAsync(driver);

            _logger.LogInformation("Delivery driver {DriverId} created successfully.", driver.Id);

            return new DeliveryDriverResponse
            {
                Id = driver.Id,
                Name = driver.Name,
                Cnpj = driver.Cnpj,
                BirthDate = driver.BirthDate,
                CnhNumber = driver.CnhNumber,
                CnhType = driver.CnhType.ToString(),
                CnhImagePath = driver.CnhImagePath
            };
        }

        public async Task<IEnumerable<DeliveryDriverResponse>> GetAllAsync()
        {
            _logger.LogInformation("Fetching all delivery drivers.");

            var list = await _repository.GetAllAsync();

            _logger.LogInformation("{Count} drivers found.", list.Count());

            return list.Select(x => new DeliveryDriverResponse
            {
                Id = x.Id,
                Name = x.Name,
                Cnpj = x.Cnpj,
                BirthDate = x.BirthDate,
                CnhNumber = x.CnhNumber,
                CnhType = x.CnhType.ToString(),
                CnhImagePath = x.CnhImagePath
            });
        }

        public async Task<DeliveryDriverResponse?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Fetching delivery driver by ID: {Id}", id);

            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
            {
                _logger.LogWarning("Driver not found for ID: {Id}", id);
                return null;
            }

            return new DeliveryDriverResponse
            {
                Id = entity.Id,
                Name = entity.Name,
                Cnpj = entity.Cnpj,
                BirthDate = entity.BirthDate,
                CnhNumber = entity.CnhNumber,
                CnhType = entity.CnhType.ToString(),
                CnhImagePath = entity.CnhImagePath
            };
        }

        private string SaveCnhImage(string base64, string driverId)
        {
            _logger.LogInformation("Saving CNH image for driver {DriverId}", driverId);

            if (base64.Contains(","))
                base64 = base64.Split(',')[1];

            base64 = base64.Replace("...", "").Trim();

            var folderPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "cnh");
            Directory.CreateDirectory(folderPath);

            var fileBytes = Convert.FromBase64String(base64);

            string extension = "";
            if (fileBytes.Take(8).SequenceEqual(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }))
                extension = ".png";
            else if (fileBytes.Take(2).SequenceEqual(new byte[] { 66, 77 }))
                extension = ".bmp";
            else
            {
                _logger.LogError("Invalid image format received for driver {DriverId}", driverId);
                throw new ArgumentException("Invalid image format. Only PNG and BMP are allowed.");
            }

            var fileName = $"{driverId}{extension}";
            var fullPath = Path.Combine(folderPath, fileName);
            File.WriteAllBytes(fullPath, fileBytes);

            _logger.LogInformation("CNH image saved at {Path}", fullPath);

            return $"/uploads/cnh/{fileName}";
        }
    }
}
