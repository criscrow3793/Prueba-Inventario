using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockProductosService.Configuration;
using StockProductosService.Dto;
using System.Text.Json;

namespace StockProductosService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockProductosController : ControllerBase
    {
        private readonly DbContextStockProducto _context;
        private readonly IHttpClientFactory _httpClientFactory;

        public StockProductosController(DbContextStockProducto context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStock(int id)
        {
            var stock = await _context.StockProductos.FindAsync(id);
            if (stock == null)
                return NotFound();
            var client = _httpClientFactory.CreateClient("ProductosService");

            string codigo = "", nombre = "", descripcion = "", descripcionCategoria = "";
            var response = await client.GetAsync($"api/productos/{stock.IdProducto}");

            if (response.IsSuccessStatusCode)
            {
                var productoJson = await response.Content.ReadAsStringAsync();
                var producto = JsonSerializer.Deserialize<ProductoDto>(productoJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (producto != null)
                {
                    codigo = producto.CodigoProducto;
                    nombre = producto.NombreProducto;
                    descripcion = producto.DescripcionProducto;
                    descripcionCategoria = producto.DescripcionCategoria;

                }
            }

            var result = new StockProductoDto
            {
                IdStock = stock.IdStock,
                IdProducto = stock.IdProducto,
                CantidadActual = stock.CantidadActual,
                FechaActualiza = stock.FechaActualiza,
                CodigoProducto = codigo,
                NombreProducto = nombre,
                DescripcionProducto = descripcion,
                DescripcionCategoria = descripcionCategoria

            };

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stocks = await _context.StockProductos.ToListAsync();
            var client = _httpClientFactory.CreateClient("ProductosService");

            var tasks = stocks.Select(async stock =>
            {
                string codigo = "", nombre = "", descripcion = "",descripcionCategoria="", imagenProducto="";
                decimal precioUnitario = 0;

                var response = await client.GetAsync($"api/productos/{stock.IdProducto}");
                if (response.IsSuccessStatusCode)
                {
                    var productoJson = await response.Content.ReadAsStringAsync();
                    var producto = JsonSerializer.Deserialize<ProductoDto>(productoJson,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    if (producto != null)
                    {
                        codigo = producto.CodigoProducto;
                        nombre = producto.NombreProducto;
                        descripcion = producto.DescripcionProducto;
                        descripcionCategoria = producto.DescripcionCategoria;
                        imagenProducto = producto.ImagenProducto;
                        precioUnitario = producto.PrecioUnitarioProducto;
                    }
                }

                return new StockProductoDto
                {
                    IdStock = stock.IdStock,
                    IdProducto = stock.IdProducto,
                    CantidadActual = stock.CantidadActual,
                    FechaActualiza = stock.FechaActualiza,
                    CodigoProducto = codigo,
                    NombreProducto = nombre,
                    DescripcionProducto = descripcion,
                    DescripcionCategoria=descripcionCategoria,
                    ImagenProducto=imagenProducto,
                    PrecioUnitarioProducto=precioUnitario
                    
                };
            });

            var result = await Task.WhenAll(tasks);

            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> CrearStock([FromBody] StockProducto stock)
        {
            _context.StockProductos.Add(stock);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetStock), new { id = stock.IdStock }, stock);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCantidad(int id, [FromBody] int nuevaCantidad)
        {
            var stock = await _context.StockProductos.FindAsync(id);

            if (stock == null)
                return NotFound();

            stock.CantidadActual = nuevaCantidad;
            stock.FechaActualiza = DateTime.Now;

            _context.Entry(stock).Property(s => s.CantidadActual).IsModified = true;
            _context.Entry(stock).Property(s => s.FechaActualiza).IsModified = true;

            await _context.SaveChangesAsync();

            return NoContent();
        }


    }
}
