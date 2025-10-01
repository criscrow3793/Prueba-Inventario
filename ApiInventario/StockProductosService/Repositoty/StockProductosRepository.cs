using Microsoft.EntityFrameworkCore;
using StockProductosService.Configuration;
using StockProductosService.Dto;
using System.Text.Json;

namespace StockProductosService.Repositoty
{
    public class StockProductosRepository:IStockProductosRepository
    {
        private readonly DbContextStockProducto _context;
        private readonly IHttpClientFactory _httpClientFactory;
        public StockProductosRepository(DbContextStockProducto context, IHttpClientFactory httpClientFactory) {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        public async Task<bool> ActualizarCantidad(int id, int nuevaCantidad)
        {
            var stock = await _context.StockProductos.FindAsync(id);

            if (stock == null)
                return false;

            stock.CantidadActual = nuevaCantidad;
            stock.FechaActualiza = DateTime.Now;

            _context.Entry(stock).Property(s => s.CantidadActual).IsModified = true;
            _context.Entry(stock).Property(s => s.FechaActualiza).IsModified = true;

            await _context.SaveChangesAsync();

            return true;
        }

        public async Task CrearStock(StockProducto stock)
        {
            _context.StockProductos.Add(stock);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<StockProductoDto>> GetAll()
        {
            var stocks = await _context.StockProductos.ToListAsync();
            var client = _httpClientFactory.CreateClient("ProductosService");

            var tasks = stocks.Select(async stock =>
            {
                string codigo = "", nombre = "", descripcion = "", descripcionCategoria = "", imagenProducto = "";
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
                    DescripcionCategoria = descripcionCategoria,
                    ImagenProducto = imagenProducto,
                    PrecioUnitarioProducto = precioUnitario

                };
            });

            var result = await Task.WhenAll(tasks);
            return result;
        }

        public async Task<StockProductoDto> GetStock(int id)
        {
            var stock = await _context.StockProductos.FindAsync(id);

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
            return result;
        }
    }
}
