using P7CreateRestApi.DTOs;

namespace P7CreateRestApi.Services
{
    public interface IRatingService
    {
        Task Add(RatingCreateDTO dto);
        Task<List<RatingReadDTO>> FindAll();
        Task<RatingReadDTO?> FindById(int id);
        Task Update(int id, RatingUpdateDTO dto);
        Task Delete(int id);
    }
}
