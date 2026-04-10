using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;

namespace P7CreateRestApi.Services
{
    public class CurvePointService : ICurvePointService
    {
        private readonly IRepository<CurvePoint> _repository;

        public CurvePointService(IRepository<CurvePoint> repository)
        {
            _repository = repository;
        }

        private CurvePoint ToEntity(CurvePointCreateDTO dto)
        {
            return new CurvePoint
            {
                CurveId = dto.CurveId,
                AsOfDate = dto.AsOfDate,
                Term = dto.Term,
                CurvePointValue = dto.CurvePointValue
            };
        }

        private CurvePointReadDTO ToReadDTO(CurvePoint entity)
        {
            return new CurvePointReadDTO
            {
                Id = entity.Id,
                CurveId = entity.CurveId,
                AsOfDate = entity.AsOfDate,
                Term = entity.Term,
                CurvePointValue = entity.CurvePointValue,
                CreationDate = entity.CreationDate
            };
        }

        public async Task Add(CurvePointCreateDTO dto)
        {
            var entity = ToEntity(dto);
            entity.CreationDate = DateTime.UtcNow;
            await _repository.Add(entity);
        }

        public async Task<List<CurvePointReadDTO>> FindAll()
        {
            var entities = await _repository.FindAll();
            return entities.Select(e => ToReadDTO(e)).ToList();
        }

        public async Task<CurvePointReadDTO?> FindById(int id)
        {
            var entity = await _repository.FindById(id);
            if (entity == null) return null;
            return ToReadDTO(entity);
        }

        public async Task Update(int id, CurvePointUpdateDTO dto)
        {
            var existing = await _repository.FindById(id);
            if (existing == null) throw new KeyNotFoundException($"Le point de courbe avec l'id {id} est introuvable.");

            existing.CurveId = dto.CurveId;
            existing.AsOfDate = dto.AsOfDate;
            existing.Term = dto.Term;
            existing.CurvePointValue = dto.CurvePointValue;
            existing.CreationDate = DateTime.UtcNow;

            await _repository.Update(id, existing);
        }

        public async Task Delete(int id)
        {
            var existing = await _repository.FindById(id);
            if (existing == null) throw new KeyNotFoundException($"Le point de courbe avec l'id {id} est introuvable.");
            await _repository.Delete(id);
        }
    }
}