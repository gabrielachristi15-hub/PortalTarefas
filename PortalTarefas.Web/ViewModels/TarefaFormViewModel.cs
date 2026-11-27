using System.ComponentModel.DataAnnotations;
using PortalTarefas.Web.Validations;

namespace PortalTarefas.Web.ViewModels
{
    public class TarefaFormViewModel
    {
        [Required(ErrorMessage = "O título é obrigatório.")]
        [StringLength(100, ErrorMessage = "O título deve ter até 100 caracteres.")]
        [Display(Name = "Título")]
        public string Titulo { get; set; } = string.Empty;

        [Display(Name = "Descrição")]
        public string Descricao { get; set; } = string.Empty;

        [Display(Name = "Prazo")]
        [DataType(DataType.Date)]
        [PrazoFuturo(ErrorMessage = "O prazo não pode estar no passado.")]
        public DateTime? Prazo { get; set; }
    }
}