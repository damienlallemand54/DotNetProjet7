using System.ComponentModel.DataAnnotations;

namespace P7CreateRestApi.DTOs
{
    public class UserCreateDTO
    {
        [Required(ErrorMessage = "Le nom d'utilisateur est obligatoire.")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire.")]
        public string Password { get; set; }

        [Required(ErrorMessage = "Le nom et prénom sont obligatoires.")]
        public string Fullname { get; set; }

        [Required(ErrorMessage = "Le rôle est obligatoire.")]
        public string Role { get; set; }
    }
}