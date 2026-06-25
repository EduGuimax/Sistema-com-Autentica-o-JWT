 using System.ComponentModel.DataAnnotations;

namespace JwtAuthFront.Models
{
    public class RegisterUserViewModel
    {
        [Required(ErrorMessage = "Informe o usuário.")]
        [Display(Name = "Usuário")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Informe a senha.")]
        [MinLength(8, ErrorMessage = "A senha deve ter pelo menos 8 caracteres.")]
        [Display(Name = "Senha")]
        public string? Password { get; set; }

        [Required(ErrorMessage = "Informe o perfil.")]
        [Display(Name = "Perfil")]
        public string? Role { get; set; } = "user";
    }
}