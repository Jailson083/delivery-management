using Application.Interfaces.Repositories;
using DeliveryRental.Application.Services;
using DeliveryRental.Domain.Entities;
using DeliveryRental.Domain.Enums;
using Microsoft.Extensions.Logging;
using Moq;


namespace DeliveryRental.Tests.UnitTests.Services
{
    public class DeliveryDriverServiceTests
    {
        private readonly Mock<IDeliveryDriverRepository> _repositoryMock;
        private readonly Mock<ILogger<DeliveryDriverService>> _loggerMock;
        private readonly DeliveryDriverService _service;

        public DeliveryDriverServiceTests()
        {
            _repositoryMock = new Mock<IDeliveryDriverRepository>();
            _loggerMock = new Mock<ILogger<DeliveryDriverService>>();
            _service = new DeliveryDriverService(_repositoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task CreateAsync_Should_Add_Driver()
        {
            // Arrange
            var request = new CreateDeliveryDriverRequest
            {
                Name = "John Doe",
                Cnpj = "12345678901",
                BirthDate = DateTime.UtcNow.AddYears(-30),
                CnhNumber = "CNH12345",
                CnhType = CnhType.A,
                CnhImageBase64 = Convert.ToBase64String(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) 
            };

            _repositoryMock.Setup(r => r.GetByCnpjAsync(request.Cnpj)).ReturnsAsync((DeliveryDriver?)null);
            _repositoryMock.Setup(r => r.GetByCnhNumberAsync(request.CnhNumber)).ReturnsAsync((DeliveryDriver?)null);

            // Act
            var result = await _service.CreateAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(request.Cnpj, result.Cnpj);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<DeliveryDriver>()), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_Should_Return_Drivers()
        {
            // Arrange
            var list = new List<DeliveryDriver>
            {
                new DeliveryDriver(Guid.NewGuid(), "Driver 1", "123", DateTime.UtcNow.AddYears(-25), "CNH1", CnhType.A, "path1.png"),
                new DeliveryDriver(Guid.NewGuid(), "Driver 2", "456", DateTime.UtcNow.AddYears(-35), "CNH2", CnhType.APlusB, "path2.png")
            };

            _repositoryMock.Setup(r => r.GetAllAsync()).ReturnsAsync(list);

            // Act
            var result = await _service.GetAllAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Driver_WhenFound()
        {
            // Arrange
            var driverId = Guid.NewGuid();
            var driver = new DeliveryDriver(driverId, "John", "123", DateTime.UtcNow.AddYears(-28), "CNH123", CnhType.A, "img.png");

            _repositoryMock.Setup(r => r.GetByIdAsync(driverId)).ReturnsAsync(driver);

            // Act
            var result = await _service.GetByIdAsync(driverId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(driverId, result!.Id);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Null_WhenNotFound()
        {
            // Arrange
            var driverId = Guid.NewGuid();
            _repositoryMock.Setup(r => r.GetByIdAsync(driverId)).ReturnsAsync((DeliveryDriver?)null);

            // Act
            var result = await _service.GetByIdAsync(driverId);

            // Assert
            Assert.Null(result);
        }
    }
}
