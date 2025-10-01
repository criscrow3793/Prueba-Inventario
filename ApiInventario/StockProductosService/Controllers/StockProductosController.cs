using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StockProductosService.Configuration;
using StockProductosService.Dto;
using StockProductosService.Repositoty;
using System.Text.Json;

namespace StockProductosService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StockProductosController : ControllerBase
    {
        private readonly IStockProductosRepository _context;
        public StockProductosController(IStockProductosRepository context)
        {
            _context = context;
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStock(int id)
        {
            var stock = await _context.GetStock(id);
            if (stock == null)
                return NotFound();
           

            return Ok(stock);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var stocks = await _context.GetAll();
            return Ok(stocks);
        }


        [HttpPost]
        public async Task<IActionResult> CrearStock([FromBody] StockProducto stock)
        {
            await _context.CrearStock(stock);
            return CreatedAtAction(nameof(GetStock), new { id = stock.IdStock }, stock);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarCantidad(int id, [FromBody] int nuevaCantidad)
        {
            var resultado = await _context.ActualizarCantidad(id, nuevaCantidad);

            if (!resultado)
                return NotFound();

            return NoContent();
        }


    }
}
