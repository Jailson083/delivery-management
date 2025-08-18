using Application.Interfaces.Repositories;
using DeliveryRental.Application.Services;
using DeliveryRental.Domain.Entities;
using DeliveryRental.Domain.Enums;
using DeliveryRental.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace DeliveryRental.Tests.UnitTests.Services
{
    public class RentalContractServiceTests
    {
        private readonly Mock<IRentalContractRepository> _repositoryMock;
        private readonly Mock<IDeliveryDriverRepository> _driverRepositoryMock;
        private readonly Mock<ILogger<RentalContractService>> _loggerMock;
        private readonly RentalContractService _service;

        public RentalContractServiceTests()
        {
            _repositoryMock = new Mock<IRentalContractRepository>();
            _driverRepositoryMock = new Mock<IDeliveryDriverRepository>();
            _loggerMock = new Mock<ILogger<RentalContractService>>();

            _service = new RentalContractService(
                _repositoryMock.Object,
                _driverRepositoryMock.Object,
                _loggerMock.Object
            );
        }

        [Fact]
        public async Task CreateAsync_ShouldReturnContract_WhenValid()
        {
            // Arrange
            var driverId = Guid.NewGuid();
            var motoId = Guid.NewGuid();

            var driver = new DeliveryDriver(
                driverId,
                "John Doe",
                "12345678901",
                DateTime.UtcNow.AddYears(-30),
                "CNH12345",
                CnhType.A,
                "cnh-image.png"
            );

            _driverRepositoryMock.Setup(r => r.GetByIdAsync(driverId))
                .ReturnsAsync(driver);

            _repositoryMock.Setup(r => r.HasActiveContractForMotorcycle(motoId))
                .ReturnsAsync(false);

            // Act
            var result = await _service.CreateAsync(driverId, motoId, DateTime.UtcNow, RentalPlan.SevenDays);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(driverId, result.DeliveryDriverId);
            Assert.Equal(motoId, result.MotorcycleId);
            Assert.Equal(RentalPlan.SevenDays, result.Plan);

            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<RentalContract>()), Times.Once);
        }


        [Fact]
        public async Task FinalizeAsync_ShouldSetEndDate_WhenContractExists()
        {
            // Arrange
            var contractId = Guid.NewGuid();
            var contract = new RentalContract(contractId, Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow, RentalPlan.SevenDays);

            _repositoryMock.Setup(r => r.GetByIdAsync(contractId)).ReturnsAsync(contract);

            // Act
            var result = await _service.FinalizeAsync(contractId, DateTime.UtcNow.AddDays(5));

            // Assert
            Assert.NotNull(result.EndDate);
            _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<RentalContract>()), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnResponse_WhenContractExists()
        {
            // Arrange
            var contractId = Guid.NewGuid();
            var contract = new RentalContract(contractId, Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow, RentalPlan.SevenDays);

            _repositoryMock.Setup(r => r.GetByIdAsync(contractId)).ReturnsAsync(contract);

            // Act
            var result = await _service.GetByIdAsync(contractId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(contractId, result.Id);
        }
    }
}