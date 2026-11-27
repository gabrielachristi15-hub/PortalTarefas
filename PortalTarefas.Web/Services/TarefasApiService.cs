
using Microsoft.EntityFrameworkCore;
using PortalTarefas.Web.Data;
using PortalTarefas.Web.Dtos;
using PortalTarefas.Web.Models;

namespace PortalTarefas.Web.Services
{
    public class TarefasApiService
    {
        private readonly PortalTarefasDbContext _context;

        public TarefasApiService(PortalTarefasDbContext context)
        {
            _context = context;
        }

        // Listar tarefas com filtros, ordenação e paginação
        public async Task<ResultadoPaginadoDto<TarefaResumoDto>> ListarAsync(
            int pagina,
            int tamanho,
            string? ordenarPor,
            string? direcao,
            bool? concluida,
            string? busca)
        {
            var consulta = _context.Tarefas.AsNoTracking();

            if (concluida.HasValue)
                consulta = consulta.Where(t => t.Concluida == concluida.Value);

            if (!string.IsNullOrWhiteSpace(busca))
            {
                consulta = consulta.Where(t =>
                    t.Titulo.Contains(busca) ||
                    t.Descricao.Contains(busca));
            }

            var total = await consulta.CountAsync();

            var campo = (ordenarPor ?? "id").ToLowerInvariant();
            var sentido = (direcao ?? "asc").ToLowerInvariant();

            if (sentido != "asc" && sentido != "desc")
                throw new ArgumentException("Direção de ordenação inválida.");

            IOrderedQueryable<Tarefa> ordenada = campo switch
            {
                "id" => sentido == "desc"
                    ? consulta.OrderByDescending(t => t.Id)
                    : consulta.OrderBy(t => t.Id),

                "titulo" => sentido == "desc"
                    ? consulta.OrderByDescending(t => t.Titulo)
                    : consulta.OrderBy(t => t.Titulo),

                "prazo" => sentido == "desc"
                    ? consulta.OrderByDescending(t => t.Prazo)
                    : consulta.OrderBy(t => t.Prazo),

                "concluida" => sentido == "desc"
                    ? consulta.OrderByDescending(t => t.Concluida)
                    : consulta.OrderBy(t => t.Concluida),

                _ => throw new ArgumentException(
                    "Campo de ordenação não permitido.")
            };

            var itens = await ordenada
                .Skip((pagina - 1) * tamanho)
                .Take(tamanho)
                .Select(t => new TarefaResumoDto
                {
                    Id = t.Id,
                    Titulo = t.Titulo,
                    Concluida = t.Concluida,
                    Descricao = t.Descricao
                })
                .ToListAsync();

            return new ResultadoPaginadoDto<TarefaResumoDto>
            {
                Itens = itens,
                Pagina = pagina,
                Tamanho = tamanho,
                TotalRegistros = total
            };
        }

        // Consultar detalhes
        public async Task<TarefaDetalheDto?> ObterPorIdAsync(int id)
        {
            var tarefa = await _context.Tarefas
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);

            return tarefa == null ? null : Converter(tarefa);
        }

        // Cadastrar
        public async Task<TarefaDetalheDto> CriarAsync(CriarTarefaDto dto)
        {
            var tarefa = new Tarefa
            {
                Titulo = dto.Titulo,
                Descricao = dto.Descricao ?? string.Empty,
                Prazo = dto.Prazo,
                Concluida = false
            };

            _context.Tarefas.Add(tarefa);
            await _context.SaveChangesAsync();

            return Converter(tarefa);
        }

        // Atualizar
        public async Task<TarefaDetalheDto?> AtualizarAsync(
            int id,
            AtualizarTarefaDto dto)
        {
            var tarefa = await _context.Tarefas
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarefa == null)
                return null;

            byte[] versao;

            try
            {
                versao = Convert.FromBase64String(dto.RowVersion);
            }
            catch (FormatException)
            {
                throw new ArgumentException("Versão da tarefa inválida.");
            }

            if (versao.Length != 8)
                throw new ArgumentException("Versão da tarefa inválida.");

            _context.Entry(tarefa)
                .Property(t => t.RowVersion)
                .OriginalValue = versao;

            tarefa.Titulo = dto.Titulo;
            tarefa.Descricao = dto.Descricao ?? string.Empty;
            tarefa.Prazo = dto.Prazo;
            tarefa.Concluida = dto.Concluida;

            await _context.SaveChangesAsync();

            return Converter(tarefa);
        }

        // Excluir
        public async Task<bool> ExcluirAsync(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);

            if (tarefa == null)
                return false;

            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();

            return true;
        }

        // Converter entidade em DTO de detalhes
        private static TarefaDetalheDto Converter(Tarefa tarefa)
        {
            return new TarefaDetalheDto
            {
                Id = tarefa.Id,
                Titulo = tarefa.Titulo,
                Descricao = tarefa.Descricao,
                Prazo = tarefa.Prazo,
                Concluida = tarefa.Concluida,
                RowVersion = Convert.ToBase64String(tarefa.RowVersion)
            };
        }
    }
}
