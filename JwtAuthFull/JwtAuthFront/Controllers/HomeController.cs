using JwtAuthFront.Models;
using JwtAuthFront.Services;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace JwtAuthFront.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApiService _apiService;

        public HomeController(ApiService apiService)
        {
            _apiService = apiService;
        }

        public async Task<IActionResult> Index()
        {
            var token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            var model = new DashboardViewModel
            {
                Username = HttpContext.Session.GetString("username") ?? "",
                Role = HttpContext.Session.GetString("role") ?? "user",
                ExpiresAt = HttpContext.Session.GetString("expiresAt") ?? "",
                AccessToken = HttpContext.Session.GetString("token"),
                RefreshToken = HttpContext.Session.GetString("refreshToken"),
                Message = TempData["Success"]?.ToString(),
                Error = TempData["Error"]?.ToString()
            };

            model.Users = await _apiService.GetUsersAsync(token);

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteUser(string username)
        {
            var token = HttpContext.Session.GetString("token");
            var role = HttpContext.Session.GetString("role");
            var currentUser = HttpContext.Session.GetString("username");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            if (!string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Apenas admin pode remover usuários.";
                return RedirectToAction("Index");
            }

            if (string.IsNullOrWhiteSpace(username))
            {
                TempData["Error"] = "Usuário inválido para remoção.";
                return RedirectToAction("Index");
            }

            if (string.Equals(username, currentUser, StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "Você não pode remover o próprio usuário logado.";
                return RedirectToAction("Index");
            }

            var result = await _apiService.DeleteUserAsync(token, username);

            if (result.ok)
                TempData["Success"] = result.message;
            else
                TempData["Error"] = result.message;

            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            var token = HttpContext.Session.GetString("token");

            if (string.IsNullOrEmpty(token))
                return RedirectToAction("Login", "Account");

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}