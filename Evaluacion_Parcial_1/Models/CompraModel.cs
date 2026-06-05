namespace Evaluacion_Parcial_1.Models
{
    public class CompraModel
    {
        public int Id { get; set; }

        public int ClienteId { get; set; }

        public DateTime FechaCompra { get; set; }

        public ClienteModel Cliente { get; set; }

        public ICollection<CompraDetalleModel> CompraDetalle { get; set; }
    }
}
