using P7CreateRestApi.DTOs;

namespace P7CreateRestApi.Services
{
    public interface ITradeService
    {
        Task Add(TradeCreateDTO dto);
        Task<List<TradeReadDTO>> FindAll();
        Task<TradeReadDTO?> FindById(int id);
        Task Update(int id, TradeUpdateDTO dto);
        Task Delete(int id);
    }
}
