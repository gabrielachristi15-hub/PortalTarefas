namespace PortalTarefas.Web.Dtos
{
    public class ResultadoPaginadoDto<T>
    {
        public List<T> Itens { get; set; } = new();

        public int Pagina { get; set; }

        public int Tamanho { get; set; }

        public int TotalRegistros { get; set; }

        public int TotalPaginas =>
            (int)Math.Ceiling((double)TotalRegistros / Tamanho);
    }
}