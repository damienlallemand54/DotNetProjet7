using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;

namespace P7CreateRestApi.Services
{
    public class RuleNameService : IRuleNameService
    {
        private readonly IRepository<RuleName> _repository;

        public RuleNameService(IRepository<RuleName> repository)
        {
            _repository = repository;
        }

        private RuleName ToEntity(RuleNameCreateDTO dto)
        {
            return new RuleName
            {
                Name = dto.Name,
                Description = dto.Description,
                Json = dto.Json,
                Template = dto.Template,
                SqlStr = dto.SqlStr,
                SqlPart = dto.SqlPart
            };
        }

        private RuleNameReadDTO ToReadDTO(RuleName entity)
        {
            return new RuleNameReadDTO
            {
                Id = entity.Id,
                Name = entity.Name,
                Description = entity.Description,
                Json = entity.Json,
                Template = entity.Template,
                SqlStr = entity.SqlStr,
                SqlPart = entity.SqlPart
            };
        }

        public async Task Add(RuleNameCreateDTO dto)
        {
            var entity = ToEntity(dto);
            await _repository.Add(entity);
        }

        public async Task<List<RuleNameReadDTO>> FindAll()
        {
            var entities = await _repository.FindAll();
            return entities.Select(e => ToReadDTO(e)).ToList();
        }

        public async Task<RuleNameReadDTO?> FindById(int id)
        {
            var entity = await _repository.FindById(id);
            if (entity == null) return null;
            return ToReadDTO(entity);
        }

        public async Task Update(int id, RuleNameUpdateDTO dto)
        {
            var existing = await _repository.FindById(id);
            if (existing == null) throw new KeyNotFoundException($"La règle métier avec l'id {id} est introuvable.");

            existing.Name = dto.Name;
            existing.Description = dto.Description;
            existing.Json = dto.Json;
            existing.Template = dto.Template;
            existing.SqlStr = dto.SqlStr;
            existing.SqlPart = dto.SqlPart;

            await _repository.Update(id, existing);
        }

        public async Task Delete(int id)
        {
            var existing = await _repository.FindById(id);
            if (existing == null) throw new KeyNotFoundException($"La règle métier avec l'id {id} est introuvable.");
            await _repository.Delete(id);
        }
    }
}