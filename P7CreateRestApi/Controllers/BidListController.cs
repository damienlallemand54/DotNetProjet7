using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BidListController : ControllerBase
    {
        private readonly IBidService _bidService;
        private readonly ILogger<BidListController> _logger;

        public BidListController(IBidService bidService, ILogger<BidListController> logger)
        {
            _bidService = bidService;
            _logger = logger;
        }

        // GET api/bidlist
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Appel GET api/bidlist - récupération de toutes les offres");
            try
            {
                var bids = await _bidService.FindAll();
                _logger.LogInformation("GET api/bidlist - {Count} offre(s) retournée(s)", bids.Count());
                return Ok(bids);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de toutes les offres");
                return StatusCode(500, $"Une erreur est survenue lors de la récupération des offres : {ex.Message}");
            }
        }

        // GET api/bidlist/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Appel GET api/bidlist/{Id}", id);
            try
            {
                var bid = await _bidService.FindById(id);
                if (bid == null)
                {
                    _logger.LogWarning("GET api/bidlist/{Id} - offre introuvable", id);
                    return NotFound($"L'offre avec l'id {id} est introuvable.");
                }
                _logger.LogInformation("GET api/bidlist/{Id} - offre trouvée", id);
                return Ok(bid);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de l'offre {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la récupération de l'offre avec l'id {id} : {ex.Message}");
            }
        }

        // POST api/bidlist
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BidListCreateDTO bidListDTO)
        {
            _logger.LogInformation("Appel POST api/bidlist - création d'une offre");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _bidService.Add(bidListDTO);
                _logger.LogInformation("POST api/bidlist - offre créée avec succès");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création d'une offre");
                return StatusCode(500, $"Une erreur est survenue lors de la création de l'offre : {ex.Message}");
            }
        }

        // PUT api/bidlist/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] BidListUpdateDTO bidListDTO)
        {
            _logger.LogInformation("Appel PUT api/bidlist/{Id} - mise à jour de l'offre", id);
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _bidService.Update(id, bidListDTO);
                _logger.LogInformation("PUT api/bidlist/{Id} - offre mise à jour avec succès", id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("PUT api/bidlist/{Id} - offre introuvable", id);
                return NotFound($"L'offre avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour de l'offre {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la mise à jour de l'offre avec l'id {id} : {ex.Message}");
            }
        }

        // DELETE api/bidlist/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Appel DELETE api/bidlist/{Id}", id);
            try
            {
                await _bidService.Delete(id);
                _logger.LogInformation("DELETE api/bidlist/{Id} - offre supprimée avec succès", id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("DELETE api/bidlist/{Id} - offre introuvable", id);
                return NotFound($"L'offre avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la suppression de l'offre {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la suppression de l'offre avec l'id {id} : {ex.Message}");
            }
        }
    }
}
