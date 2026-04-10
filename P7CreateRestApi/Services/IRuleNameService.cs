using P7CreateRestApi.DTOs;

namespace P7CreateRestApi.Services
{
    public interface IRuleNameService
    {
        Task Add(RuleNameCreateDTO dto);
        Task<List<RuleNameReadDTO>> FindAll();
        Task<RuleNameReadDTO?> FindById(int id);
        Task Update(int id, RuleNameUpdateDTO dto);
        Task Delete(int id);
    }
}
