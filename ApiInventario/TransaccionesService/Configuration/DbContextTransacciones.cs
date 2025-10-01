using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using TransaccionesService.Dto;

namespace TransaccionesService.Configuration
{
    public class DbContextTransacciones: DbContext
    {
        public DbContextTransacciones(DbContextOptions<DbContextTransacciones> options) : base(options) { }

        public DbSet<Transaccion> Transacciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Transaccion>(entity =>
            {
                entity.ToTable("TRANSACCIONES");
                entity.HasKey(e => e.IdTransaccion);

                entity.Property(e => e.IdTransaccion).HasColumnName("ID_TRANSACCION");
                entity.Property(e => e.IdProducto).HasColumnName("ID_PRODUCTO");
                entity.Property(e => e.Cantidad).HasColumnName("CANTIDAD");
                entity.Property(e => e.FechaTransaccion).HasColumnName("FECHA_TRANSACCION");
                entity.Property(e => e.ClienteId).HasColumnName("CLIENTE_ID");
                entity.Property(e => e.TipoTransaccion).HasColumnName("TIPO_TRANSACCION");
                entity.Property(e => e.PrecioTotal).HasColumnName("PRECIO_TOTAL");
            });
        }
    }
}
