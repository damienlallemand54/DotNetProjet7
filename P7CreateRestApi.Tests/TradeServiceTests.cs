using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Tests
{
    public class TradeServiceTests
    {
        private readonly Mock<IRepository<Trade>> _mockRepository;
        private readonly TradeService _tradeService;

        public TradeServiceTests()
        {
            _mockRepository = new Mock<IRepository<Trade>>();
            _tradeService = new TradeService(_mockRepository.Object);
        }

        [Fact]
        public async Task Add_ShouldCallRepositoryAdd_AndSetCreationDate()
        {
            // Arrange
            var dto = new TradeCreateDTO { Account = "TradeAcc", BuyQuantity = 100.0 };

            // Act
            await _tradeService.Add(dto);

            // Assert
            _mockRepository.Verify(r => r.Add(It.Is<Trade>(t =>
                t.Account == dto.Account &&
                t.CreationDate != default(DateTime)
            )), Times.Once);
        }

        [Fact]
        public async Task FindAll_ShouldReturnListOfReadDTOs()
        {
            // Arrange
            var entities = new List<Trade>
            {
                new Trade { TradeId = 1, Account = "Acc1" },
                new Trade { TradeId = 2, Account = "Acc2" }
            };
            _mockRepository.Setup(r => r.FindAll()).ReturnsAsync(entities);

            // Act
            var result = await _tradeService.FindAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.IsType<TradeReadDTO>(result[0]);
        }

        [Fact]
        public async Task FindById_ShouldReturnReadDTO_WhenExists()
        {
            // Arrange
            var entity = new Trade { TradeId = 1, Account = "Acc1" };
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(entity);

            // Act
            var result = await _tradeService.FindById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Acc1", result.Account);
        }

        [Fact]
        public async Task Update_ShouldUpdateFields_AndSetRevisionDate()
        {
            // Arrange
            var existingEntity = new Trade { TradeId = 1, Account = "Old" };
            var updateDto = new TradeUpdateDTO { Account = "New", BuyQuantity = 50.0 };

            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(existingEntity);

            // Act
            await _tradeService.Update(1, updateDto);

            // Assert
            _mockRepository.Verify(r => r.Update(1, It.Is<Trade>(t =>
                t.Account == "New" &&
                t.RevisionDate != null
            )), Times.Once);
        }

        [Fact]
        public async Task Update_ShouldThrowException_WhenIdInvalid()
        {
            // Arrange
            _mockRepository.Setup(r => r.FindById(99)).ReturnsAsync((Trade?)null);
            var dto = new TradeUpdateDTO { Account = "Test" };

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _tradeService.Update(99, dto));
        }

        [Fact]
        public async Task Delete_ShouldCallRepository_WhenExists()
        {
            // Arrange
            var entity = new Trade { TradeId = 1 };
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(entity);

            // Act
            await _tradeService.Delete(1);

            // Assert
            _mockRepository.Verify(r => r.Delete(1), Times.Once);
        }

        [Fact]
        public async Task Delete_ShouldThrowKeyNotFoundException_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.FindById(99)).ReturnsAsync((Trade?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _tradeService.Delete(99));
        }
    }
}