using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Tests
{
    public class RatingServiceTests
    {
        private readonly Mock<IRepository<Rating>> _mockRepository;
        private readonly RatingService _ratingService;

        public RatingServiceTests()
        {
            _mockRepository = new Mock<IRepository<Rating>>();
            _ratingService = new RatingService(_mockRepository.Object);
        }

        [Fact]
        public async Task Add_ShouldCallRepositoryAdd()
        {
            // Arrange
            var dto = new RatingCreateDTO { MoodysRating = "Aaa", SandPRating = "AAA", OrderNumber = 10 };

            // Act
            await _ratingService.Add(dto);

            // Assert
            _mockRepository.Verify(r => r.Add(It.Is<Rating>(ra =>
                ra.MoodysRating == dto.MoodysRating &&
                ra.OrderNumber == 10
            )), Times.Once);
        }

        [Fact]
        public async Task FindAll_ShouldReturnListOfReadDTOs()
        {
            // Arrange
            var entities = new List<Rating>
            {
                new Rating { Id = 1, MoodysRating = "Aaa" },
                new Rating { Id = 2, MoodysRating = "Baa" }
            };
            _mockRepository.Setup(r => r.FindAll()).ReturnsAsync(entities);

            // Act
            var result = await _ratingService.FindAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.Equal("Aaa", result[0].MoodysRating);
        }

        [Fact]
        public async Task FindById_ShouldReturnReadDTO_WhenExists()
        {
            // Arrange
            var entity = new Rating { Id = 1, FitchRating = "F1" };
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(entity);

            // Act
            var result = await _ratingService.FindById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("F1", result.FitchRating);
        }

        [Fact]
        public async Task Update_ShouldModifyExistingEntity()
        {
            // Arrange
            var existing = new Rating { Id = 1, MoodysRating = "Old" };
            var updateDto = new RatingUpdateDTO { MoodysRating = "New", OrderNumber = 5 };

            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(existing);

            // Act
            await _ratingService.Update(1, updateDto);

            // Assert
            _mockRepository.Verify(r => r.Update(1, It.Is<Rating>(ra =>
                ra.MoodysRating == "New" &&
                ra.OrderNumber == 5
            )), Times.Once);
        }

        [Fact]
        public async Task Update_ShouldThrowException_WhenIdIsWrong()
        {
            // Arrange
            _mockRepository.Setup(r => r.FindById(99)).ReturnsAsync((Rating?)null);
            var dto = new RatingUpdateDTO { MoodysRating = "A" };

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _ratingService.Update(99, dto));
        }

        [Fact]
        public async Task Delete_ShouldInvokeRepository_WhenUserExists()
        {
            // Arrange
            var entity = new Rating { Id = 1 };
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(entity);

            // Act
            await _ratingService.Delete(1);

            // Assert
            _mockRepository.Verify(r => r.Delete(1), Times.Once);
        }
    }
}