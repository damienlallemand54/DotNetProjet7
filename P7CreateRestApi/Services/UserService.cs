using Microsoft.IdentityModel.Tokens;
using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace P7CreateRestApi.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;

        public UserService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }

        private User ToEntity(UserCreateDTO dto)
        {
            return new User
            {
                UserName = dto.Username,
                Fullname = dto.Fullname,
                Role = dto.Role
            };
        }

        private UserReadDTO ToReadDTO(User entity)
        {
            return new UserReadDTO
            {
                Id = entity.Id,
                Username = entity.UserName,
                Fullname = entity.Fullname,
                Role = entity.Role
            };
        }

        public async Task Add(UserCreateDTO dto)
        {
            var entity = ToEntity(dto);
            var success = await _userRepository.Create(entity, dto.Password);

            if (!success)
                throw new Exception("Erreur lors de la création : le nom d'utilisateur existe peut-être déjà ou le mot de passe ne respecte pas les règles.");
        }

        public async Task<List<UserReadDTO>> FindAll()
        {
            var entities = await _userRepository.FindAll();
            return entities.Select(e => ToReadDTO(e)).ToList();
        }

        public async Task<UserReadDTO?> FindById(int id)
        {
            var entity = await _userRepository.FindById(id);
            if (entity == null) return null;
            return ToReadDTO(entity);
        }

        public async Task Update(int id, UserUpdateDTO dto)
        {
            var existing = await _userRepository.FindById(id);
            if (existing == null) throw new KeyNotFoundException($"L'utilisateur avec l'id {id} est introuvable.");

            existing.UserName = dto.Username;
            existing.Fullname = dto.Fullname;
            existing.Role = dto.Role;

            var success = await _userRepository.Update(existing, dto.Password);

            if (!success)
                throw new Exception("Erreur lors de la mise à jour de l'utilisateur.");
        }

        public async Task Delete(int id)
        {
            var success = await _userRepository.Delete(id);
            if (!success)
                throw new KeyNotFoundException($"L'utilisateur avec l'id {id} est introuvable.");
        }

        public async Task<string?> Authenticate(string username, string password)
        {
            var user = await _userRepository.FindByUsername(username);

            if (user == null || !await _userRepository.CheckPassword(user, password))
                return null;

            return GenerateToken(user);
        }

        private string GenerateToken(User user)
        {
            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Secret"]));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName), 
                new Claim(ClaimTypes.Role, user.Role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(
                    double.Parse(_configuration["Jwt:ExpirationInMinutes"])),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}