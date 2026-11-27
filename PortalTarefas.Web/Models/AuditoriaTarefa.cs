namespace PortalTarefas.Web.Models
{
    public class AuditoriaTarefa
    {
        public int Id { get; set; }

        public int TarefaId { get; set; }

        public string Acao { get; set; } = string.Empty;

        public DateTime DataRegistro { get; set; }
    }
}