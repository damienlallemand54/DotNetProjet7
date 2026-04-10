using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CurveController : ControllerBase
    {
        private readonly ICurvePointService _curvePointService;
        private readonly ILogger<CurveController> _logger;

        public CurveController(ICurvePointService curvePointService, ILogger<CurveController> logger)
        {
            _curvePointService = curvePointService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Appel GET api/curve - récupération de tous les points de courbe");
            try
            {
                var curvePoints = await _curvePointService.FindAll();
                _logger.LogInformation("GET api/curve - {Count} point(s) de courbe retourné(s)", curvePoints.Count());
                return Ok(curvePoints);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de tous les points de courbe");
                return StatusCode(500, $"Une erreur est survenue lors de la récupération des points de courbe : {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Appel GET api/curve/{Id}", id);
            try
            {
                var curvePoint = await _curvePointService.FindById(id);
                if (curvePoint == null)
                {
                    _logger.LogWarning("GET api/curve/{Id} - point de courbe introuvable", id);
                    return NotFound($"Le point de courbe avec l'id {id} est introuvable.");
                }
                _logger.LogInformation("GET api/curve/{Id} - point de courbe trouvé", id);
                return Ok(curvePoint);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération du point de courbe {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la récupération du point de courbe avec l'id {id} : {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CurvePointCreateDTO curvePointDTO)
        {
            _logger.LogInformation("Appel POST api/curve - création d'un point de courbe");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _curvePointService.Add(curvePointDTO);
                _logger.LogInformation("POST api/curve - point de courbe créé avec succès");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création d'un point de courbe");
                return StatusCode(500, $"Une erreur est survenue lors de la création du point de courbe : {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CurvePointUpdateDTO curvePointDTO)
        {
            _logger.LogInformation("Appel PUT api/curve/{Id} - mise à jour du point de courbe", id);
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _curvePointService.Update(id, curvePointDTO);
                _logger.LogInformation("PUT api/curve/{Id} - point de courbe mis à jour avec succès", id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("PUT api/curve/{Id} - point de courbe introuvable", id);
                return NotFound($"Le point de courbe avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour du point de courbe {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la mise à jour du point de courbe avec l'id {id} : {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Appel DELETE api/curve/{Id}", id);
            try
            {
                await _curvePointService.Delete(id);
                _logger.LogInformation("DELETE api/curve/{Id} - point de courbe supprimé avec succès", id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("DELETE api/curve/{Id} - point de courbe introuvable", id);
                return NotFound($"Le point de courbe avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la suppression du point de courbe {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la suppression du point de courbe avec l'id {id} : {ex.Message}");
            }
        }
    }
}
