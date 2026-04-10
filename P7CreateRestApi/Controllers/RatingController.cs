using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RatingController : ControllerBase
    {
        private readonly IRatingService _ratingService;
        private readonly ILogger<RatingController> _logger;

        public RatingController(IRatingService ratingService, ILogger<RatingController> logger)
        {
            _ratingService = ratingService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Appel GET api/rating - récupération de toutes les notations");
            try
            {
                var ratings = await _ratingService.FindAll();
                _logger.LogInformation("GET api/rating - {Count} notation(s) retournée(s)", ratings.Count());
                return Ok(ratings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de toutes les notations");
                return StatusCode(500, $"Une erreur est survenue lors de la récupération des notations : {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Appel GET api/rating/{Id}", id);
            try
            {
                var rating = await _ratingService.FindById(id);
                if (rating == null)
                {
                    _logger.LogWarning("GET api/rating/{Id} - notation introuvable", id);
                    return NotFound($"La notation avec l'id {id} est introuvable.");
                }
                _logger.LogInformation("GET api/rating/{Id} - notation trouvée", id);
                return Ok(rating);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de la notation {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la récupération de la notation avec l'id {id} : {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RatingCreateDTO ratingDTO)
        {
            _logger.LogInformation("Appel POST api/rating - création d'une notation");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _ratingService.Add(ratingDTO);
                _logger.LogInformation("POST api/rating - notation créée avec succès");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création d'une notation");
                return StatusCode(500, $"Une erreur est survenue lors de la création de la notation : {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] RatingUpdateDTO ratingDTO)
        {
            _logger.LogInformation("Appel PUT api/rating/{Id} - mise à jour de la notation", id);
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _ratingService.Update(id, ratingDTO);
                _logger.LogInformation("PUT api/rating/{Id} - notation mise à jour avec succès", id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("PUT api/rating/{Id} - notation introuvable", id);
                return NotFound($"La notation avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour de la notation {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la mise à jour de la notation avec l'id {id} : {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Appel DELETE api/rating/{Id}", id);
            try
            {
                await _ratingService.Delete(id);
                _logger.LogInformation("DELETE api/rating/{Id} - notation supprimée avec succès", id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("DELETE api/rating/{Id} - notation introuvable", id);
                return NotFound($"La notation avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la suppression de la notation {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la suppression de la notation avec l'id {id} : {ex.Message}");
            }
        }
    }
}
