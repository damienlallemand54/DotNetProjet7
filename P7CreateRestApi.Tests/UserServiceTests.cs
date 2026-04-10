using Moq;
using Microsoft.Extensions.Configuration;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;
using P7CreateRestApi.Services;
using System.Text;

namespace P7CreateRestApi.Tests
{
    public class UserServiceTests
    {
        private readonly Mock<IUserRepository> _mockRepository;
        private readonly Mock<IConfiguration> _mockConfig;
        private readonly UserService _userService;

        public UserServiceTests()
        {
            _mockRepository = new Mock<IUserRepository>();
            _mockConfig = new Mock<IConfiguration>();

            _mockConfig.Setup(c => c["Jwt:Secret"]).Returns("MaCleSecreteSuperLongueDePlusDe32Chars!!");
            _mockConfig.Setup(c => c["Jwt:Issuer"]).Returns("P7CreateRestApi");
            _mockConfig.Setup(c => c["Jwt:Audience"]).Returns("P7CreateRestApi");
            _mockConfig.Setup(c => c["Jwt:ExpirationInMinutes"]).Returns("60");

            _userService = new UserService(_mockRepository.Object, _mockConfig.Object);
        }

        [Fact]
        public async Task Add_ShouldCallRepositoryCreate()
        {
            // Arrange
            var dto = new UserCreateDTO { Username = "Bob", Password = "Password123!", Fullname = "Bob Marley", Role = "User" };
            _mockRepository.Setup(r => r.Create(It.IsAny<User>(), It.IsAny<string>())).ReturnsAsync(true);

            // Act
            await _userService.Add(dto);

            // Assert
            _mockRepository.Verify(r => r.Create(It.Is<User>(u =>
                u.UserName == "Bob" 
            ), "Password123!"), Times.Once);
        }

        [Fact]
        public async Task FindAll_ShouldReturnUserReadDTOs()
        {
            // Arrange
            var users = new List<User> { new User { UserName = "Alice", Fullname = "Alice InChains", Role = "Admin" } };
            _mockRepository.Setup(r => r.FindAll()).ReturnsAsync(users);

            // Act
            var result = await _userService.FindAll();

            // Assert
            Assert.Single(result);
            Assert.Equal("Alice", result[0].Username);
        }

        [Fact]
        public async Task FindById_ShouldReturnUserReadDTO_WhenExists()
        {
            // Arrange
            var user = new User { Id = 1, UserName = "Alice", Fullname = "Alice InChains", Role = "Admin" };
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync(user);

            // Act
            var result = await _userService.FindById(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Alice", result.Username);
            Assert.Equal("Alice InChains", result.Fullname);
        }

        [Fact]
        public async Task Authenticate_ShouldReturnToken_WhenCredentialsAreValid()
        {
            // Arrange
            var user = new User { UserName = "TestUser", Role = "Admin" };

            _mockRepository.Setup(r => r.FindByUsername("TestUser")).ReturnsAsync(user);
            _mockRepository.Setup(r => r.CheckPassword(user, "ValidPassword123")).ReturnsAsync(true);

            // Act
            var token = await _userService.Authenticate("TestUser", "ValidPassword123");

            // Assert
            Assert.NotNull(token);
        }

        [Fact]
        public async Task Authenticate_ShouldReturnNull_WhenPasswordIsWrong()
        {
            // Arrange
            var user = new User { UserName = "TestUser" };
            _mockRepository.Setup(r => r.FindByUsername("TestUser")).ReturnsAsync(user);
            _mockRepository.Setup(r => r.CheckPassword(user, "Wrong")).ReturnsAsync(false);

            // Act
            var token = await _userService.Authenticate("TestUser", "Wrong");

            // Assert
            Assert.Null(token);
        }

        [Fact]
        public async Task Update_ShouldThrowException_WhenUserNotFound()
        {
            // Arrange
            _mockRepository.Setup(r => r.FindById(1)).ReturnsAsync((User?)null);
            var dto = new UserUpdateDTO { Username = "NewName" };

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _userService.Update(1, dto));
        }

        [Fact]
        public async Task Delete_ShouldCallRepository_WhenUserExists()
        {
            // Arrange
            _mockRepository.Setup(r => r.Delete(1)).ReturnsAsync(true);

            // Act
            await _userService.Delete(1);

            // Assert
            _mockRepository.Verify(r => r.Delete(1), Times.Once);
        }

        [Fact]
        public async Task Delete_ShouldThrowKeyNotFoundException_WhenUserNotFound()
        {
            // Arrange
            _mockRepository.Setup(r => r.Delete(99)).ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => _userService.Delete(99));
        }
    }
}