
using Microsoft.AspNetCore.Mvc;

namespace PortalTarefas.Web.Controllers
{
    [ApiController]
    [Route("api/comparacao/mvc")]
    public class ComparacaoController : ControllerBase
    {
        [HttpGet]
        public IActionResult Obter()
        {
            return Ok(new
            {
                abordagem = "MVC",
                mensagem = "Resposta gerada por um Controller MVC.",
                sucesso = true
            });
        }
    }
}
