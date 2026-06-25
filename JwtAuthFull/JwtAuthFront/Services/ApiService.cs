using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using JwtAuthFront.Models;

namespace JwtAuthFront.Services
{
    public class ApiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl;

        public ApiService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _baseUrl = configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5247";
        }

        public async Task<AuthResponse?> LoginAsync(LoginViewModel model)
        {
            var payload = JsonSerializer.Serialize(new
            {
                username = model.Username,
                password = model.Password
            });

            var response = await _httpClient.PostAsync(
                $"{_baseUrl}/Auth/login",
                new StringContent(payload, Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<AuthResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        public async Task<AuthResponse?> RefreshAsync(string refreshToken)
        {
            var payload = JsonSerializer.Serialize(new
            {
                refreshToken = refreshToken
            });

            var response = await _httpClient.PostAsync(
                $"{_baseUrl}/Auth/refresh",
                new StringContent(payload, Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
                return null;

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<AuthResponse>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
        }

        public async Task<(bool ok, string message)> RegisterUserAsync(RegisterUserViewModel model)
        {
            var payload = JsonSerializer.Serialize(new
            {
                username = model.Username,
                password = model.Password,
                role = model.Role
            });

            var response = await _httpClient.PostAsync(
                $"{_baseUrl}/Users",
                new StringContent(payload, Encoding.UTF8, "application/json"));

            var body = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                return (true, "Usuário cadastrado com sucesso.");

            if (!string.IsNullOrWhiteSpace(body))
                return (false, body);

            return (false, "Não foi possível cadastrar o usuário.");
        }

        public async Task<List<UserItemViewModel>> GetUsersAsync(string token)
        {
            var request = new HttpRequestMessage(HttpMethod.Get, $"{_baseUrl}/Users");
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);

            if (!response.IsSuccessStatusCode)
                return new List<UserItemViewModel>();

            var json = await response.Content.ReadAsStringAsync();

            return JsonSerializer.Deserialize<List<UserItemViewModel>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<UserItemViewModel>();
        }

        public async Task<(bool ok, string message)> DeleteUserAsync(string token, string username)
        {
            var request = new HttpRequestMessage(
                HttpMethod.Delete,
                $"{_baseUrl}/Users?username={Uri.EscapeDataString(username)}");

            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            var body = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
                return (true, $"Usuário '{username}' removido com sucesso.");

            if (!string.IsNullOrWhiteSpace(body))
                return (false, body);

            return (false, "Não foi possível remover o usuário.");
        }
    }
}