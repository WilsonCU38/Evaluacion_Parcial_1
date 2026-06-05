using Microsoft.EntityFrameworkCore;

namespace Evaluacion_Parcial_1.Models
{
    public class EvaluacionDBContext : DbContext
    {
        public EvaluacionDBContext(DbContextOptions<EvaluacionDBContext> options) : base(options) { }

        public DbSet<ProductoModel> Producto { get; set; }

        public DbSet<ClienteModel> Cliente { get; set; }

        public DbSet<CompraModel> Compra { get; set; }

        public DbSet<CompraDetalleModel> CompraDetalle { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ProductoModel>()
                .Property(p => p.Precio)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CompraDetalleModel>()
                .Property(p => p.PrecioUnitario)
                .HasPrecision(18, 2);
        }
    }
}
