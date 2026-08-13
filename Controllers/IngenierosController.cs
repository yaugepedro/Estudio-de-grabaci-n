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
    public class IngenierosController : ControllerBase
    {
        private readonly EstudioContext _context;

        public IngenierosController(EstudioContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<IngenieroSonido>>> GetIngenieros()
        {
            return await _context.Ingenieros.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<IngenieroSonido>> GetIngeniero(int id)
        {
            var ingeniero = await _context.Ingenieros.FindAsync(id);
            if (ingeniero == null)
                return NotFound(new { mensaje = $"Ingeniero con id {id} no encontrado." });

            return ingeniero;
        }

        [HttpPost]
        public async Task<ActionResult<IngenieroSonido>> PostIngeniero(IngenieroSonido ingeniero)
        {
            _context.Ingenieros.Add(ingeniero);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetIngeniero), new { id = ingeniero.IngenieroId }, ingeniero);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutIngeniero(int id, IngenieroSonido ingeniero)
        {
            if (id != ingeniero.IngenieroId)
                return BadRequest(new { mensaje = "El id de la ruta no coincide con el del cuerpo." });

            _context.Entry(ingeniero).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!IngenieroExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteIngeniero(int id)
        {
            var ingeniero = await _context.Ingenieros.FindAsync(id);
            if (ingeniero == null)
                return NotFound(new { mensaje = $"Ingeniero con id {id} no encontrado." });

            _context.Ingenieros.Remove(ingeniero);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool IngenieroExists(int id) =>
            _context.Ingenieros.Any(e => e.IngenieroId == id);
    }
}