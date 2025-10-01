using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Text.Json;
using TransaccionesService.Configuration;
using TransaccionesService.Dto;

namespace TransaccionesService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransaccionesController : ControllerBase
    {
        private readonly DbContextTransacciones _context;
        private readonly IHttpClientFactory _httpClientFactory;


        public TransaccionesController(DbContextTransacciones context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _context.Transacciones.ToListAsync();
            var client = _httpClientFactory.CreateClient("ProductosService");

            var tasks = productos.Select(async pro =>
            {
                string codigo = "", nombre = "", descripcion = "", descripcionCategoria = "";
                decimal precioUnitario = 0;
                int idCategoria = 0;
                var response = await client.GetAsync($"api/productos/{pro.IdProducto}");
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
                        precioUnitario = producto.PrecioUnitarioProducto;
                        idCategoria = producto.IdCategoria;

                    }
                }

                return new TransaccionDto
                {
                    IdTransaccion = pro.IdTransaccion,
                    IdProducto = pro.IdProducto,
                    Cantidad = pro.Cantidad,
                    FechaTransaccion = pro.FechaTransaccion,
                    ClienteId = pro.ClienteId,
                    TipoTransaccion = pro.TipoTransaccion,
                    PrecioTotal = pro.PrecioTotal,
                    CodigoProducto = codigo,
                    NombreProducto = nombre,
                    DescripcionProducto = descripcion,
                    PrecioUnitarioProducto = precioUnitario,
                    IdCategoria = idCategoria,
                    DescripcionCategoria = descripcionCategoria

                };
            });

            var result = await Task.WhenAll(tasks);

            return Ok(result);
        }





        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pro = await _context.Transacciones.FindAsync(id);
            if (pro == null)
                return NotFound();
            var client = _httpClientFactory.CreateClient("ProductosService");

            string codigo = "", nombre = "", descripcion = "", descripcionCategoria = "";
            decimal precioUnitario = 0;
            int idCategoria = 0; var response = await client.GetAsync($"api/productos/{pro.IdProducto}");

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
                    precioUnitario = producto.PrecioUnitarioProducto;
                    idCategoria = producto.IdCategoria;
                }
            }

            var result = new TransaccionDto
            {
                IdTransaccion = pro.IdTransaccion,
                IdProducto = pro.IdProducto,
                Cantidad = pro.Cantidad,
                FechaTransaccion = pro.FechaTransaccion,
                ClienteId = pro.ClienteId,
                TipoTransaccion = pro.TipoTransaccion,
                PrecioTotal = pro.PrecioTotal,
                CodigoProducto = codigo,
                NombreProducto = nombre,
                DescripcionProducto = descripcion,
                PrecioUnitarioProducto = precioUnitario,
                IdCategoria = idCategoria,
                DescripcionCategoria = descripcionCategoria

            };

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Transaccion transaccion)
        {
            transaccion.FechaTransaccion = DateTime.Now;

            _context.Transacciones.Add(transaccion);
            await _context.SaveChangesAsync();

            var client = _httpClientFactory.CreateClient("StockProductosService");

            var stockResponse = await client.GetAsync($"api/StockProductos/{transaccion.IdProducto}");
            if (!stockResponse.IsSuccessStatusCode)
                return BadRequest("No se pudo obtener el stocl del producto.");

            var stockJson = await stockResponse.Content.ReadAsStringAsync();
            var pro = JsonSerializer.Deserialize<StockProductoDto>(stockJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (pro == null)
                return BadRequest("no hay estock.");

            int nuevaCantidad = pro.CantidadActual;

            if (transaccion.TipoTransaccion.ToUpper() == "COMPRA")
                nuevaCantidad += transaccion.Cantidad;
            else if (transaccion.TipoTransaccion.ToUpper() == "VENTA")
                nuevaCantidad -= transaccion.Cantidad;

            var putContent = new StringContent(nuevaCantidad.ToString(), System.Text.Encoding.UTF8, "application/json");
            var updateResponse = await client.PutAsync($"api/StockProductos/{transaccion.IdProducto}", putContent);

            if (!updateResponse.IsSuccessStatusCode)
                return BadRequest("Error en la actualizacion");

            return CreatedAtAction(nameof(GetById), new { id = transaccion.IdTransaccion }, transaccion);
        }

    }
}
