using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;

namespace P7CreateRestApi.Services
{
    public class TradeService : ITradeService
    {
        private readonly IRepository<Trade> _repository;

        public TradeService(IRepository<Trade> repository)
        {
            _repository = repository;
        }

        private Trade ToEntity(TradeCreateDTO dto)
        {
            return new Trade
            {
                Account = dto.Account,
                AccountType = dto.AccountType,
                BuyQuantity = dto.BuyQuantity,
                SellQuantity = dto.SellQuantity,
                BuyPrice = dto.BuyPrice,
                SellPrice = dto.SellPrice,
                TradeDate = dto.TradeDate,
                TradeSecurity = dto.TradeSecurity,
                TradeStatus = dto.TradeStatus,
                Trader = dto.Trader,
                Benchmark = dto.Benchmark,
                Book = dto.Book,
                DealName = dto.DealName,
                DealType = dto.DealType,
                SourceListId = dto.SourceListId,
                Side = dto.Side
            };
        }

        private TradeReadDTO ToReadDTO(Trade entity)
        {
            return new TradeReadDTO
            {
                TradeId = entity.TradeId,
                Account = entity.Account,
                AccountType = entity.AccountType,
                BuyQuantity = entity.BuyQuantity,
                SellQuantity = entity.SellQuantity,
                BuyPrice = entity.BuyPrice,
                SellPrice = entity.SellPrice,
                TradeDate = entity.TradeDate,
                TradeSecurity = entity.TradeSecurity,
                TradeStatus = entity.TradeStatus,
                Trader = entity.Trader,
                Benchmark = entity.Benchmark,
                Book = entity.Book,
                DealName = entity.DealName,
                DealType = entity.DealType,
                SourceListId = entity.SourceListId,
                Side = entity.Side,
                CreationDate = entity.CreationDate,
                RevisionDate = entity.RevisionDate
            };
        }

        public async Task Add(TradeCreateDTO dto)
        {
            var entity = ToEntity(dto);
            entity.CreationDate = DateTime.UtcNow;
            await _repository.Add(entity);
        }

        public async Task<List<TradeReadDTO>> FindAll()
        {
            var entities = await _repository.FindAll();
            return entities.Select(e => ToReadDTO(e)).ToList();
        }

        public async Task<TradeReadDTO?> FindById(int id)
        {
            var entity = await _repository.FindById(id);
            if (entity == null) return null;
            return ToReadDTO(entity);
        }

        public async Task Update(int id, TradeUpdateDTO dto)
        {
            var existing = await _repository.FindById(id);
            if (existing == null) throw new KeyNotFoundException($"Le trade avec l'id {id} est introuvable.");

            existing.Account = dto.Account;
            existing.AccountType = dto.AccountType;
            existing.BuyQuantity = dto.BuyQuantity;
            existing.SellQuantity = dto.SellQuantity;
            existing.BuyPrice = dto.BuyPrice;
            existing.SellPrice = dto.SellPrice;
            existing.TradeDate = dto.TradeDate;
            existing.TradeSecurity = dto.TradeSecurity;
            existing.TradeStatus = dto.TradeStatus;
            existing.Trader = dto.Trader;
            existing.Benchmark = dto.Benchmark;
            existing.Book = dto.Book;
            existing.DealName = dto.DealName;
            existing.DealType = dto.DealType;
            existing.SourceListId = dto.SourceListId;
            existing.Side = dto.Side;
            existing.RevisionDate = DateTime.UtcNow;

            await _repository.Update(id, existing);
        }

        public async Task Delete(int id)
        {
            var existing = await _repository.FindById(id);
            if (existing == null) throw new KeyNotFoundException($"Le trade avec l'id {id} est introuvable.");
            await _repository.Delete(id);
        }
    }
}