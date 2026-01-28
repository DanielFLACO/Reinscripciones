using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoReinscripcionAPI.Data;
using ProyectoReinscripcionAPI.Models;

namespace ProyectoReinscripcionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProfesoresController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProfesoresController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Profesores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Profesor>>> GetProfesores()
        {
            return await _context.Profesores
                .Where(p => p.Estatus == "ACTIVO")
                .OrderBy(p => p.ApellidoPaterno)
                .ToListAsync();
        }

        // GET: api/Profesores/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Profesor>> GetProfesor(int id)
        {
            var profesor = await _context.Profesores.FindAsync(id);

            if (profesor == null)
            {
                return NotFound(new { message = "Profesor no encontrado" });
            }

            return Ok(profesor);
        }

        // GET: api/Profesores/5/grupos
        [HttpGet("{id}/grupos")]
        public async Task<ActionResult<object>> GetGruposProfesor(int id, [FromQuery] int? idPeriodo = null)
        {
            var profesor = await _context.Profesores.FindAsync(id);
            if (profesor == null)
            {
                return NotFound(new { message = "Profesor no encontrado" });
            }

            var query = _context.Grupos
                .Include(g => g.Materia)
                .Include(g => g.PeriodoEscolar)
                .Where(g => g.IdProfesor == id);

            if (idPeriodo.HasValue)
            {
                query = query.Where(g => g.IdPeriodo == idPeriodo.Value);
            }

            var grupos = await query
                .Select(g => new
                {
                    g.IdGrupo,
                    g.ClaveGrupo,
                    Materia = new
                    {
                        g.Materia.ClaveMateria,
                        g.Materia.NombreMateria,
                        g.Materia.Creditos
                    },
                    Periodo = g.PeriodoEscolar.NombrePeriodo,
                    g.Horario,
                    g.Aula,
                    g.CupoMaximo,
                    g.CupoDisponible,
                    Inscritos = g.CupoMaximo - g.CupoDisponible,
                    g.Modalidad
                })
                .ToListAsync();

            return Ok(new
            {
                Profesor = profesor.Nombre + " " + profesor.ApellidoPaterno,
                NumeroEmpleado = profesor.NumeroEmpleado,
                TotalGrupos = grupos.Count,
                Grupos = grupos
            });
        }

        // POST: api/Profesores
        [HttpPost]
        public async Task<ActionResult<Profesor>> PostProfesor(Profesor profesor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Validaciones de unicidad
            if (!string.IsNullOrWhiteSpace(profesor.NumeroEmpleado) &&
                await _context.Profesores.AnyAsync(p => p.NumeroEmpleado == profesor.NumeroEmpleado))
            {
                return BadRequest(new { message = "El número de empleado ya existe" });
            }

            if (!string.IsNullOrWhiteSpace(profesor.Email) &&
                await _context.Profesores.AnyAsync(p => p.Email == profesor.Email))
            {
                return BadRequest(new { message = "El email ya está registrado" });
            }

            profesor.Estatus = "ACTIVO";
            _context.Profesores.Add(profesor);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProfesor), new { id = profesor.IdProfesor }, profesor);
        }

        // PUT: api/Profesores/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutProfesor(int id, Profesor profesor)
        {
            if (id != profesor.IdProfesor)
            {
                return BadRequest(new { message = "El ID no coincide" });
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _context.Profesores.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Profesor no encontrado" });

            // Validar numero empleado unico (si cambió)
            if (!string.Equals(existing.NumeroEmpleado, profesor.NumeroEmpleado, StringComparison.OrdinalIgnoreCase) &&
     !string.IsNullOrWhiteSpace(profesor.NumeroEmpleado) &&
     await _context.Profesores.AnyAsync(p => p.NumeroEmpleado == profesor.NumeroEmpleado && p.IdProfesor != id))
            {
                return BadRequest(new { message = "Este número de empleado ya está registrado." });
            }


            // Validar email unico (si cambió)
            if (!string.IsNullOrWhiteSpace(profesor.Email) &&
                !string.Equals(existing.Email, profesor.Email, StringComparison.OrdinalIgnoreCase) &&
                await _context.Profesores.AnyAsync(p => p.Email == profesor.Email && p.IdProfesor != id))
            {
                return BadRequest(new { message = "El email ya está registrado" });
            }

            // Mapear campos permitidos
            existing.NumeroEmpleado = profesor.NumeroEmpleado;
            existing.Nombre = profesor.Nombre;
            existing.ApellidoPaterno = profesor.ApellidoPaterno;
            existing.ApellidoMaterno = profesor.ApellidoMaterno;
            existing.Email = profesor.Email;
            existing.Telefono = profesor.Telefono;
            existing.Especialidad = profesor.Especialidad;
            existing.Estatus = profesor.Estatus;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { message = "Profesor actualizado exitosamente" });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Profesores.Any(e => e.IdProfesor == id))
                {
                    return NotFound(new { message = "Profesor no encontrado" });
                }
                throw;
            }
        }

        // DELETE: api/Profesores/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProfesor(int id)
        {
            var profesor = await _context.Profesores.FindAsync(id);
            if (profesor == null)
            {
                return NotFound(new { message = "Profesor no encontrado" });
            }

            profesor.Estatus = "INACTIVO";
            await _context.SaveChangesAsync();

            return Ok(new { message = "Profesor dado de baja exitosamente" });
        }
    }
}