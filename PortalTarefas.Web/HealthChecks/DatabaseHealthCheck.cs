using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using PortalTarefas.Web.Data;

namespace PortalTarefas.Web.HealthChecks
{
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly IConfiguration _configuration;

        public DatabaseHealthCheck(
            IServiceScopeFactory scopeFactory,
            IConfiguration configuration)
        {
            _scopeFactory = scopeFactory;
            _configuration = configuration;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            if (_configuration.GetValue<bool>(
                "HealthChecks:SimularBancoIndisponivel"))
            {
                return HealthCheckResult.Unhealthy(
                    "Indisponibilidade do banco simulada para teste.");
            }

            try
            {
                using var scope = _scopeFactory.CreateScope();

                var db = scope.ServiceProvider
                    .GetRequiredService<PortalTarefasDbContext>();

                var conectado = await db.Database.CanConnectAsync(
                    cancellationToken);

                if (conectado)
                {
                    return HealthCheckResult.Healthy(
                        "Banco de dados disponível.");
                }

                return HealthCheckResult.Unhealthy(
                    "Banco de dados indisponível.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy(
                    "Falha ao verificar o banco de dados.", ex);
            }
        }
    }
}