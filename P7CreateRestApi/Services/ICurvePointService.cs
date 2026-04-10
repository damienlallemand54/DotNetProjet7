using P7CreateRestApi.DTOs;

namespace P7CreateRestApi.Services
{
    public interface ICurvePointService
    {
        Task Add(CurvePointCreateDTO dto);
        Task<List<CurvePointReadDTO>> FindAll();
        Task<CurvePointReadDTO?> FindById(int id);
        Task Update(int id, CurvePointUpdateDTO dto);
        Task Delete(int id);
    }
}
