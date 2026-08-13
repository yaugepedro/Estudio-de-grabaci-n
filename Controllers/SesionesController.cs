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
    public class SesionesController : ControllerBase
    {
        private readonly EstudioContext _context;

        public SesionesController(EstudioContext context)
        {
            _context = context;
        }

        // GET: api/sesiones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SesionGrabacion>>> GetSesiones()
        {
            return await _context.Sesiones
                .Include(s => s.Cliente)
                .Include(s => s.Sala)
                .Include(s => s.Ingeniero)
                .ToListAsync();
        }

        // GET: api/sesiones/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SesionGrabacion>> GetSesion(int id)
        {
            var sesion = await _context.Sesiones
                .Include(s => s.Cliente)
                .Include(s => s.Sala)
                .Include(s => s.Ingeniero)
                .FirstOrDefaultAsync(s => s.SesionId == id);

            if (sesion == null)
                return NotFound(new { mensaje = $"Sesion con id {id} no encontrada." });

            return sesion;
        }

        // GET: api/sesiones/disponibilidad?salaId=1&inicio=...&fin=...
        [HttpGet("disponibilidad")]
        public async Task<ActionResult<bool>> VerificarDisponibilidad(
            [FromQuery] int salaId, [FromQuery] DateTime inicio, [FromQuery] DateTime fin)
        {
            bool ocupada = await _context.Sesiones.AnyAsync(s =>
                s.SalaId == salaId &&
                s.Estado != EstadoSesion.Cancelada &&
                s.FechaHoraInicio < fin &&
                inicio < s.FechaHoraFin);

            return Ok(new { disponible = !ocupada });
        }

        // POST: api/sesiones
        [HttpPost]
        public async Task<ActionResult<SesionGrabacion>> PostSesion(SesionGrabacion sesion)
        {
            if (sesion.FechaHoraFin <= sesion.FechaHoraInicio)
                return BadRequest(new { mensaje = "La fecha de fin debe ser posterior a la de inicio." });

            bool ocupada = await _context.Sesiones.AnyAsync(s =>
                s.SalaId == sesion.SalaId &&
                s.Estado != EstadoSesion.Cancelada &&
                s.FechaHoraInicio < sesion.FechaHoraFin &&
                sesion.FechaHoraInicio < s.FechaHoraFin);

            if (ocupada)
                return Conflict(new { mensaje = "La sala ya está reservada en ese horario." });

            _context.Sesiones.Add(sesion);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetSesion), new { id = sesion.SesionId }, sesion);
        }

        // PUT: api/sesiones/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutSesion(int id, SesionGrabacion sesion)
        {
            if (id != sesion.SesionId)
                return BadRequest(new { mensaje = "El id de la ruta no coincide con el del cuerpo." });

            if (sesion.FechaHoraFin <= sesion.FechaHoraInicio)
                return BadRequest(new { mensaje = "La fecha de fin debe ser posterior a la de inicio." });

            bool ocupada = await _context.Sesiones.AnyAsync(s =>
                s.SesionId != id &&
                s.SalaId == sesion.SalaId &&
                s.Estado != EstadoSesion.Cancelada &&
                s.FechaHoraInicio < sesion.FechaHoraFin &&
                sesion.FechaHoraInicio < s.FechaHoraFin);

            if (ocupada)
                return Conflict(new { mensaje = "La sala ya está reservada en ese horario." });

            _context.Entry(sesion).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!SesionExists(id))
                    return NotFound();
                throw;
            }

            return NoContent();
        }

        // DELETE: api/sesiones/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador")]
        public async Task<IActionResult> DeleteSesion(int id)
        {
            var sesion = await _context.Sesiones.FindAsync(id);
            if (sesion == null)
                return NotFound(new { mensaje = $"Sesion con id {id} no encontrada." });

            _context.Sesiones.Remove(sesion);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool SesionExists(int id) =>
            _context.Sesiones.Any(e => e.SesionId == id);
    }
}