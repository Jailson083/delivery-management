using Application.Interfaces.Repositories;
using DeliveryRental.Application.Services;
using DeliveryRental.Domain.Entities;
using DeliveryRental.Domain.Enums;
using DeliveryRental.Domain.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace DeliveryRental.Tests.IntegrationTestd.Services
{
    public class RentalContractServiceTests
    {
        private readonly Mock<IRentalContractRepository> _rentalRepoMock;
        private readonly Mock<IDeliveryDriverRepository> _driverRepoMock;
        private readonly RentalContractService _service;

        public RentalContractServiceTests()
        {
            _rentalRepoMock = new Mock<IRentalContractRepository>();
            _driverRepoMock = new Mock<IDeliveryDriverRepository>();

            _service = new RentalContractService(
                _rentalRepoMock.Object,
                _driverRepoMock.Object,
                NullLogger<RentalContractService>.Instance
            );
        }

        [Fact]
        public async Task CreateAsync_Should_Create_RentalContract()
        {
            // Arrange
            var driverId = Guid.NewGuid();
            var motorcycleId = Guid.NewGuid();

            var driver = new DeliveryDriver(
      driverId,
      "Test Driver",              
      "12345678901234",           
      DateTime.UtcNow.AddYears(-30),
      "12345678901",              
      CnhType.A,                  
      "cnh-test.png"              
  );

            _driverRepoMock.Setup(r => r.GetByIdAsync(driverId)).ReturnsAsync(driver);
            _rentalRepoMock.Setup(r => r.HasActiveContractForMotorcycle(motorcycleId)).ReturnsAsync(false);

            // Act
            var contract = await _service.CreateAsync(driverId, motorcycleId, DateTime.UtcNow, RentalPlan.SevenDays);

            // Assert
            Assert.NotNull(contract);
            Assert.Equal(driverId, contract.DeliveryDriverId);
            Assert.Equal(motorcycleId, contract.MotorcycleId);
            Assert.Equal(RentalPlan.SevenDays, contract.Plan);

            _rentalRepoMock.Verify(r => r.AddAsync(It.IsAny<RentalContract>()), Times.Once);
        }

        [Fact]
        public async Task FinalizeAsync_Should_Finalize_Contract_And_Set_TotalCost()
        {
            // Arrange
            var contractId = Guid.NewGuid();
            var driverId = Guid.NewGuid();
            var motorcycleId = Guid.NewGuid();

            var contract = new RentalContract(
                contractId,
                driverId,
                motorcycleId,
                DateTime.UtcNow.Date, 
                RentalPlan.SevenDays    
            );
            contract.SetExpectedEndDate(contract.StartDate.AddDays(7));

            _rentalRepoMock.Setup(r => r.GetByIdAsync(contractId)).ReturnsAsync(contract);
            _rentalRepoMock.Setup(r => r.UpdateAsync(It.IsAny<RentalContract>())).Returns(Task.CompletedTask);

            var returnDate = contract.StartDate.AddDays(7); 

            // Act
            var finalizedContract = await _service.FinalizeAsync(contractId, returnDate);

            // Assert
            Assert.NotNull(finalizedContract);
            Assert.Equal(contractId, finalizedContract.Id);
            Assert.NotNull(finalizedContract.EndDate);
            Assert.True(finalizedContract.TotalCost > 0); 
            _rentalRepoMock.Verify(r => r.UpdateAsync(It.IsAny<RentalContract>()), Times.Once);
        }


        [Fact]
        public async Task GetByIdAsync_Should_Return_RentalContractResponse()
        {
            // Arrange
            var contractId = Guid.NewGuid();
            var contract = new RentalContract(contractId, Guid.NewGuid(), Guid.NewGuid(), DateTime.UtcNow, RentalPlan.SevenDays);
            contract.SetExpectedEndDate(contract.StartDate.AddDays(7));

            _rentalRepoMock.Setup(r => r.GetByIdAsync(contractId)).ReturnsAsync(contract);

            // Act
            var response = await _service.GetByIdAsync(contractId);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(contractId, response.Id);
            Assert.Equal(RentalPlan.SevenDays, response.Plan);
        }
    }
}
