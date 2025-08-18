using Application.DTOs.Messages;
using Application.DTOs.Motorcycles;
using Application.DTOs.Requests;
using Application.Interfaces.Repositories;
using DeliveryRental.Application.Exceptions;
using DeliveryRental.Domain.Entities;
using DeliveryRental.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace DeliveryRental.Application.Services
{
    public class MotorcycleService : IMotorcycleService
    {
        private readonly IMotorcycleRepository _motorcycleRepository;
        private readonly IMessageBus _messageBus;
        private readonly ILogger<MotorcycleService> _logger;

        public MotorcycleService(IMotorcycleRepository motorcycleRepository, IMessageBus messageBus, ILogger<MotorcycleService> logger)
        {
            _motorcycleRepository = motorcycleRepository;
            _messageBus = messageBus;
            _logger = logger;
        }

        public async Task<MotorcycleResponse?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Fetching motorcycle with ID: {Id}", id);

            var moto = await _motorcycleRepository.GetByIdAsync(id);
            if (moto == null)
            {
                _logger.LogWarning("Motorcycle not found for ID: {Id}", id);
                return null;
            }

            return new MotorcycleResponse
            {
                Id = moto.Id,
                Model = moto.Model,
                Year = moto.Year,
                Plate = moto.Plate
            };
        }

        public async Task<IEnumerable<MotorcycleResponse>> GetAllAsync(string? plateFilter = null)
        {
            _logger.LogInformation("Fetching all motorcycles. Plate filter: {Filter}", plateFilter ?? "None");

            var list = await _motorcycleRepository.GetAllAsync(plateFilter);

            _logger.LogInformation("{Count} motorcycles found.", list.Count());

            return list.Select(m => new MotorcycleResponse
            {
                Id = m.Id,
                Model = m.Model,
                Year = m.Year,
                Plate = m.Plate
            });
        }

        public async Task<MotorcycleResponse> CreateAsync(CreateMotorcycleRequest request)
        {
            _logger.LogInformation("Creating motorcycle with plate: {Plate}", request.Plate);

            var normalizedPlate = request.Plate.Trim().ToUpper();

            if (string.IsNullOrWhiteSpace(request.Model))
            {
                _logger.LogWarning("Invalid motorcycle model: {Model}", request.Model);
                throw new ArgumentException("Model cannot be empty.");
            }

            if (request.Year < 1900)
            {
                _logger.LogWarning("Invalid motorcycle year: {Year}", request.Year);
                throw new ArgumentException("Invalid year. Must be greater than 1900.");
            }

            if (string.IsNullOrWhiteSpace(request.Identifier))
            {
                _logger.LogWarning("Identifier is required but was null or empty.");
                throw new ArgumentException("Identifier cannot be empty.");
            }

            var exists = await _motorcycleRepository.GetByPlateAsync(normalizedPlate);
            if (exists != null)
            {
                _logger.LogWarning("Plate already exists: {Plate}", normalizedPlate);
                throw new ConflictException("Plate already exists.");
            }

            var entity = new Motorcycle(
                Guid.NewGuid(),
                request.Identifier.Trim(),
                request.Year,
                request.Model.Trim(),
                normalizedPlate
            );

            await _motorcycleRepository.AddAsync(entity);

            _logger.LogInformation("Motorcycle {Id} created. Publishing to message bus.", entity.Id);

            await _messageBus.PublishAsync("motorcycle.created", new MotorcycleCreatedEvent
            {
                Id = entity.Id,
                Identifier = entity.Identifier,  
                Year = entity.Year,
                Model = entity.Model,
                Plate = entity.Plate
            });

            return new MotorcycleResponse
            {
                Id = entity.Id,
                Identifier = entity.Identifier, 
                Model = entity.Model,
                Year = entity.Year,
                Plate = entity.Plate
            };
        }

        public async Task UpdatePlateAsync(Guid id, UpdateMotorcyclePlateRequest request)
        {
            var newPlate = request.NewPlate.Trim().ToUpper();

            _logger.LogInformation("Updating plate for motorcycle ID: {Id} to {NewPlate}", id, newPlate);

            var entity = await _motorcycleRepository.GetByIdAsync(id);
            if (entity == null)
            {
                _logger.LogWarning("Motorcycle not found for ID: {Id}", id);
                throw new KeyNotFoundException("Motorcycle not found.");
            }

            var exists = await _motorcycleRepository.GetByPlateAsync(newPlate);
            if (exists != null && exists.Id != id)
            {
                _logger.LogWarning("Plate already exists: {Plate}", newPlate);
                throw new ConflictException("Plate already exists.");
            }

            entity.UpdatePlate(newPlate);
            await _motorcycleRepository.UpdateAsync(entity);

            _logger.LogInformation("Plate updated successfully for motorcycle ID: {Id}", id);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            _logger.LogInformation("Attempting to delete motorcycle ID: {Id}", id);

            var entity = await _motorcycleRepository.GetByIdAsync(id);
            if (entity == null)
            {
                _logger.LogWarning("Motorcycle not found for deletion. ID: {Id}", id);
                return false;
            }

            var hasAnyRentals = await _motorcycleRepository.HasAnyRentalsAsync(id);
            if (hasAnyRentals)
            {
                _logger.LogError("Cannot delete motorcycle with rentals (active or past). ID: {Id}", id);
                throw new InvalidOperationException("Cannot delete motorcycle with rentals.");
            }

            await _motorcycleRepository.DeleteAsync(entity);

            _logger.LogInformation("Motorcycle ID: {Id} deleted successfully.", id);
            return true;
        }

        public async Task<MotorcycleResponse?> GetByPlateAsync(string plate)
        {
            _logger.LogInformation("Fetching motorcycle by plate: {Plate}", plate);

            var moto = await _motorcycleRepository.GetByPlateAsync(plate);
            if (moto == null)
            {
                _logger.LogWarning("Motorcycle not found for plate: {Plate}", plate);
                return null;
            }

            return new MotorcycleResponse
            {
                Id = moto.Id,
                Model = moto.Model,
                Year = moto.Year,
                Plate = moto.Plate
            };
        }
    }
}
