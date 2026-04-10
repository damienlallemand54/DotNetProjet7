using P7CreateRestApi.DTOs;

namespace P7CreateRestApi.Services
{
    public interface IUserService
    {
        Task Add(UserCreateDTO dto);
        Task<List<UserReadDTO>> FindAll();
        Task<UserReadDTO?> FindById(int id);
        Task Update(int id, UserUpdateDTO dto);
        Task Delete(int id);
        Task<string?> Authenticate(string username, string password);
    }
}