
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PortalTarefas.Web.Dtos;
using PortalTarefas.Web.Services;
using Microsoft.AspNetCore.Authorization;

namespace PortalTarefas.Web.Controllers
{
   [Authorize]
[ApiController]
[Route("api/tarefas")]
[Produces("application/json")]
public class TarefasApiController : ControllerBase
    {
        private readonly TarefasApiService _service;

        public TarefasApiController(TarefasApiService service)
        {
            _service = service;
        }

        // GET: api/tarefas
        [Authorize(Roles = "Usuario,Administrador")]
        [HttpGet]
        [ProducesResponseType(typeof(ResultadoPaginadoDto<TarefaResumoDto>), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 400)]
        public async Task<IActionResult> Listar(
            [FromQuery] int pagina = 1,
            [FromQuery] int tamanho = 10,
            [FromQuery] string? ordenarPor = "id",
            [FromQuery] string? direcao = "asc",
            [FromQuery] bool? concluida = null,
            [FromQuery] string? busca = null)
        {
            if (pagina < 1)
                return BadRequest(CriarProblema(
                    400, "Página inválida", "A página deve ser maior que zero."));

            if (tamanho < 1 || tamanho > 50)
                return BadRequest(CriarProblema(
                    400, "Tamanho inválido",
                    "O tamanho deve estar entre 1 e 50."));

            try
            {
                var resultado = await _service.ListarAsync(
                    pagina, tamanho, ordenarPor, direcao, concluida, busca);

                return Ok(resultado);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(CriarProblema(
                    400, "Parâmetro inválido", ex.Message));
            }
        }

        // GET: api/tarefas/1
        [Authorize(Roles = "Usuario,Administrador")]
        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(TarefaDetalheDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> ObterPorId(int id)
        {
            var tarefa = await _service.ObterPorIdAsync(id);

            if (tarefa == null)
                return NotFound(CriarProblema(
                    404, "Tarefa não encontrada",
                    $"Não existe uma tarefa com o identificador {id}."));

            return Ok(tarefa);
        }

        // POST: api/tarefas
        [Authorize(Roles = "Usuario,Administrador")]
        [ValidateAntiForgeryToken]
        [HttpPost]
      
        [ProducesResponseType(typeof(TarefaDetalheDto), 201)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        public async Task<IActionResult> Criar(
            [FromBody] CriarTarefaDto dto)
        {
            var tarefa = await _service.CriarAsync(dto);

            return CreatedAtAction(
                nameof(ObterPorId),
                new { id = tarefa.Id },
                tarefa);
        }

        // PUT: api/tarefas/1
        [Authorize(Policy = "EditarOutraEquipe")]
        [ValidateAntiForgeryToken]
        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(TarefaDetalheDto), 200)]
        [ProducesResponseType(typeof(ValidationProblemDetails), 400)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        [ProducesResponseType(typeof(ProblemDetails), 409)]
        public async Task<IActionResult> Atualizar(
            int id,
            [FromBody] AtualizarTarefaDto dto)
        {
            try
            {
                var tarefa = await _service.AtualizarAsync(id, dto);

                if (tarefa == null)
                    return NotFound(CriarProblema(
                        404, "Tarefa não encontrada",
                        $"Não existe uma tarefa com o identificador {id}."));

                return Ok(tarefa);
            }
            catch (DbUpdateConcurrencyException)
            {
                return Conflict(CriarProblema(
                    409, "Conflito de concorrência",
                    "A tarefa foi alterada por outra operação. Consulte os dados atuais e tente novamente."));
            }
            catch (ArgumentException ex)
            {
                return BadRequest(CriarProblema(
                    400, "Versão inválida", ex.Message));
            }
        }

        // DELETE: api/tarefas/1
        [Authorize(Roles = "Administrador")]
        [ValidateAntiForgeryToken]
        [HttpDelete("{id:int}")]
        [ProducesResponseType(204)]
        [ProducesResponseType(typeof(ProblemDetails), 404)]
        public async Task<IActionResult> Excluir(int id)
        {
            var excluida = await _service.ExcluirAsync(id);

            if (!excluida)
                return NotFound(CriarProblema(
                    404, "Tarefa não encontrada",
                    $"Não existe uma tarefa com o identificador {id}."));

            return NoContent();
        }

               // Criar resposta padronizada de erro
        private ProblemDetails CriarProblema(
            int status,
            string titulo,
            string detalhe)
        {
            return new ProblemDetails
            {
                Status = status,
                Title = titulo,
                Detail = detalhe,
                Instance = HttpContext.Request.Path
            };
        }

        // GET: api/tarefas/verificar-administrador
        [HttpGet("verificar-administrador")]
        [Authorize(Roles = "Administrador")]
        public IActionResult VerificarAcessoAdministrador()
        {
            return Ok(new
            {
                mensagem = "Acesso autorizado para administrador."
            });
        }
    }
}

