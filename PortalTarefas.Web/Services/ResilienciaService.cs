using System.Net;

namespace PortalTarefas.Web.Services
{
    public class ResilienciaService
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ResilienciaService(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<string> TestarAsync()
        {
            var client = _httpClientFactory.CreateClient("Resiliencia");

            try
            {
                var resposta = await client.GetAsync(
                    "http://localhost:5192/api/resiliencia/falha");

                return $"Status HTTP: {(int)resposta.StatusCode}";
            }
            catch (Exception ex)
            {
                return $"Falha na requisição: {ex.Message}";
            }
        }
    }
}