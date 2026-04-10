using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Tests
{
    public class BidServiceTests
    {
        private readonly Mock<IRepository<BidList>> _mockRepository;
        private readonly BidService _bidService;

        public BidServiceTests()
        {
            _mockRepository = new Mock<IRepository<BidList>>();
            _bidService = new BidService(_mockRepository.Object);
        }

        [Fact]
        public async Task Add_ShouldCallRepositoryAdd_AndSetCreationDate()
        {
            // Arrange
            var dto = new BidListCreateDTO { Account = "TestAccount", BidQuantity = 10.5 };

            // Act
            await _bidService.Add(dto);

            // Assert
            _mockRepository.Verify(r => r.Add(It.Is<BidList>(b =>
                b.Account == dto.Account &&
                b.CreationDate != default(DateTime)
            )), Times.Once);
        }

        [Fact]
        public async Task FindAll_ShouldReturnListOfReadDTOs()
        {
            // Arrange
            var entities = new List<BidList>
            {
                new BidList { BidListId = 1, Account = "Acc1" },
                new BidList { BidListId = 2, Account = "Acc2" }
            };
            _mockRepository.Setup(r => r.FindAll()).ReturnsAsync(entities);

            // Act
            var result = await _bidService.FindAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.IsType<BidListReadDTO>(result[0]);
            Assert.Equal("Acc1", result[0].Account);
        }

        [Fact]
        public async Task FindById_ShouldReturnReadDTO_WhenExists()
        {
            // Arrange
            var entity = new BidList { BidListId = 1, Account = "Acc1" };
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(entity);

            // Act
            var result = await _bidService.FindById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.BidListId);
            Assert.Equal("Acc1", result.Account);
        }

        [Fact]
        public async Task Update_ShouldUpdateFields_AndSetRevisionDate()
        {
            // Arrange
            var existingEntity = new BidList { BidListId = 1, Account = "OldAccount" };
            var updateDto = new BidListUpdateDTO { Account = "NewAccount", BidQuantity = 20.0 };

            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(existingEntity);

            // Act
            await _bidService.Update(1, updateDto);

            // Assert
            _mockRepository.Verify(r => r.Update(1, It.Is<BidList>(b =>
                b.Account == "NewAccount" &&
                b.RevisionDate != null
            )), Times.Once);
        }

        [Fact]
        public async Task Update_ShouldThrowKeyNotFoundException_WhenIdInvalid()
        {
            // Arrange
            _mockRepository.Setup(r => r.FindById(99)).ReturnsAsync((BidList?)null);
            var dto = new BidListUpdateDTO { Account = "Test" };

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _bidService.Update(99, dto));
        }

        [Fact]
        public async Task Delete_ShouldCallRepository_WhenExists()
        {
            // Arrange
            var entity = new BidList { BidListId = 1 };
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(entity);

            // Act
            await _bidService.Delete(1);

            // Assert
            _mockRepository.Verify(r => r.Delete(1), Times.Once);
        }

        [Fact]
        public async Task Delete_ShouldThrowKeyNotFoundException_WhenNotExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.FindById(99)).ReturnsAsync((BidList?)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _bidService.Delete(99));
        }
    }
}