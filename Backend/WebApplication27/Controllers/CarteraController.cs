using Microsoft.EntityFrameworkCore;
using WebApplication27.Data;
using WebApplication27.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication27.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarteraController : ControllerBase
    {
        private readonly AppDbContext _context;

        //ACCESO AL SQL

        public CarteraController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cartera>>> ObtenerCartera()
        {
            return await _context.cartera.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Cartera>> ObtenerCarteraPorID(int id)
        {
            var cartera = await _context.cartera.FindAsync(id);
            if (cartera == null)
            {
                return NotFound();
            }
            return cartera;
        }

        [HttpPost]
        public async Task<ActionResult<Cartera>> CrearCartera(Cartera cartera)
        {
            _context.cartera.Add(cartera);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(ObtenerCarteraPorID),
                new { id = cartera.Id },
                cartera
                );
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Cartera>> ActualizarCartera(int id, Cartera carteraactualizada)
        {
            var cartera = await _context.cartera.FindAsync(id);

            if (cartera == null)
            {
                return NotFound();
            }

            cartera.UsuarioID = carteraactualizada.UsuarioID;
            cartera.CriptoID = carteraactualizada.CriptoID;
            cartera.cantidad = carteraactualizada.cantidad;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Cartera>> EliminarCartera(int id)
        {
            var cartera = await _context.cartera.FindAsync(id);
            if (cartera == null)
            {
                return NotFound();
            }
            _context.cartera.Remove(cartera);
            await _context.SaveChangesAsync();
            return NoContent();

        }
    }
}
