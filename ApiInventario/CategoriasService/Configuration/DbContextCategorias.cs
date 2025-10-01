using CategoriasService.Dto;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace CategoriasService.Configuration
{
    public class DbContextCategorias: DbContext
    {
        public DbContextCategorias(DbContextOptions<DbContextCategorias> options) : base(options) { }

        public DbSet<CategoriaDto> Categoria { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CategoriaDto>(entity =>
            {
                entity.ToTable("CATEGORIAS");
                entity.HasKey(e => e.IdCategoria);

                entity.Property(e => e.IdCategoria).HasColumnName("ID_CATEGORIA");
                entity.Property(e => e.DescripcionCategoria).HasColumnName("DESCRIPCION_CATEGORIA");
                entity.Property(e => e.ActivoCategoria).HasColumnName("ACTIVO_CATEGORIA");

            });
        }
    }
}
