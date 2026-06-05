using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Evaluacion_Parcial_1.Models
{
    public class ClienteModel
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Apellido { get; set; }

        public string Email { get; set; }

        public string Telefono { get; set; }

        [ValidateNever]
        public ICollection<CompraModel> Compra { get; set; }
    }
}
