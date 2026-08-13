using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using EstudioGrabacionCRUD.Data;
using EstudioGrabacionCRUD.Models;

namespace EstudioGrabacionCRUD.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SalasController : ControllerBase
    {
        private readonly EstudioContext _context;

        public SalasController(EstudioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalaGrabacion>>> GetSalas()
        {
            return await _context.Salas.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SalaGrabacion>> GetSala(int id)
        {
            var sala = await _context.Salas.FindAsync(id);
            if (sala == null)
                return NotFound(new { mensaje = $"Sala con id {id} no encontrada." });

            return sala;
        }

        [HttpPost]
        public async Task<ActionResult<SalaGrabacion>> PostSala(SalaGrabacion sala)
        {
            _context.Salas.Add(sala);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSala), new { id = sala.SalaId }, sala);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutSala(int id, SalaGrabacion sala)
        {
            if (id != sala.SalaId)
                return BadRequest(new { mensaje = "El id de la ruta no coincide con el del cuerpo." });

            _context.Entry(sala).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SalaExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteSala(int id)
        {
            var sala = await _context.Salas.FindAsync(id);
            if (sala == null)
                return NotFound(new { mensaje = $"Sala con id {id} no encontrada." });

            _context.Salas.Remove(sala);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SalaExists(int id) =>
            _context.Salas.Any(e => e.SalaId == id);
    }
}