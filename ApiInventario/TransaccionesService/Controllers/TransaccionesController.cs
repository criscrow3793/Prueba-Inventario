using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net.Http;
using System.Text.Json;
using TransaccionesService.Configuration;
using TransaccionesService.Dto;
using TransaccionesService.Repository;

namespace TransaccionesService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransaccionesController : ControllerBase
    {
        private readonly ITransaccionesRepository _context;


        public TransaccionesController(ITransaccionesRepository context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var productos = await _context.GetAll();
         
            return Ok(productos);
        }





        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var pro = await _context.GetById(id);
            if (pro == null)
                return NotFound();
           
            return Ok(pro);
        }

        [HttpPost]
        public async Task<IActionResult> Crear([FromBody] Transaccion transaccion)
        {
            try
            {
                await _context.Crear(transaccion);
                return CreatedAtAction(nameof(GetById), new { id = transaccion.IdTransaccion }, transaccion);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

    }
}
