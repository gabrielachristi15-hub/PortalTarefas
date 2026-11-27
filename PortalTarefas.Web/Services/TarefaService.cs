
using System.Data;
using Microsoft.EntityFrameworkCore;
using PortalTarefas.Web.Data;
using PortalTarefas.Web.Models;

namespace PortalTarefas.Web.Services
{
    public class TarefaService
    {
        private readonly PortalTarefasDbContext _context;

        public TarefaService(PortalTarefasDbContext context)
        {
            _context = context;
        }

        // Listar tarefas com filtro
        public async Task<List<Tarefa>> ListarAsync(bool? concluida = null)
        {
            var consulta = _context.Tarefas.AsNoTracking();

            if (concluida.HasValue)
                consulta = consulta.Where(t => t.Concluida == concluida.Value);

            return await consulta.ToListAsync();
        }

        // Consultar tarefa por ID
        public async Task<Tarefa?> ObterPorIdAsync(int id)
        {
            return await _context.Tarefas
                .AsNoTracking()
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        // Cadastrar tarefa
        public async Task<Tarefa> AdicionarAsync(Tarefa tarefa)
        {
            _context.Tarefas.Add(tarefa);
            await _context.SaveChangesAsync();

            return tarefa;
        }

        // Transação com auditoria e rollback
        public async Task<bool> AtualizarComAuditoriaAsync(
            int id,
            string novoTitulo,
            bool provocarRollback = false)
        {
            await using var transacao =
                await _context.Database.BeginTransactionAsync();

            try
            {
                var tarefa = await _context.Tarefas
                    .FirstOrDefaultAsync(t => t.Id == id);

                if (tarefa == null)
                    throw new KeyNotFoundException("Tarefa não encontrada.");

                tarefa.Titulo = novoTitulo;

                _context.AuditoriasTarefas.Add(new AuditoriaTarefa
                {
                    TarefaId = id,
                    Acao = "Título da tarefa atualizado",
                    DataRegistro = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();

                if (provocarRollback)
                {
                    await transacao.RollbackAsync();
                    return false;
                }

                await transacao.CommitAsync();
                return true;
            }
            catch
            {
                await transacao.RollbackAsync();
                throw;
            }
        }

        // Controle de concorrência
        public async Task AtualizarComConcorrenciaAsync(
            int id,
            string novoTitulo,
            byte[] rowVersionOriginal)
        {
            var tarefa = await _context.Tarefas
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tarefa == null)
                throw new KeyNotFoundException("Tarefa não encontrada.");

            tarefa.Titulo = novoTitulo;

            _context.Entry(tarefa)
                .Property(t => t.RowVersion)
                .OriginalValue = rowVersionOriginal;

            await _context.SaveChangesAsync();
        }

        // Resumo usando Entity Framework Core
        public async Task<PainelTarefasResumo> ObterResumoEfAsync(
            string? titulo = null)
        {
            var consulta = _context.Tarefas.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(titulo))
                consulta = consulta.Where(t => t.Titulo.Contains(titulo));

            var resumo = await consulta
                .GroupBy(t => 1)
                .Select(g => new PainelTarefasResumo
                {
                    Total = g.Count(),
                    Concluidas = g.Count(t => t.Concluida),
                    Pendentes = g.Count(t => !t.Concluida)
                })
                .FirstOrDefaultAsync();

            return resumo ?? new PainelTarefasResumo();
        }

        // Resumo usando ADO.NET
        public async Task<PainelTarefasResumo> ObterResumoAdoAsync(
            string? titulo = null)
        {
            var conexao = _context.Database.GetDbConnection();

            bool fecharConexao =
                conexao.State != ConnectionState.Open;

            if (fecharConexao)
                await conexao.OpenAsync();

            try
            {
                await using var comando = conexao.CreateCommand();

                // Executar como instrução SQL, não como procedimento armazenado
                comando.CommandType = CommandType.Text;

                comando.CommandText = @"
                    SELECT
                        COUNT(*) AS Total,
                        COALESCE(SUM(
                            CASE WHEN Concluida = 1 THEN 1 ELSE 0 END
                        ), 0),
                        COALESCE(SUM(
                            CASE WHEN Concluida = 0 THEN 1 ELSE 0 END
                        ), 0)
                    FROM Tarefas
                    WHERE (@titulo IS NULL
                        OR Titulo LIKE N'%' + @titulo + N'%')";

                var parametro = comando.CreateParameter();

                parametro.ParameterName = "@titulo";
                parametro.DbType = DbType.String;
                parametro.Size = 100;
                parametro.Value = string.IsNullOrWhiteSpace(titulo)
                    ? DBNull.Value
                    : titulo;

                comando.Parameters.Add(parametro);

                await using var leitor = await comando.ExecuteReaderAsync();

                if (await leitor.ReadAsync())
                {
                    return new PainelTarefasResumo
                    {
                        Total = leitor.GetInt32(0),
                        Concluidas = leitor.GetInt32(1),
                        Pendentes = leitor.GetInt32(2)
                    };
                }

                return new PainelTarefasResumo();
            }
            finally
            {
                if (fecharConexao)
                    await conexao.CloseAsync();
            }
        }
    }
}
