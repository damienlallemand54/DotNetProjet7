using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly UserManager<User> _userManager;

        public UserRepository(UserManager<User> userManager)
        {
            _userManager = userManager;
        }

        public async Task<User?> FindById(int id)
        {
            return await _userManager.FindByIdAsync(id.ToString());
        }

        public async Task<User?> FindByUsername(string username)
        {
            return await _userManager.FindByNameAsync(username);
        }

        public async Task<List<User>> FindAll()
        {
            return await _userManager.Users.ToListAsync();
        }

        public async Task<bool> Create(User user, string password)
        {
            var result = await _userManager.CreateAsync(user, password);
            return result.Succeeded;
        }

        public async Task<bool> Update(User user, string? newPassword = null)
        {
            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded && !string.IsNullOrEmpty(newPassword))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                await _userManager.ResetPasswordAsync(user, token, newPassword);
            }

            return result.Succeeded;
        }

        public async Task<bool> Delete(int id)
        {
            var user = await FindById(id);
            if (user == null) return false;

            var result = await _userManager.DeleteAsync(user);
            return result.Succeeded;
        }

        public async Task<bool> CheckPassword(User user, string password)
        {
            return await _userManager.CheckPasswordAsync(user, password);
        }
    }
}