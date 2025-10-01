using Microsoft.EntityFrameworkCore;
using ProductosService.Dto;
using System;

namespace ProductosService.Configuration
{
    public partial class DbContextProducto: DbContext
    {

        public DbContextProducto(DbContextOptions<DbContextProducto> options) : base(options) { }

        public DbSet<Producto> Productos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Producto>(entity =>
            {
                entity.ToTable("productos"); 
                entity.HasKey(e => e.IdProducto);

                entity.Property(e => e.IdProducto).HasColumnName("ID_PRODUCTO");
                entity.Property(e => e.CodigoProducto).HasColumnName("CODIGO_PRODUCTO");
                entity.Property(e => e.NombreProducto).HasColumnName("NOMBRE_PRODUCTO");
                entity.Property(e => e.DescripcionProducto).HasColumnName("DESCRIPCION_PRODUCTO");
                entity.Property(e => e.PrecioUnitarioProducto).HasColumnName("PRECIO_UNITARIO_PRODUCTO");
                entity.Property(e => e.ImagenProducto).HasColumnName("IMAGEN_PRODUCTO");
                entity.Property(e => e.IdCategoria).HasColumnName("ID_CATEGORIA");
            });
        }
    }
}
