using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosService.Configuration;
using ProductosService.Dto;
using System;
using System.Net.Http;
using System.Text.Json;

namespace ProductosService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly DbContextProducto _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public ProductosController(DbContextProducto context, IHttpClientFactory httpClientFactory)
        {
            _context = context; 
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> GetProductos()
        {
            var productos = await _context.Productos.ToListAsync();
            var client = _httpClientFactory.CreateClient("CategoriasService");

            var tasks = productos.Select(async pro =>
            {
                string  descripcion = "";

                var response = await client.GetAsync($"api/categorias/{pro.IdCategoria}");
                if (response.IsSuccessStatusCode)
                {
                    var productoJson = await response.Content.ReadAsStringAsync();
                    var producto = JsonSerializer.Deserialize<CategoriaDto>(productoJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (producto != null)
                    {
                        descripcion = producto.DescripcionCategoria;

                    }
                }

                return new ProductoDto
                {
                    IdProducto = pro.IdProducto,
                    CodigoProducto = pro.CodigoProducto,
                    NombreProducto = pro.NombreProducto,
                    DescripcionProducto = pro.DescripcionProducto,
                    PrecioUnitarioProducto = pro.PrecioUnitarioProducto,
                    ImagenProducto = pro.ImagenProducto,
                    IdCategoria = pro.IdCategoria,
                    DescripcionCategoria = descripcion
                };
            });

            var result = await Task.WhenAll(tasks);

            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProducto(int id)
        {
            var pro = await _context.Productos.FindAsync(id);
            if (pro == null)
                return NotFound();
            var client = _httpClientFactory.CreateClient("CategoriasService");

            string descripcion = "";
            var response = await client.GetAsync($"api/categorias/{pro.IdCategoria}");

            if (response.IsSuccessStatusCode)
            {
                var productoJson = await response.Content.ReadAsStringAsync();
                var producto = JsonSerializer.Deserialize<CategoriaDto>(productoJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (producto != null)
                {

                    descripcion = producto.DescripcionCategoria;
                }
            }

            var result = new ProductoDto
            {
                IdProducto = pro.IdProducto,
                CodigoProducto = pro.CodigoProducto,
                NombreProducto = pro.NombreProducto,
                DescripcionProducto = pro.DescripcionProducto,
                PrecioUnitarioProducto = pro.PrecioUnitarioProducto,
                ImagenProducto = pro.ImagenProducto,
                IdCategoria = pro.IdCategoria,
                DescripcionCategoria = descripcion
            };

            return Ok(result);
        }



        [HttpPost]
        public async Task<IActionResult> CrearProducto([FromBody] Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProducto), new { id = producto.IdProducto }, producto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditarProducto(int id, [FromBody] Producto producto)
        {
            if (id != producto.IdProducto)
                return BadRequest("El ID no coincide");

            _context.Entry(producto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Productos.Any(e => e.IdProducto == id))
                    return NotFound();
                else
                    throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound();

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return NoContent();
        }


    }
}
