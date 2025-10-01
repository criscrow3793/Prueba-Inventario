using Microsoft.EntityFrameworkCore;
using ProductosService.Configuration;
using ProductosService.Dto;
using System.Net.Http;
using System.Text.Json;

namespace ProductosService.Repository
{
    public class ProductosRepository : IProductosRepository
    {
        private readonly DbContextProducto _context;
        private readonly IHttpClientFactory _httpClientFactory;


        public ProductosRepository(DbContextProducto context, IHttpClientFactory httpClientFactory)
        {
            _context = context;
            _httpClientFactory = httpClientFactory;
        }
        public async Task CrearProducto(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> EditarProducto(int id, Producto producto)
        {
            if (id != producto.IdProducto)
                return false; 

            _context.Entry(producto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
                return true;
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Productos.Any(e => e.IdProducto == id))
                    return false; 
                else
                    throw;
            }

        }

        public async Task<Producto> EliminarProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
                return null;

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return producto;
        }

        public async Task<ProductoDto> GetProducto(int id)
        {
            var pro = await _context.Productos.FindAsync(id);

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
            return result;
        }

        public async Task<IEnumerable<ProductoDto>> GetProductos()
        {
            var productos = await _context.Productos.ToListAsync();
            var client = _httpClientFactory.CreateClient("CategoriasService");

            var tasks = productos.Select(async pro =>
            {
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
            return result;
        }
    }
}
