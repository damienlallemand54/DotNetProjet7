using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;

namespace P7CreateRestApi.Services
{
    public class BidService : IBidService
    {
        private readonly IRepository<BidList> _repository;

        public BidService(IRepository<BidList> repository)
        {
            _repository = repository;
        }

        private BidList ToEntity(BidListCreateDTO dto)
        {
            return new BidList
            {
                Account = dto.Account,
                BidType = dto.BidType,
                BidQuantity = dto.BidQuantity,
                AskQuantity = dto.AskQuantity,
                Bid = dto.Bid,
                Ask = dto.Ask,
                Benchmark = dto.Benchmark,
                BidListDate = dto.BidListDate,
                Commentary = dto.Commentary,
                BidSecurity = dto.BidSecurity,
                BidStatus = dto.BidStatus,
                Trader = dto.Trader,
                Book = dto.Book,
                DealName = dto.DealName,
                DealType = dto.DealType,
                SourceListId = dto.SourceListId,
                Side = dto.Side
            };
        }

        private BidListReadDTO ToReadDTO(BidList entity)
        {
            return new BidListReadDTO
            {
                BidListId = entity.BidListId,
                Account = entity.Account,
                BidType = entity.BidType,
                BidQuantity = entity.BidQuantity,
                AskQuantity = entity.AskQuantity,
                Bid = entity.Bid,
                Ask = entity.Ask,
                Benchmark = entity.Benchmark,
                BidListDate = entity.BidListDate,
                Commentary = entity.Commentary,
                BidSecurity = entity.BidSecurity,
                BidStatus = entity.BidStatus,
                Trader = entity.Trader,
                Book = entity.Book,
                DealName = entity.DealName,
                DealType = entity.DealType,
                SourceListId = entity.SourceListId,
                Side = entity.Side,
                CreationDate = entity.CreationDate,
                RevisionDate = entity.RevisionDate
            };
        }

        public async Task Add(BidListCreateDTO dto)
        {
            var entity = ToEntity(dto);
            entity.CreationDate = DateTime.UtcNow;
            await _repository.Add(entity);
        }

        public async Task<List<BidListReadDTO>> FindAll()
        {
            var entities = await _repository.FindAll();
            return entities.Select(e => ToReadDTO(e)).ToList();
        }

        public async Task<BidListReadDTO?> FindById(int id)
        {
            var entity = await _repository.FindById(id);
            if (entity == null) return null;
            return ToReadDTO(entity);
        }

        public async Task Update(int id, BidListUpdateDTO dto)
        {
            var existing = await _repository.FindById(id);
            if (existing == null) throw new KeyNotFoundException($"L'offre avec l'id {id} est introuvable.");

            existing.Account = dto.Account;
            existing.BidType = dto.BidType;
            existing.BidQuantity = dto.BidQuantity;
            existing.AskQuantity = dto.AskQuantity;
            existing.Bid = dto.Bid;
            existing.Ask = dto.Ask;
            existing.Benchmark = dto.Benchmark;
            existing.BidListDate = dto.BidListDate;
            existing.Commentary = dto.Commentary;
            existing.BidSecurity = dto.BidSecurity;
            existing.BidStatus = dto.BidStatus;
            existing.Trader = dto.Trader;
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
            if (existing == null) throw new KeyNotFoundException($"L'offre avec l'id {id} est introuvable.");
            await _repository.Delete(id);
        }
    }
}