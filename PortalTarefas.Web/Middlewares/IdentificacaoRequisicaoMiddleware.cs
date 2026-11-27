using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace PortalTarefas.Web.Middlewares
{
    public class IdentificacaoRequisicaoMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<IdentificacaoRequisicaoMiddleware> _logger;

        public IdentificacaoRequisicaoMiddleware(
            RequestDelegate next,
            ILogger<IdentificacaoRequisicaoMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var identificador = Guid.NewGuid().ToString();

            context.Response.Headers["X-Request-ID"] = identificador;

            _logger.LogInformation(
                "Requisição recebida: {Method} {Path} RequestId: {RequestId}",
                context.Request.Method,
                context.Request.Path,
                identificador);

            await _next(context);

            _logger.LogInformation(
                "Requisição finalizada com status {StatusCode} RequestId: {RequestId}",
                context.Response.StatusCode,
                identificador);
        }
    }
}