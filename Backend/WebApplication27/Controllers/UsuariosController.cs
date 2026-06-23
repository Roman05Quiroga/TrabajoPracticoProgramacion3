using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication27.Data;
using WebApplication27.DTOs;
using WebApplication27.Models;

namespace WebApplication27.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly AppDbContext _context;
        public UsuariosController(AppDbContext context)
        {
            _context = context;
        }
        // GET: UsuariosController
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Usuarios>>> GetUsuarios()
        {
            return await _context.usuarios.ToListAsync();
        }

        //CREAR USUARIOS
        [HttpPost]
        public async Task<ActionResult<Usuarios>> CrearUsuarios(Usuarios usuario)
        {

            _context.usuarios.Add(usuario);
            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetUsuarios),
                new { id = usuario.Id },
                usuario
                );
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Usuarios>> ObtenerUsuarioPorID(int id)
        {
            var usuario = await _context.usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }
            return usuario;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Usuarios>> ActualizarUsuarios(int id,Usuarios usuarios)
        {
            if (id != usuarios.Id)
            {
                return BadRequest();
            }

            _context.Entry(usuarios).State = EntityState.Modified;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<Usuarios>> EliminarUsuarios(int id)
        {
            var usuario = await _context.usuarios.FindAsync(id);
            if (usuario == null)
            {
                return NotFound();
            }
            _context.usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpPost("Login")]
        public async Task<ActionResult<Usuarios>> Login(LoginDTO login)
        {
            var usuario = await _context.usuarios
                .FirstOrDefaultAsync(u =>
                    u.email == login.email &&
                    u.password == login.contrasenia);

            if (usuario == null)
            {
                return Unauthorized("Email o contraseña incorrectos");
            }

            return Ok(usuario);
        }

    }
}