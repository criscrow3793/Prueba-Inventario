using CategoriasService.Configuration;
using CategoriasService.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CategoriasService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly ICategoriasRepository _context;
        public CategoriasController(ICategoriasRepository context)
        {
            _context = context;
        }
        [HttpGet]
        public async Task<IActionResult> GetCategorias()
        {
            var categorias = await _context.GetAll();
            return Ok(categorias);

        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategoria(int id)
        {
            var categorias = await _context.GetById(id);
            if (categorias == null) return NotFound();
            return Ok(categorias);
        }
    }
}
