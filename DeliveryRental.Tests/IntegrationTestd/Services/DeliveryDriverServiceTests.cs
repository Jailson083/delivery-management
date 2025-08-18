using Application.Interfaces.Repositories;
using DeliveryRental.Application.Services;
using DeliveryRental.Domain.Entities;
using DeliveryRental.Domain.Enums;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace DeliveryRental.Tests.IntegrationTestd.Services
{
    public class DeliveryDriverServiceTests
    {
        private readonly Mock<IDeliveryDriverRepository> _repoMock;
        private readonly DeliveryDriverService _service;

        public DeliveryDriverServiceTests()
        {
            _repoMock = new Mock<IDeliveryDriverRepository>();
            _service = new DeliveryDriverService(
                _repoMock.Object,
                NullLogger<DeliveryDriverService>.Instance
            );
        }

        [Fact]
        public async Task CreateAsync_Should_Create_Driver()
        {
            // Arrange
            var request = new CreateDeliveryDriverRequest
            {
                Name = "Test Driver",
                Cnpj = "12345678901234",
                BirthDate = DateTime.UtcNow.AddYears(-25),
                CnhNumber = "12345678901",
                CnhType = CnhType.A,
                CnhImageBase64 = Convert.ToBase64String(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }) // PNG header
            };

            _repoMock.Setup(r => r.GetByCnpjAsync(request.Cnpj)).ReturnsAsync((DeliveryDriver?)null);
            _repoMock.Setup(r => r.GetByCnhNumberAsync(request.CnhNumber)).ReturnsAsync((DeliveryDriver?)null);
            _repoMock.Setup(r => r.AddAsync(It.IsAny<DeliveryDriver>())).Returns(Task.CompletedTask);

            // Act
            var response = await _service.CreateAsync(request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(request.Name, response.Name);
            Assert.Equal(request.Cnpj, response.Cnpj);
            Assert.Equal(request.CnhNumber, response.CnhNumber);
            _repoMock.Verify(r => r.AddAsync(It.IsAny<DeliveryDriver>()), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Driver()
        {
            // Arrange
            var id = Guid.NewGuid();
            var driver = new DeliveryDriver(id, "Test Driver", "12345678901234", DateTime.UtcNow.AddYears(-25), "12345678901", CnhType.A, "cnh.png");
            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(driver);

            // Act
            var response = await _service.GetByIdAsync(id);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(id, response.Id);
            Assert.Equal("Test Driver", response.Name);
        }
        [Fact]
        public async Task GetAllAsync_Should_Return_List_Of_Drivers()
        {
            // Arrange
            var drivers = new List<DeliveryDriver>
    {
        new DeliveryDriver(Guid.NewGuid(), "Driver 1", "12345678900001", DateTime.UtcNow.AddYears(-30), "11111111111", CnhType.A, "cnh1.png"),
        new DeliveryDriver(Guid.NewGuid(), "Driver 2", "12345678900002", DateTime.UtcNow.AddYears(-28), "22222222222", CnhType.APlusB, "cnh2.png")
    };

            _repoMock.Setup(r => r.GetAllAsync()).ReturnsAsync(drivers);

            // Act
            var result = (await _service.GetAllAsync()).ToList(); 

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

    }
}
