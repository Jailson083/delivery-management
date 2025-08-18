using Application.Interfaces.Repositories;
using DeliveryRental.Application.DTOs.Rentals;
using DeliveryRental.Domain.Entities;
using DeliveryRental.Domain.Enums;
using DeliveryRental.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace DeliveryRental.Application.Services
{
    public class RentalContractService : IRentalContractService
    {
        private readonly IRentalContractRepository _repository;
        private readonly IDeliveryDriverRepository _driverRepository;
        private readonly ILogger<RentalContractService> _logger;

        public RentalContractService(
            IRentalContractRepository repository,
            IDeliveryDriverRepository driverRepository,
            ILogger<RentalContractService> logger)
        {
            _repository = repository;
            _driverRepository = driverRepository;
            _logger = logger;
        }

        public async Task<RentalContract> CreateAsync(Guid driverId, Guid motorcycleId, DateTime ignoredStartDate, RentalPlan plan)
        {
            _logger.LogInformation("Creating rental contract for driver {DriverId} and motorcycle {MotorcycleId}", driverId, motorcycleId);

            var driver = await _driverRepository.GetByIdAsync(driverId);
            if (driver == null)
                throw new ArgumentException("Delivery driver not found.");

            if (driver.CnhType != CnhType.A && driver.CnhType != CnhType.APlusB)
                throw new InvalidOperationException("Driver is not allowed to rent motorcycles. CNH type must be A or A+B.");

            var hasActiveContract = await _repository.HasActiveContractForMotorcycle(motorcycleId);
            if (hasActiveContract)
                throw new InvalidOperationException("This motorcycle already has an active rental contract.");

            var startDate = DateTime.UtcNow.Date.AddDays(1); 
            int planDays = (int)plan;
            var expectedEndDate = startDate.AddDays(planDays);

            var contract = new RentalContract(Guid.NewGuid(), driverId, motorcycleId, startDate, plan);
            contract.SetExpectedEndDate(expectedEndDate);

            await _repository.AddAsync(contract);

            _logger.LogInformation("Rental contract {ContractId} created successfully", contract.Id);
            return contract;
        }

        public async Task<RentalContract> FinalizeAsync(Guid contractId, DateTime returnDate)
        {
            _logger.LogInformation("Finalizing rental contract {ContractId}", contractId);

            var contract = await _repository.GetByIdAsync(contractId);
            if (contract == null)
            {
                _logger.LogError("Rental contract not found: {ContractId}", contractId);
                throw new KeyNotFoundException("Rental contract not found");
            }

            if (returnDate.Kind == DateTimeKind.Unspecified)
                returnDate = DateTime.SpecifyKind(returnDate, DateTimeKind.Utc);
            else
                returnDate = returnDate.ToUniversalTime();

            contract.FinalizeRental(returnDate);
            await _repository.UpdateAsync(contract);

            _logger.LogInformation(
                "Rental contract {ContractId} finalized successfully with total cost {TotalCost}",
                contractId,
                contract.TotalCost
            );

            return contract;
        }


        public async Task<RentalContractResponse?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Fetching rental contract by ID {ContractId}", id);

            var contract = await _repository.GetByIdAsync(id);
            if (contract == null)
            {
                _logger.LogWarning("Rental contract not found for ID {ContractId}", id);
                return null;
            }

            return new RentalContractResponse
            {
                Id = contract.Id,
                DeliveryDriverId = contract.DeliveryDriverId,
                MotorcycleId = contract.MotorcycleId,
                StartDate = contract.StartDate,
                ExpectedEndDate = contract.ExpectedEndDate,
                EndDate = contract.EndDate,
                Plan = contract.Plan,
                TotalCost = contract.TotalCost
            };
        }
    }
}
