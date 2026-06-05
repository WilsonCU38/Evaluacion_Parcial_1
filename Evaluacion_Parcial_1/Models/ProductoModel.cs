using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Evaluacion_Parcial_1.Models
{
    public class ProductoModel
    {
        public int Id { get; set; }

        public string Nombre { get; set; }

        public string Talla { get; set; }

        public string Color { get; set; }

        public decimal Precio { get; set; }

        [ValidateNever]
        public ICollection<CompraDetalleModel> CompraDetalle {  get; set; }
    }
}
