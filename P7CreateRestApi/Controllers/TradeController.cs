using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TradeController : ControllerBase
    {
        private readonly ITradeService _tradeService;
        private readonly ILogger<TradeController> _logger;

        public TradeController(ITradeService tradeService, ILogger<TradeController> logger)
        {
            _tradeService = tradeService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Appel GET api/trade - récupération de tous les trades");
            try
            {
                var trades = await _tradeService.FindAll();
                _logger.LogInformation("GET api/trade - {Count} trade(s) retourné(s)", trades.Count());
                return Ok(trades);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de tous les trades");
                return StatusCode(500, $"Une erreur est survenue lors de la récupération des trades : {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Appel GET api/trade/{Id}", id);
            try
            {
                var trade = await _tradeService.FindById(id);
                if (trade == null)
                {
                    _logger.LogWarning("GET api/trade/{Id} - trade introuvable", id);
                    return NotFound($"Le trade avec l'id {id} est introuvable.");
                }
                _logger.LogInformation("GET api/trade/{Id} - trade trouvé", id);
                return Ok(trade);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération du trade {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la récupération du trade avec l'id {id} : {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] TradeCreateDTO tradeDTO)
        {
            _logger.LogInformation("Appel POST api/trade - création d'un trade");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _tradeService.Add(tradeDTO);
                _logger.LogInformation("POST api/trade - trade créé avec succès");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création d'un trade");
                return StatusCode(500, $"Une erreur est survenue lors de la création du trade : {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TradeUpdateDTO tradeDTO)
        {
            _logger.LogInformation("Appel PUT api/trade/{Id} - mise à jour du trade", id);
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _tradeService.Update(id, tradeDTO);
                _logger.LogInformation("PUT api/trade/{Id} - trade mis à jour avec succès", id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("PUT api/trade/{Id} - trade introuvable", id);
                return NotFound($"Le trade avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour du trade {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la mise à jour du trade avec l'id {id} : {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Appel DELETE api/trade/{Id}", id);
            try
            {
                await _tradeService.Delete(id);
                _logger.LogInformation("DELETE api/trade/{Id} - trade supprimé avec succès", id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("DELETE api/trade/{Id} - trade introuvable", id);
                return NotFound($"Le trade avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la suppression du trade {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la suppression du trade avec l'id {id} : {ex.Message}");
            }
        }
    }
}
