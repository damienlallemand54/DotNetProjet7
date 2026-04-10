using P7CreateRestApi.Domain;

namespace P7CreateRestApi.Repositories
{
    public interface IUserRepository
    {
        Task<User?> FindById(int id);
        Task<User?> FindByUsername(string username);
        Task<List<User>> FindAll();
        Task<bool> Create(User user, string password);
        Task<bool> Update(User user, string? newPassword = null);
        Task<bool> Delete(int id);
        Task<bool> CheckPassword(User user, string password);
    }
}