using Microsoft.AspNetCore.Mvc;
using StockProductosService.Dto;

namespace StockProductosService.Repositoty
{
    public interface IStockProductosRepository
    {
        Task<StockProductoDto> GetStock(int id);
        Task<IEnumerable<StockProductoDto>> GetAll();
        Task CrearStock(StockProducto stock);
        Task<bool> ActualizarCantidad(int id, int nuevaCantidad);

    }
}
