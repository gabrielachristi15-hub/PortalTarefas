using System.ComponentModel.DataAnnotations;

namespace PortalTarefas.Web.Validations
{
    public class PrazoFuturoAttribute : ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
            if (value == null)
                return true;

            if (value is DateTime prazo)
                return prazo.Date >= DateTime.Today;

            return false;
        }
    }
}