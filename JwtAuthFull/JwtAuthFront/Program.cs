using JwtAuthFront.Services;

var builder = WebApplication.CreateBuilder(args);

// Porta fixa do FRONTEND para evitar conflito com a API.
builder.WebHost.ConfigureKestrel(options =>
{
    options.ListenLocalhost(5096);
});

// Serviços MVC
builder.Services.AddControllersWithViews();

// Sessão para guardar token, refresh token, username e role
builder.Services.AddSession(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.IdleTimeout = TimeSpan.FromMinutes(30);
});

// HttpClient para consumir a API (sempre http://localhost:5247)
builder.Services.AddHttpClient<ApiService>((sp, client) =>
{
    var baseUrl = sp.GetRequiredService<IConfiguration>()["ApiSettings:BaseUrl"]
        ?? "http://localhost:5247";
    client.BaseAddress = new Uri(baseUrl.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(30);
});

var app = builder.Build();

// Pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

// Projeto executado em HTTP local para evitar aviso de porta HTTPS durante a apresentação.
app.UseStaticFiles();

app.UseRouting();

app.UseSession();

app.UseAuthorization();

// Rota padrão começando na tela de login
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}");

app.Run();