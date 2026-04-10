using P7CreateRestApi.Domain;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Repositories;

namespace P7CreateRestApi.Services
{
    public class RatingService : IRatingService
    {
        private readonly IRepository<Rating> _repository;

        public RatingService(IRepository<Rating> repository)
        {
            _repository = repository;
        }

        private Rating ToEntity(RatingCreateDTO dto)
        {
            return new Rating
            {
                MoodysRating = dto.MoodysRating,
                SandPRating = dto.SandPRating,
                FitchRating = dto.FitchRating,
                OrderNumber = dto.OrderNumber
            };
        }

        private RatingReadDTO ToReadDTO(Rating entity)
        {
            return new RatingReadDTO
            {
                Id = entity.Id,
                MoodysRating = entity.MoodysRating,
                SandPRating = entity.SandPRating,
                FitchRating = entity.FitchRating,
                OrderNumber = entity.OrderNumber
            };
        }

        public async Task Add(RatingCreateDTO dto)
        {
            var entity = ToEntity(dto);
            await _repository.Add(entity);
        }

        public async Task<List<RatingReadDTO>> FindAll()
        {
            var entities = await _repository.FindAll();
            return entities.Select(e => ToReadDTO(e)).ToList();
        }

        public async Task<RatingReadDTO?> FindById(int id)
        {
            var entity = await _repository.FindById(id);
            if (entity == null) return null;
            return ToReadDTO(entity);
        }

        public async Task Update(int id, RatingUpdateDTO dto)
        {
            var existing = await _repository.FindById(id);
            if (existing == null) throw new KeyNotFoundException($"La notation avec l'id {id} est introuvable.");

            existing.MoodysRating = dto.MoodysRating;
            existing.SandPRating = dto.SandPRating;
            existing.FitchRating = dto.FitchRating;
            existing.OrderNumber = dto.OrderNumber;

            await _repository.Update(id, existing);
        }

        public async Task Delete(int id)
        {
            var existing = await _repository.FindById(id);
            if (existing == null) throw new KeyNotFoundException($"La notation avec l'id {id} est introuvable.");
            await _repository.Delete(id);
        }
    }
}