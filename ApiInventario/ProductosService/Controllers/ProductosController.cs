using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosService.Configuration;
using ProductosService.Dto;
using ProductosService.Repository;
using System;
using System.Net.Http;
using System.Text.Json;

namespace ProductosService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly IProductosRepository _context;

        public ProductosController(IProductosRepository context)
        {
            _context = context; 
        }

        [HttpGet]
        public async Task<IActionResult> GetProductos()
        {
            var productos = await _context.GetProductos();
            return Ok(productos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProducto(int id)
        {
            var pro = await _context.GetProducto(id);
            if (pro == null)
                return NotFound();
           
            return Ok(pro);
        }



        [HttpPost]
        public async Task<IActionResult> CrearProducto([FromBody] Producto producto)
        {

            await _context.CrearProducto(producto);
            return CreatedAtAction(nameof(GetProducto), new { id = producto.IdProducto }, producto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> EditarProducto(int id, [FromBody] Producto producto)
        {
            var resultado = await _context.EditarProducto(id, producto);

            if (!resultado)
                return BadRequest("El producto no existe");

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarProducto(int id)
        {
            var producto = await _context.EliminarProducto(id);

            if (producto == null)
                return NotFound();

            return NoContent();
        }


    }
}
