namespace Evaluacion_Parcial_1.Models
{
    public class CompraDetalleModel
    {
        public int Id { get; set; }

        public int CompraId { get; set; }

        public int ProductoId { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }

        public CompraModel Compra { get; set; }

        public ProductoModel Producto { get; set; }
    }
}
