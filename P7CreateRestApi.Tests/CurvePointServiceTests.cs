using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Tests
{
    public class CurvePointServiceTests
    {
        private readonly Mock<IRepository<CurvePoint>> _mockRepository;
        private readonly CurvePointService _curvePointService;

        public CurvePointServiceTests()
        {
            _mockRepository = new Mock<IRepository<CurvePoint>>();
            _curvePointService = new CurvePointService(_mockRepository.Object);
        }

        [Fact]
        public async Task Add_ShouldCallRepositoryAdd_AndSetCreationDate()
        {
            // Arrange
            var dto = new CurvePointCreateDTO { CurveId = 10, Term = 1.5, CurvePointValue = 123.45 };

            // Act
            await _curvePointService.Add(dto);

            // Assert
            _mockRepository.Verify(r => r.Add(It.Is<CurvePoint>(cp =>
                cp.CurveId == 10 &&
                cp.CreationDate != default(DateTime)
            )), Times.Once);
        }

        [Fact]
        public async Task FindAll_ShouldReturnListOfReadDTOs()
        {
            // Arrange
            var entities = new List<CurvePoint>
            {
                new CurvePoint { Id = 1, CurveId = 1 },
                new CurvePoint { Id = 2, CurveId = 2 }
            };
            _mockRepository.Setup(r => r.FindAll()).ReturnsAsync(entities);

            // Act
            var result = await _curvePointService.FindAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.IsType<CurvePointReadDTO>(result[0]);
        }

        [Fact]
        public async Task FindById_ShouldReturnReadDTO_WhenExists()
        {
            // Arrange
            var entity = new CurvePoint { Id = 1, CurvePointValue = 99.9 };
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(entity);

            // Act
            var result = await _curvePointService.FindById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(99.9, result.CurvePointValue);
        }

        [Fact]
        public async Task Update_ShouldModifyEntity_AndRefreshCreationDate()
        {
            // Arrange
            var existing = new CurvePoint { Id = 1, CurveId = 5, CreationDate = DateTime.MinValue };
            var updateDto = new CurvePointUpdateDTO { CurveId = 10, Term = 2.0, CurvePointValue = 50.0 };

            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(existing);

            // Act
            await _curvePointService.Update(1, updateDto);

            // Assert
            _mockRepository.Verify(r => r.Update(1, It.Is<CurvePoint>(cp =>
                cp.CurveId == 10 &&
                cp.CreationDate > DateTime.MinValue
            )), Times.Once);
        }

        [Fact]
        public async Task Update_ShouldThrowException_WhenIdInvalid()
        {
            // Arrange
            _mockRepository.Setup(r => r.FindById(99)).ReturnsAsync((CurvePoint?)null);
            var dto = new CurvePointUpdateDTO { CurveId = 1 };

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _curvePointService.Update(99, dto));
        }

        [Fact]
        public async Task Delete_ShouldCallRepository_WhenExists()
        {
            // Arrange
            var entity = new CurvePoint { Id = 1 };
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(entity);

            // Act
            await _curvePointService.Delete(1);

            // Assert
            _mockRepository.Verify(r => r.Delete(1), Times.Once);
        }
    }
}