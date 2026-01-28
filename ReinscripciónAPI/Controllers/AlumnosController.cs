using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoReinscripcionAPI.Data;
using ProyectoReinscripcionAPI.Models;

namespace ProyectoReinscripcionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlumnosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AlumnosController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Alumnos
        [HttpGet]
        public async Task<ActionResult<IEnumerable<object>>> GetAlumnos()
        {
                var alumnos = await _context.Alumnos
                .Include(a => a.Carrera)
                .Include(a => a.Tutor)
                .Where(a => a.Estatus == "ACTIVO")
                .Select(a => new 
                {
                    a.IdAlumno,
                    a.Matricula,
                    a.Nombre,
                    a.ApellidoPaterno,
                    a.ApellidoMaterno,
                    NombreCompleto = a.Nombre + " " + a.ApellidoPaterno + " " + a.ApellidoMaterno,
                    a.Email,
                    a.Telefono,
                    a.SemestreActual,
                    a.PromedioGeneral,
                    a.FechaIngreso,
                    a.Estatus,
                    Carrera = new
                    {
                        a.Carrera.IdCarrera,
                        a.Carrera.NombreCarrera,
                        a.Carrera.ClaveCarrera
                    },
                    Tutor = a.Tutor != null ? new
                    {
                        a.Tutor.IdTutor,
                        NombreTutor = a.Tutor.Nombre + " " + a.Tutor.ApellidoPaterno,
                        a.Tutor.Email,
                        a.Tutor.Telefono
                    } : null
                })
                .ToListAsync();

            return Ok(alumnos);
        }

        // GET: api/Alumnos/5
        [HttpGet("{id}")]
        public async Task<ActionResult<object>> GetAlumno(int id)
        {
            var alumno = await _context.Alumnos
                .Include(a => a.Carrera)
                .Include(a => a.Tutor)
                .Where(a => a.IdAlumno == id)
                .Select(a => new
                {
                    a.IdAlumno,
                    a.Matricula,
                    a.Nombre,
                    a.ApellidoPaterno,
                    a.ApellidoMaterno,
                    a.FechaNacimiento,
                    a.Email,
                    a.Telefono,
                    a.Direccion,
                    a.SemestreActual,
                    a.PromedioGeneral,
                    a.FechaIngreso,
                    a.Estatus,
                    Carrera = new
                    {
                        a.Carrera.IdCarrera,
                        a.Carrera.NombreCarrera,
                        a.Carrera.ClaveCarrera
                    },
                    Tutor = a.Tutor != null ? new
                    {
                        a.Tutor.IdTutor,
                        a.Tutor.Nombre,
                        a.Tutor.ApellidoPaterno,
                        a.Tutor.Email,
                        a.Tutor.Telefono
                    } : null
                })
                .FirstOrDefaultAsync();

            if (alumno == null)
            {
                return NotFound(new { message = "Alumno no encontrado" });
            }

            return Ok(alumno);
        }

        // GET: api/Alumnos/matricula/A20240001
        [HttpGet("matricula/{matricula}")]
        public async Task<ActionResult<object>> GetAlumnoPorMatricula(string matricula)
        {
            var alumno = await _context.Alumnos
                .Include(a => a.Carrera)
                .Include(a => a.Tutor)
                .Where(a => a.Matricula == matricula)
                .Select(a => new
                {
                    a.IdAlumno,
                    a.Matricula,
                    a.Nombre,
                    a.ApellidoPaterno,
                    a.ApellidoMaterno,
                    a.Email,
                    a.SemestreActual,
                    a.PromedioGeneral,
                    a.Estatus,
                    Carrera = a.Carrera.NombreCarrera
                })
                .FirstOrDefaultAsync();

            if (alumno == null)
            {
                return NotFound(new { message = "Alumno no encontrado" });
            }

            return Ok(alumno);
        }

        // GET: api/Alumnos/5/historial
        [HttpGet("{id}/historial")]
        public async Task<ActionResult<object>> GetHistorialAlumno(int id)
        {
            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno == null)
            {
                return NotFound(new { message = "Alumno no encontrado" });
            }

            var historial = await _context.HistorialAcademico
                .Include(h => h.Materia)
                .Include(h => h.PeriodoEscolar)
                .Where(h => h.IdAlumno == id)
                .Select(h => new
                {
                    h.IdHistorial,
                    Materia = new
                    {
                        h.Materia.ClaveMateria,
                        h.Materia.NombreMateria,
                        h.Materia.Creditos
                    },
                    Periodo = h.PeriodoEscolar.NombrePeriodo,
                    h.Calificacion,
                    h.Estado,
                    h.Oportunidad
                })
                .OrderByDescending(h => h.Periodo)
                .ToListAsync();

            return Ok(new
            {
                Alumno = alumno.Nombre + " " + alumno.ApellidoPaterno,
                Matricula = alumno.Matricula,
                PromedioGeneral = alumno.PromedioGeneral,
                Historial = historial
            });
        }

        // POST: api/Alumnos
        [HttpPost]
        public async Task<ActionResult<Alumno>> PostAlumno(Alumno alumno)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                // Validar que la carrera existe
                if (!await _context.Carreras.AnyAsync(c => c.IdCarrera == alumno.IdCarrera))
                {
                    return BadRequest(new { message = "La carrera especificada no existe" });
                }

                // Validar matrícula única (case-insensitive)
                if (!string.IsNullOrWhiteSpace(alumno.Matricula) &&
                    await _context.Alumnos.AnyAsync(a => a.Matricula.ToLower() == alumno.Matricula.ToLower()))
                {
                    return BadRequest(new { message = "La matrícula ya existe" });
                }

                // Validar email único (case-insensitive)
                if (!string.IsNullOrWhiteSpace(alumno.Email) &&
                    await _context.Alumnos.AnyAsync(a => a.Email.ToLower() == alumno.Email.ToLower()))
                {
                    return BadRequest(new { message = "El email ya está registrado" });
                }

                // Validar fecha de nacimiento no futura
                if (alumno.FechaNacimiento > DateTime.UtcNow)
                {
                    return BadRequest(new { message = "La fecha de nacimiento no puede ser futura" });
                }

                alumno.Estatus = string.IsNullOrWhiteSpace(alumno.Estatus) ? "ACTIVO" : alumno.Estatus;
                alumno.PromedioGeneral = 0;

                // Asegurar fecha de ingreso si no fue proporcionada
                if (alumno.FechaIngreso == default)
                {
                    alumno.FechaIngreso = DateTime.UtcNow;
                }

                _context.Alumnos.Add(alumno);
                await _context.SaveChangesAsync();

                return CreatedAtAction(nameof(GetAlumno), new { id = alumno.IdAlumno }, alumno);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error al crear el alumno", error = ex.Message });
            }
        }

        
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAlumno(int id, Alumno alumno)
        {
            if (id != alumno.IdAlumno)
            {
                return BadRequest(new { message = "El ID no coincide" });
            }

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _context.Alumnos.FindAsync(id);
            if (existing == null)
                return NotFound(new { message = "Alumno no encontrado" });

            
            if (!string.Equals(existing.Matricula, alumno.Matricula, StringComparison.OrdinalIgnoreCase) &&
                !string.IsNullOrWhiteSpace(alumno.Matricula) &&
                await _context.Alumnos.AnyAsync(a => a.Matricula.ToLower() == alumno.Matricula.ToLower() && a.IdAlumno != id))
            {
                return BadRequest(new { message = "La matrícula ya existe" });
            }

            // Validar email único (si cambió) - case-insensitive
            if (!string.IsNullOrWhiteSpace(alumno.Email) &&
                !string.Equals(existing.Email, alumno.Email, StringComparison.OrdinalIgnoreCase) &&
                await _context.Alumnos.AnyAsync(a => a.Email.ToLower() == alumno.Email.ToLower() && a.IdAlumno != id))
            {
                return BadRequest(new { message = "El email ya está registrado" });
            }

            // Validar fecha de nacimiento no futura
            if (alumno.FechaNacimiento > DateTime.UtcNow)
            {
                return BadRequest(new { message = "La fecha de nacimiento no puede ser futura" });
            }

            // Mapear campos permitidos (evitar sobreescribir campos sensibles automáticamente)
            existing.Matricula = alumno.Matricula;
            existing.Nombre = alumno.Nombre;
            existing.ApellidoPaterno = alumno.ApellidoPaterno;
            existing.ApellidoMaterno = alumno.ApellidoMaterno;
            existing.FechaNacimiento = alumno.FechaNacimiento;
            existing.Email = alumno.Email;
            existing.Telefono = alumno.Telefono;
            existing.Direccion = alumno.Direccion;
            existing.IdCarrera = alumno.IdCarrera;
            existing.SemestreActual = alumno.SemestreActual;
            existing.PromedioGeneral = alumno.PromedioGeneral;
            existing.IdTutor = alumno.IdTutor;
            existing.Estatus = string.IsNullOrWhiteSpace(alumno.Estatus) ? existing.Estatus : alumno.Estatus;

            try
            {
                await _context.SaveChangesAsync();
                return Ok(new { message = "Alumno actualizado exitosamente" });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Alumnos.Any(e => e.IdAlumno == id))
                {
                    return NotFound(new { message = "Alumno no encontrado" });
                }
                throw;
            }
        }

        // DELETE: api/Alumnos/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlumno(int id)
        {
            var alumno = await _context.Alumnos.FindAsync(id);
            if (alumno == null)
            {
                return NotFound(new { message = "Alumno no encontrado" });
            }

            alumno.Estatus = "BAJA_DEFINITIVA";
            await _context.SaveChangesAsync();

            return Ok(new { message = "Alumno dado de baja exitosamente" });
        }
    }
}