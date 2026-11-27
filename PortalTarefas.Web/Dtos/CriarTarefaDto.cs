using System.ComponentModel.DataAnnotations;
using PortalTarefas.Web.Validations;

namespace PortalTarefas.Web.Dtos
{
    public class CriarTarefaDto
    {
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(100)]
        public string Titulo { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Descricao { get; set; }

        [PrazoFuturo(ErrorMessage = "O prazo não pode estar no passado.")]
        public DateTime? Prazo { get; set; }
    }
}