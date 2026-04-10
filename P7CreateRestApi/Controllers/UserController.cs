using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.DTOs;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<UserController> _logger;

        public UserController(IUserService userService, ILogger<UserController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            _logger.LogInformation("Appel GET api/user - récupération de tous les utilisateurs");
            try
            {
                var users = await _userService.FindAll();
                _logger.LogInformation("GET api/user - {Count} utilisateur(s) retourné(s)", users.Count());
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de tous les utilisateurs");
                return StatusCode(500, $"Une erreur est survenue lors de la récupération des utilisateurs : {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            _logger.LogInformation("Appel GET api/user/{Id}", id);
            try
            {
                var user = await _userService.FindById(id);
                if (user == null)
                {
                    _logger.LogWarning("GET api/user/{Id} - utilisateur introuvable", id);
                    return NotFound($"L'utilisateur avec l'id {id} est introuvable.");
                }
                _logger.LogInformation("GET api/user/{Id} - utilisateur trouvé", id);
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la récupération de l'utilisateur {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la récupération de l'utilisateur avec l'id {id} : {ex.Message}");
            }
        }

        [HttpPost]
        [AllowAnonymous]
        public async Task<IActionResult> Create([FromBody] UserCreateDTO userDTO)
        {
            _logger.LogInformation("Appel POST api/user - création d'un utilisateur");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _userService.Add(userDTO);
                _logger.LogInformation("POST api/user - utilisateur créé avec succès");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la création d'un utilisateur");
                return StatusCode(500, $"Une erreur est survenue lors de la création de l'utilisateur : {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UserUpdateDTO userDTO)
        {
            _logger.LogInformation("Appel PUT api/user/{Id} - mise à jour de l'utilisateur", id);
            if (!ModelState.IsValid) return BadRequest(ModelState);
            try
            {
                await _userService.Update(id, userDTO);
                _logger.LogInformation("PUT api/user/{Id} - utilisateur mis à jour avec succès", id);
                return Ok();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("PUT api/user/{Id} - utilisateur introuvable", id);
                return NotFound($"L'utilisateur avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la mise à jour de l'utilisateur {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la mise à jour de l'utilisateur avec l'id {id} : {ex.Message}");
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            _logger.LogInformation("Appel DELETE api/user/{Id}", id);
            try
            {
                await _userService.Delete(id);
                _logger.LogInformation("DELETE api/user/{Id} - utilisateur supprimé avec succès", id);
                return NoContent();
            }
            catch (KeyNotFoundException)
            {
                _logger.LogWarning("DELETE api/user/{Id} - utilisateur introuvable", id);
                return NotFound($"L'utilisateur avec l'id {id} est introuvable.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la suppression de l'utilisateur {Id}", id);
                return StatusCode(500, $"Une erreur est survenue lors de la suppression de l'utilisateur avec l'id {id} : {ex.Message}");
            }
        }
    }
}
