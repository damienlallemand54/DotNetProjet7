using Microsoft.AspNetCore.Mvc;
using P7CreateRestApi.Models;
using P7CreateRestApi.Services;

namespace P7CreateRestApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly ILogger<LoginController> _logger;

        public LoginController(IUserService userService, ILogger<LoginController> logger)
        {
            _userService = userService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginModel loginModel)
        {
            _logger.LogInformation("Tentative de connexion pour l'utilisateur : {Username}", loginModel.Username);

            if (!ModelState.IsValid) return BadRequest(ModelState);

            try
            {
                var token = await _userService.Authenticate(
                    loginModel.Username, loginModel.Password);

                if (token == null)
                {
                    _logger.LogWarning("Échec de connexion pour l'utilisateur : {Username}", loginModel.Username);
                    return Unauthorized("Nom d'utilisateur ou mot de passe incorrect.");
                }

                _logger.LogInformation("Connexion réussie pour l'utilisateur : {Username}", loginModel.Username);
                return Ok(new { token });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erreur lors de la connexion pour l'utilisateur : {Username}", loginModel.Username);
                return StatusCode(500, $"Une erreur est survenue lors de la connexion : {ex.Message}");
            }
        }
    }
}
