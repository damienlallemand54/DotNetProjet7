using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class RuleNameController : ControllerBase
    {
        private readonly IRuleNameService _ruleNameService;
        private readonly ILogger<RuleNameController> _logger;

        public RuleNameController(IRuleNameService ruleNameService, ILogger<RuleNameController> logger)
        {
            _ruleNameService = ruleNameService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Appel GET api/rulename - récupération de toutes les règles métier");
            try
            {
                var ruleNames = await _ruleNameService.FindAll();
                _logger.LogInformation("GET api/rulename - {Count} règle(s) métier retournée(s)", ruleNames.Count());
                return Ok(ruleNames);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de toutes les règles métier");
                return StatusCode(500, $"Une erreur est survenue lors de la récupération des règles métier : {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Appel GET api/rulename/{Id}", id);
            try
            {
                var ruleName = await _ruleNameService.FindById(id);
                if (ruleName == null)
                {
                    _logger.LogWarning("GET api/rulename/{Id} - règle métier introuvable", id);
                    return NotFound($"La règle métier avec l'id {id} est introuvable.");
                }
                _logger.LogInformation("GET api/rulename/{Id} - règle métier trouvée", id);
                return Ok(ruleName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de la règle métier {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la récupération de la règle métier avec l'id {id} : {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RuleNameCreateDTO ruleNameDTO)
        {
            _logger.LogInformation("Appel POST api/rulename - création d'une règle métier");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _ruleNameService.Add(ruleNameDTO);
                _logger.LogInformation("POST api/rulename - règle métier créée avec succès");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création d'une règle métier");
                return StatusCode(500, $"Une erreur est survenue lors de la création de la règle métier : {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] RuleNameUpdateDTO ruleNameDTO)
        {
            _logger.LogInformation("Appel PUT api/rulename/{Id} - mise à jour de la règle métier", id);
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _ruleNameService.Update(id, ruleNameDTO);
                _logger.LogInformation("PUT api/rulename/{Id} - règle métier mise à jour avec succès", id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("PUT api/rulename/{Id} - règle métier introuvable", id);
                return NotFound($"La règle métier avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour de la règle métier {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la mise à jour de la règle métier avec l'id {id} : {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Appel DELETE api/rulename/{Id}", id);
            try
            {
                await _ruleNameService.Delete(id);
                _logger.LogInformation("DELETE api/rulename/{Id} - règle métier supprimée avec succès", id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("DELETE api/rulename/{Id} - règle métier introuvable", id);
                return NotFound($"La règle métier avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la suppression de la règle métier {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la suppression de la règle métier avec l'id {id} : {ex.Message}");
            }
        }
    }
}
