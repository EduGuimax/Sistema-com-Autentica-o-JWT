using System.ComponentModel.DataAnnotations;

namespace JwtAuthFront.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Informe o usuário.")]
        [Display(Name = "Usuário")]
        public string? Username { get; set; }

        [Required(ErrorMessage = "Informe a senha.")]
        [Display(Name = "Senha")]
        public string? Password { get; set; }
    }
}