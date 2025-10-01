using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using TransaccionesService.Configuration;
using TransaccionesService.Dto;

namespace TransaccionesService.Repository
{
    public class TransaccionesRepository:ITransaccionesRepository
    {
        private readonly DbContextTransacciones _context;
        private readonly IHttpClientFactory _httpClientFactory;


        public TransaccionesRepository(DbContextTransacciones context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }

        public async Task Crear(Transaccion transaccion)
        {
            transaccion.FechaTransaccion = DateTime.Now;

            _context.Transacciones.Add(transaccion);
            await _context.SaveChangesAsync();

            var client = _httpClientFactory.CreateClient("StockProductosService");

            var stockResponse = await client.GetAsync($"api/StockProductos/{transaccion.IdProducto}");
            if (!stockResponse.IsSuccessStatusCode)
                throw new Exception("No se pudo obtener el stock del producto.");

            var stockJson = await stockResponse.Content.ReadAsStringAsync();
            var pro = JsonSerializer.Deserialize<StockProductoDto>(stockJson,
                new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            if (pro == null)
                throw new Exception("No hay stock.");

            int nuevaCantidad = pro.CantidadActual;

            if (transaccion.TipoTransaccion.ToUpper() == "COMPRA")
                nuevaCantidad += transaccion.Cantidad;
            else if (transaccion.TipoTransaccion.ToUpper() == "VENTA")
                nuevaCantidad -= transaccion.Cantidad;

            var putContent = new StringContent(nuevaCantidad.ToString(), System.Text.Encoding.UTF8, "application/json");
            var updateResponse = await client.PutAsync($"api/StockProductos/{transaccion.IdProducto}", putContent);

            if (!updateResponse.IsSuccessStatusCode)
                throw new Exception("Error en la actualización");
        }

        public async Task<IEnumerable<TransaccionDto>> GetAll()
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
            return result;
        }

        public async Task<TransaccionDto> GetById(int id)
        {
            var pro = await _context.Transacciones.FindAsync(id);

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
            return result;
        }
    }
}
