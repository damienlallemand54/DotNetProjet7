using Moq;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Tests
{
    public class RuleNameServiceTests
    {
        private readonly Mock<IRepository<RuleName>> _mockRepository;
        private readonly RuleNameService _ruleNameService;

        public RuleNameServiceTests()
        {
            _mockRepository = new Mock<IRepository<RuleName>>();
            _ruleNameService = new RuleNameService(_mockRepository.Object);
        }

        [Fact]
        public async Task Add_ShouldCallRepositoryAdd()
        {
            // Arrange
            var dto = new RuleNameCreateDTO { Name = "Rule1", Description = "Desc1" };

            // Act
            await _ruleNameService.Add(dto);

            // Assert
            _mockRepository.Verify(r => r.Add(It.Is<RuleName>(rn =>
                rn.Name == dto.Name &&
                rn.Description == dto.Description
            )), Times.Once);
        }

        [Fact]
        public async Task FindAll_ShouldReturnListOfReadDTOs()
        {
            // Arrange
            var entities = new List<RuleName>
            {
                new RuleName { Id = 1, Name = "Rule1" },
                new RuleName { Id = 2, Name = "Rule2" }
            };
            _mockRepository.Setup(r => r.FindAll()).ReturnsAsync(entities);

            // Act
            var result = await _ruleNameService.FindAll();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count);
            Assert.IsType<RuleNameReadDTO>(result[0]);
        }

        [Fact]
        public async Task FindById_ShouldReturnReadDTO_WhenExists()
        {
            // Arrange
            var entity = new RuleName { Id = 1, Name = "Rule1", Json = "{}" };
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(entity);

            // Act
            var result = await _ruleNameService.FindById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Rule1", result.Name);
            Assert.Equal("{}", result.Json);
        }

        [Fact]
        public async Task Update_ShouldModifyEntity_WhenIdExists()
        {
            // Arrange
            var existing = new RuleName { Id = 1, Name = "OldName" };
            var updateDto = new RuleNameUpdateDTO { Name = "NewName", Template = "Temp1" };

            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(existing);

            // Act
            await _ruleNameService.Update(1, updateDto);

            // Assert
            _mockRepository.Verify(r => r.Update(1, It.Is<RuleName>(rn =>
                rn.Name == "NewName" &&
                rn.Template == "Temp1"
            )), Times.Once);
        }

        [Fact]
        public async Task Update_ShouldThrowException_WhenIdNotFound()
        {
            // Arrange
            _mockRepository.Setup(r => r.FindById(99)).ReturnsAsync((RuleName?)null);
            var dto = new RuleNameUpdateDTO { Name = "Test" };

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _ruleNameService.Update(99, dto));
        }

        [Fact]
        public async Task Delete_ShouldCallRepository_WhenExists()
        {
            // Arrange
            var entity = new RuleName { Id = 1 };
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(entity);

            // Act
            await _ruleNameService.Delete(1);

            // Assert
            _mockRepository.Verify(r => r.Delete(1), Times.Once);
        }
    }
}