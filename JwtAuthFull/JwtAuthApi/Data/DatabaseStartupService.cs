namespace JwtAuthApi.Data
{
    public class DatabaseStartupService : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;
        private readonly ILogger<DatabaseStartupService> _logger;

        public DatabaseStartupService(
            IServiceProvider serviceProvider,
            IConfiguration configuration,
            ILogger<DatabaseStartupService> logger)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
            _logger = logger;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                var recreate = _configuration.GetValue<bool>("RecreateDatabaseOnStartup");

                DatabaseInitializer.Initialize(dbContext, recreate, _logger);
                _logger.LogInformation("Banco jwtauthdb OK. DemoMode={DemoMode}", _configuration.GetValue<bool>("DemoMode"));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Não foi possível preparar o banco. Verifique se o SQL Server está rodando e se Server=localhost está correto.");
            }

            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
