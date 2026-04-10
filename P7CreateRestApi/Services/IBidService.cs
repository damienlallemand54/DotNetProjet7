using P7CreateRestApi.DTOs;

namespace P7CreateRestApi.Services
{
    public interface IBidService
    {
        Task Add(BidListCreateDTO dto);
        Task<List<BidListReadDTO>> FindAll();
        Task<BidListReadDTO?> FindById(int id);
        Task Update(int id, BidListUpdateDTO dto);
        Task Delete(int id);
    }
}
