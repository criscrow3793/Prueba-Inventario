using CategoriasService.Configuration;
using CategoriasService.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CategoriasService.Repository
{
    public class CategoriasRepository : ICategoriasRepository
    {
        private readonly DbContextCategorias _context;

        public CategoriasRepository(DbContextCategorias context)
        {
            _context = context;
        }
        public async Task<IEnumerable<CategoriaDto>> GetAll()
        {
            var categorias = await _context.Categoria.ToListAsync();
            return categorias;
        }

        public async Task<CategoriaDto> GetById(int id)
        {
            var categorias = await _context.Categoria.FindAsync(id);
            return categorias;
        }
    }
}
