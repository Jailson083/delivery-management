using Application.DTOs.Requests;
using Application.Interfaces.Repositories;
using DeliveryRental.Application.Services;
using DeliveryRental.Domain.Entities;
using DeliveryRental.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace DeliveryRental.Tests.UnitTests.Services
{
    public class MotorcycleServiceTests
    {
        private readonly Mock<IMotorcycleRepository> _repositoryMock;
        private readonly Mock<IMessageBus> _busMock;
        private readonly Mock<ILogger<MotorcycleService>> _loggerMock;
        private readonly MotorcycleService _service;

        public MotorcycleServiceTests()
        {
            _repositoryMock = new Mock<IMotorcycleRepository>();
            _busMock = new Mock<IMessageBus>();
            _loggerMock = new Mock<ILogger<MotorcycleService>>();
            _service = new MotorcycleService(_repositoryMock.Object, _busMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Motorcycle_WhenFound()
        {
            var id = Guid.NewGuid();
            var entity = new Motorcycle(id, "ID123", 2022, "Honda CG", "ABC1234");

            _repositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(entity);

            var result = await _service.GetByIdAsync(id);

            Assert.NotNull(result);
            Assert.Equal("ABC1234", result!.Plate);
        }

        [Fact]
        public async Task GetByIdAsync_Should_Return_Null_WhenNotFound()
        {
            _repositoryMock.Setup(r => r.GetByIdAsync(It.IsAny<Guid>()))
                .ReturnsAsync((Motorcycle?)null);

            var result = await _service.GetByIdAsync(Guid.NewGuid());

            Assert.Null(result);
        }

        [Fact]
        public async Task GetAllAsync_Should_Return_List()
        {
            var list = new List<Motorcycle>
            {
                new Motorcycle(Guid.NewGuid(), "ID1", 2020, "Yamaha", "AAA1234"),
                new Motorcycle(Guid.NewGuid(), "ID2", 2021, "Honda", "BBB5678"),
            };

            _repositoryMock.Setup(r => r.GetAllAsync(null)).ReturnsAsync(list);

            var result = await _service.GetAllAsync();

            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task CreateAsync_Should_Add_Motorcycle()
        {
            var request = new CreateMotorcycleRequest
            {
                Identifier = "MOTO-1",
                Year = 2023,
                Model = "Honda CG",
                Plate = "XYZ1234"
            };

            _repositoryMock.Setup(r => r.GetByPlateAsync(It.IsAny<string>()))
                .ReturnsAsync((Motorcycle?)null);

            var result = await _service.CreateAsync(request);

            Assert.NotNull(result);
            Assert.Equal("XYZ1234", result.Plate);
            _repositoryMock.Verify(r => r.AddAsync(It.IsAny<Motorcycle>()), Times.Once);
            _busMock.Verify(b => b.PublishAsync("motorcycle.created", It.IsAny<object>()), Times.Once);
        }

        [Fact]
        public async Task UpdatePlateAsync_Should_Update_WhenValid()
        {
            var id = Guid.NewGuid();
            var moto = new Motorcycle(id, "ID1", 2020, "Yamaha", "AAA1234");

            _repositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(moto);
            _repositoryMock.Setup(r => r.GetByPlateAsync("BBB5678")).ReturnsAsync((Motorcycle?)null);

            await _service.UpdatePlateAsync(id, new UpdateMotorcyclePlateRequest { NewPlate = "BBB5678" });

            _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Motorcycle>()), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_Should_Delete_WhenNoRentals()
        {
            var id = Guid.NewGuid();
            var moto = new Motorcycle(id, "ID1", 2020, "Yamaha", "AAA1234");

            _repositoryMock.Setup(r => r.GetByIdAsync(id)).ReturnsAsync(moto);
            _repositoryMock.Setup(r => r.HasAnyRentalsAsync(id)).ReturnsAsync(false);

            var result = await _service.DeleteAsync(id);

            Assert.True(result);
            _repositoryMock.Verify(r => r.DeleteAsync(moto), Times.Once);
        }

        [Fact]
        public async Task GetByPlateAsync_Should_Return_Motorcycle_WhenFound()
        {
            var moto = new Motorcycle(Guid.NewGuid(), "ID1", 2020, "Honda", "XYZ1234");

            _repositoryMock.Setup(r => r.GetByPlateAsync("XYZ1234")).ReturnsAsync(moto);

            var result = await _service.GetByPlateAsync("XYZ1234");

            Assert.NotNull(result);
            Assert.Equal("XYZ1234", result!.Plate);
        }

        [Fact]
        public async Task GetByPlateAsync_Should_Return_Null_WhenNotFound()
        {
            _repositoryMock.Setup(r => r.GetByPlateAsync("NOTFOUND")).ReturnsAsync((Motorcycle?)null);

            var result = await _service.GetByPlateAsync("NOTFOUND");

            Assert.Null(result);
        }
    }
}
