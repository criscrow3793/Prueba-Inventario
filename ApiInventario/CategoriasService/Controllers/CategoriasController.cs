using CategoriasService.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CategoriasService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly DbContextCategorias _context;
        public CategoriasController(DbContextCategorias context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetCategorias()
        {
            var categorias = await _context.Categoria.ToListAsync();
            return Ok(categorias);

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoria(int id)
        {
            var categorias = await _context.Categoria.FindAsync(id);
            if (categorias == null) return NotFound();
            return Ok(categorias);
        }
    }
}
