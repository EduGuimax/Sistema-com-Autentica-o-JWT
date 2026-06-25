using System.ComponentModel.DataAnnotations;

namespace JwtAuthFront.Models
{
    public class RefreshTokenViewModel
    {
        [Required(ErrorMessage = "Informe o refresh token.")]
        [Display(Name = "Refresh Token")]
        public string? RefreshToken { get; set; }
    }
}