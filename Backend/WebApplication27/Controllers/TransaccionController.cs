using Microsoft.EntityFrameworkCore;
using WebApplication27.Data;
using WebApplication27.Models;
using WebApplication27.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace WebApplication27.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TransaccionController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TransaccionController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Transaccion>>> ObtenerTransaccion()
        {
            return await _context.transaccion.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Transaccion>> ObtenerTransaccionPorID(int id)
        {
            var transaccion = await _context.transaccion.FindAsync(id);

            if (transaccion == null)
            {
                return NotFound();
            }

            return transaccion;
        }

        [HttpPost]
        public async Task<IActionResult> CrearTransaccion(
    CreaTransaccionDTO dto)
        {
            var cripto = await _context.cripto
                .FirstOrDefaultAsync(c =>
                    c.simbolo == dto.simbolo);

            if (cripto == null)
            {
                return BadRequest("Criptomoneda no encontrada");
            }

            if (dto.cantidad <= 0)
            {
                return BadRequest(
                    "La cantidad debe ser mayor a cero."
                );
            }

            if (dto.accion == "venta")
            {
                var saldoActual = await _context.transaccion
                    .Where(t =>
                        t.UsuarioID == dto.UsuarioID &&
                        t.CriptoID == cripto.Id)
                    .SumAsync(t =>
                        t.tipo == "compra"
                            ? t.cantidad
                            : -t.cantidad);

                if (saldoActual < dto.cantidad)
                {
                    return BadRequest(
                        $"No posee suficientes {cripto.simbolo} para vender."
                    );
                }
            }

            var transaccion = new Transaccion
            {
                UsuarioID = dto.UsuarioID,
                CriptoID = cripto.Id,
                tipo = dto.accion,
                cantidad = dto.cantidad,
                precio = dto.precio,
                fechatransaccion = dto.fechatransaccion
            };

            _context.transaccion.Add(transaccion);

            await _context.SaveChangesAsync();

            return Ok(transaccion);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> ActualizarTransaccion(
            int id,
            Transaccion transaccionactualizada)
        {
            var transaccion = await _context.transaccion.FindAsync(id);

            if (transaccion == null)
            {
                return NotFound();
            }

            // NO modificar UsuarioID
            transaccion.CriptoID = transaccionactualizada.CriptoID;
            transaccion.tipo = transaccionactualizada.tipo;
            transaccion.cantidad = transaccionactualizada.cantidad;
            transaccion.precio = transaccionactualizada.precio;
            transaccion.fechatransaccion = transaccionactualizada.fechatransaccion;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> EliminarTransaccion(int id)
        {
            var transaccion = await _context.transaccion.FindAsync(id);

            if (transaccion == null)
            {
                return NotFound();
            }

            _context.transaccion.Remove(transaccion);

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet("Cartera/{usuarioId}")]
        public async Task<IActionResult> ObtenerCartera(int usuarioId)
        {
            var cartera = await _context.transaccion
                .Where(t => t.UsuarioID == usuarioId)
                .GroupBy(t => t.CriptoID)
                .Select(g => new
                {
                    CriptoID = g.Key,

                    Simbolo = _context.cripto
                        .Where(c => c.Id == g.Key)
                        .Select(c => c.simbolo)
                        .FirstOrDefault(),

                    Cantidad = g.Sum(t =>
                        t.tipo == "compra"
                            ? t.cantidad
                            : -t.cantidad)
                })
                .Where(x => x.Cantidad > 0)
                .ToListAsync();

            return Ok(cartera);
        }

        [HttpGet("Historial/{usuarioId}")]
        public async Task<IActionResult> ObtenerHistorial(int usuarioId)
        {
            var historial = await _context.transaccion
                .Where(t => t.UsuarioID == usuarioId)
                .OrderByDescending(t => t.fechatransaccion)
                .Select(t => new
                {
                    t.Id,

                    t.CriptoID,

                    Simbolo = _context.cripto
                        .Where(c => c.Id == t.CriptoID)
                        .Select(c => c.simbolo)
                        .FirstOrDefault(),

                    t.tipo,
                    t.cantidad,
                    t.precio,
                    t.fechatransaccion
                })
                .ToListAsync();

            return Ok(historial);
        }
    }
}