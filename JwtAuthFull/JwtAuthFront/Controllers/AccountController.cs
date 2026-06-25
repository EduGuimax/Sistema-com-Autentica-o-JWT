using JwtAuthFront.Models;
using JwtAuthFront.Services;
using Microsoft.AspNetCore.Mvc;
using System.IdentityModel.Tokens.Jwt;

namespace JwtAuthFront.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApiService _apiService;

        public AccountController(ApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult Login()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("token")))
                return RedirectToAction("Index", "Home");

            return View(new LoginViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var auth = await _apiService.LoginAsync(model);

                if (auth == null || string.IsNullOrEmpty(auth.AccessToken))
                {
                    ViewBag.Erro = "Usuário ou senha inválidos.";
                    return View(model);
                }

                HttpContext.Session.SetString("token", auth.AccessToken);
                HttpContext.Session.SetString("refreshToken", auth.RefreshToken ?? "");

                if (auth.ExpiresAt.HasValue)
                    HttpContext.Session.SetString("expiresAt", auth.ExpiresAt.Value.ToString("dd/MM/yyyy HH:mm:ss"));

                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(auth.AccessToken);

                var username = jwt.Claims.FirstOrDefault(c =>
                    c.Type == "unique_name" ||
                    c.Type == "name" ||
                    c.Type.EndsWith("/name"))?.Value ?? model.Username ?? "";

                var role = jwt.Claims.FirstOrDefault(c =>
                    c.Type == "role" ||
                    c.Type.EndsWith("/role"))?.Value ?? "user";

                HttpContext.Session.SetString("username", username);
                HttpContext.Session.SetString("role", role);

                return RedirectToAction("Index", "Home");
            }
            catch
            {
                ViewBag.Erro = "Não foi possível conectar ao back-end. Pare a execução (Shift+F5), inicie JwtAuthApi e JwtAuthFront juntos, e confira se http://localhost:5247/swagger abre.";
                return View(model);
            }
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterUserViewModel());
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterUserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            try
            {
                var result = await _apiService.RegisterUserAsync(model);

                if (result.ok)
                {
                    TempData["Success"] = result.message;
                    return RedirectToAction("Login");
                }

                ViewBag.Erro = result.message;
                return View(model);
            }
            catch
            {
                ViewBag.Erro = "Não foi possível conectar ao back-end.";
                return View(model);
            }
        }

        [HttpPost]
        public async Task<IActionResult> RefreshToken(RefreshTokenViewModel model)
        {
            if (string.IsNullOrWhiteSpace(model.RefreshToken))
            {
                TempData["Error"] = "Informe um refresh token.";
                return RedirectToAction("Index", "Home");
            }

            try
            {
                var auth = await _apiService.RefreshAsync(model.RefreshToken);

                if (auth == null || string.IsNullOrEmpty(auth.AccessToken))
                {
                    TempData["Error"] = "Não foi possível gerar um novo access token.";
                    return RedirectToAction("Index", "Home");
                }

                HttpContext.Session.SetString("token", auth.AccessToken);
                HttpContext.Session.SetString("refreshToken", auth.RefreshToken ?? model.RefreshToken);

                if (auth.ExpiresAt.HasValue)
                    HttpContext.Session.SetString("expiresAt", auth.ExpiresAt.Value.ToString("dd/MM/yyyy HH:mm:ss"));

                var handler = new JwtSecurityTokenHandler();
                var jwt = handler.ReadJwtToken(auth.AccessToken);

                var username = jwt.Claims.FirstOrDefault(c =>
                    c.Type == "unique_name" ||
                    c.Type == "name" ||
                    c.Type.EndsWith("/name"))?.Value
                    ?? HttpContext.Session.GetString("username")
                    ?? "";

                var role = jwt.Claims.FirstOrDefault(c =>
                    c.Type == "role" ||
                    c.Type.EndsWith("/role"))?.Value
                    ?? HttpContext.Session.GetString("role")
                    ?? "user";

                HttpContext.Session.SetString("username", username);
                HttpContext.Session.SetString("role", role);

                TempData["Success"] = "Novo access token gerado com sucesso.";
                return RedirectToAction("Index", "Home");
            }
            catch
            {
                TempData["Error"] = "Erro ao tentar renovar o token.";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}