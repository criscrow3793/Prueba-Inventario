using Microsoft.AspNetCore.Mvc;
using ProductosService.Dto;

namespace ProductosService.Repository
{
    public interface IProductosRepository
    {
        Task<IEnumerable<ProductoDto>> GetProductos();
        Task<ProductoDto> GetProducto(int id);
        Task CrearProducto( Producto producto);
        Task<bool> EditarProducto(int id, Producto producto);
        Task<Producto> EliminarProducto(int id);
    }
}
