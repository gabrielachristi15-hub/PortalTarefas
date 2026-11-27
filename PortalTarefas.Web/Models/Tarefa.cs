
namespace PortalTarefas.Web.Models
{
    public class Tarefa
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public DateTime? Prazo { get; set; }

        public bool Concluida { get; set; }

        public byte[] RowVersion { get; set; } = Array.Empty<byte>();
    }
}