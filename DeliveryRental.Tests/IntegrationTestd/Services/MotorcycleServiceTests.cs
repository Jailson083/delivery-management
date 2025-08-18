using Application.DTOs.Requests;
using Application.Interfaces.Repositories;
using DeliveryRental.Application.Services;
using DeliveryRental.Domain.Entities;
using DeliveryRental.Domain.Interfaces;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace DeliveryRental.Tests.IntegrationTestd.Services
{
    public class MotorcycleServiceTests
    {
        private readonly Mock<IMotorcycleRepository> _repoMock;
        private readonly Mock<IMessageBus> _busMock;
        private readonly MotorcycleService _service;

        public MotorcycleServiceTests()
        {
            _repoMock = new Mock<IMotorcycleRepository>();
            _busMock = new Mock<IMessageBus>();

            _service = new MotorcycleService(
                _repoMock.Object,
                _busMock.Object,
                NullLogger<MotorcycleService>.Instance
            );
        }

        [Fact]
        public async Task CreateAsync_Should_Create_Motorcycle()
        {
            // Arrange
            var request = new CreateMotorcycleRequest
            {
                Identifier = "Moto123",
                Year = 2024,
                Model = "Honda CG",
                Plate = "ABC1234"
            };

            _repoMock.Setup(r => r.GetByPlateAsync(request.Plate)).ReturnsAsync((Motorcycle?)null);
            _repoMock.Setup(r => r.AddAsync(It.IsAny<Motorcycle>())).Returns(Task.CompletedTask);
            _busMock.Setup(b => b.PublishAsync("motorcycle.created", It.IsAny<object>())).Returns(Task.CompletedTask);

            // Act
            var response = await _service.CreateAsync(request);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(request.Identifier, response.Identifier);
            Assert.Equal(request.Plate.ToUpper(), response.Plate);
            _repoMock.Verify(r => r.AddAsync(It.IsAny<Motorcycle>()), Times.Once);
            _busMock.Verify(b => b.PublishAsync("motorcycle.created", It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Motorcycle()
        {
            // Arrange
            var id = Guid.NewGuid();
            var moto = new Motorcycle(id, "Moto123", 2024, "Honda CG", "ABC1234");
            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(moto);

            // Act
            var response = await _service.GetByIdAsync(id);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(id, response.Id);
            Assert.Equal("Honda CG", response.Model);
        }

        [Fact]
        public async Task GetAllAsync_Should_Return_List_Of_Motorcycles()
        {
            // Arrange
            var list = new List<Motorcycle>
            {
                new Motorcycle(Guid.NewGuid(), "Moto123", 2024, "Honda CG", "ABC1234"),
                new Motorcycle(Guid.NewGuid(), "Moto456", 2023, "Yamaha YBR", "XYZ9876")
            };

            _repoMock.Setup(r => r.GetAllAsync(null)).ReturnsAsync(list);

            // Act
            var result = (await _service.GetAllAsync()).ToList();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task UpdatePlateAsync_Should_Update_Plate()
        {
            // Arrange
            var id = Guid.NewGuid();
            var moto = new Motorcycle(id, "Moto123", 2024, "Honda CG", "ABC1234");

            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(moto);
            _repoMock.Setup(r => r.GetByPlateAsync("XYZ9876")).ReturnsAsync((Motorcycle?)null);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<Motorcycle>())).Returns(Task.CompletedTask);

            var request = new UpdateMotorcyclePlateRequest { NewPlate = "XYZ9876" };

            // Act
            await _service.UpdatePlateAsync(id, request);

            // Assert
            Assert.Equal("XYZ9876", moto.Plate);
            _repoMock.Verify(r => r.UpdateAsync(It.IsAny<Motorcycle>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_Should_Delete_When_No_Rentals()
        {
            // Arrange
            var id = Guid.NewGuid();
            var moto = new Motorcycle(id, "Moto123", 2024, "Honda CG", "ABC1234");

            _repoMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(moto);
            _repoMock.Setup(r => r.HasAnyRentalsAsync(id)).ReturnsAsync(false);
            _repoMock.Setup(r => r.DeleteAsync(moto)).Returns(Task.CompletedTask);

            // Act
            var result = await _service.DeleteAsync(id);

            // Assert
            Assert.True(result);
            _repoMock.Verify(r => r.DeleteAsync(moto), Times.Once);
        }

        [Fact]
        public async Task GetByPlateAsync_Should_Return_Motorcycle()
        {
            // Arrange
            var plate = "ABC1234";
            var moto = new Motorcycle(Guid.NewGuid(), "Moto123", 2024, "Honda CG", plate);
            _repoMock.Setup(r => r.GetByPlateAsync(plate)).ReturnsAsync(moto);

            // Act
            var response = await _service.GetByPlateAsync(plate);

            // Assert
            Assert.NotNull(response);
            Assert.Equal(plate, response.Plate);
        }
    }
}
