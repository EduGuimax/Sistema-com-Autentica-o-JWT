namespace JwtAuthFront.Models
{
    public class DashboardViewModel
    {
        public string Username { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string ExpiresAt { get; set; } = string.Empty;

        public string? AccessToken { get; set; }
        public string? RefreshToken { get; set; }

        public List<UserItemViewModel> Users { get; set; } = new();

        public string? Message { get; set; }
        public string? Error { get; set; }
    }
}