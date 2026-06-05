namespace Evaluacion_Parcial_1.Models.ViewModel
{
    public class CompraViewModel
    {
        public int ClienteId { get; set; }

        public List<ClienteModel> Cliente { get; set; }

        public List<ProductoModel> Producto { get; set; }

        public List<DetalleCompraVista> DetalleCompraVista { get; set; }
    }

    public class DetalleCompraVista
    {
        public int ProductoId { get; set; }

        public int Cantidad { get; set; }

        public decimal PrecioUnitario { get; set; }
    }
}
