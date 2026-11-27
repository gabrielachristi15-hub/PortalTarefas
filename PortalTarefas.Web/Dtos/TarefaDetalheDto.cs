namespace PortalTarefas.Web.Dtos
{
    public class TarefaDetalheDto
    {
        public int Id { get; set; }

        public string Titulo { get; set; } = string.Empty;

        public string Descricao { get; set; } = string.Empty;

        public DateTime? Prazo { get; set; }

        public bool Concluida { get; set; }

        public string RowVersion { get; set; } = string.Empty;
    }
}