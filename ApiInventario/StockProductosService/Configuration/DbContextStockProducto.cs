using Microsoft.EntityFrameworkCore;
using StockProductosService.Dto;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace StockProductosService.Configuration
{
    public class DbContextStockProducto : DbContext
    {
        public DbContextStockProducto(DbContextOptions<DbContextStockProducto> options)
            : base(options)
        {
        }

        public DbSet<StockProducto> StockProductos { get; set; } 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<StockProducto>(entity =>
            {
                entity.ToTable("STOCK_PRODUCTOS");

                entity.HasKey(e => e.IdStock);

                entity.Property(e => e.IdStock).HasColumnName("ID_STOCK");
                entity.Property(e => e.IdProducto).HasColumnName("ID_PRODUCTO");
                entity.Property(e => e.CantidadActual).HasColumnName("CANTIDAD_ACTUAL");
                entity.Property(e => e.FechaActualiza).HasColumnName("FECHA_ACTUALIZA");
            });
        }
    }
}
