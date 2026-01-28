using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoReinscripcionAPI.Data;
using ProyectoReinscripcionAPI.Models;

namespace ProyectoReinscripcionAPI.Controllers
{
    [Route("api/diagnostico")]
    [ApiController]
    public class DiagnosticAdminController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DiagnosticAdminController(ApplicationDbContext context)
        {
            _context = context;
        }

        // Reset tables and seed example data (CAREFUL: this deletes data)
        [HttpPost("reset")]
        public async Task<IActionResult> ResetAndSeed()
        {
            // Ensure database and schema exist before attempting to delete/seed data
            try
            {
                await _context.Database.EnsureCreatedAsync();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { success = false, message = "No se pudo asegurar la creación de la base de datos", error = ex.Message });
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Remove dependent data in a safe order
                _context.InscripcionesMaterias.RemoveRange(_context.InscripcionesMaterias);
                _context.HistorialAcademico.RemoveRange(_context.HistorialAcademico);
                _context.BecasAlumnos.RemoveRange(_context.BecasAlumnos);
                _context.Pagos.RemoveRange(_context.Pagos);
                _context.Reinscripciones.RemoveRange(_context.Reinscripciones);
                _context.Grupos.RemoveRange(_context.Grupos);
                _context.Profesores.RemoveRange(_context.Profesores);
                _context.Alumnos.RemoveRange(_context.Alumnos);
                _context.Carreras.RemoveRange(_context.Carreras);

                await _context.SaveChangesAsync();

                // Seed Carreras
                var c1 = new Carrera { ClaveCarrera = "INF", NombreCarrera = "Ingeniería en Sistemas", DuracionSemestres = 10, Modalidad = "Semestral", Departamento = "Sistemas", Activa = true };
                var c2 = new Carrera { ClaveCarrera = "ADM", NombreCarrera = "Administración", DuracionSemestres = 8, Modalidad = "Semestral", Departamento = "Administración", Activa = true };
                _context.Carreras.AddRange(c1, c2);
                await _context.SaveChangesAsync();

                // Seed Profesores
                var p1 = new Profesor { Nombre = "Luis", ApellidoPaterno = "Gomez", ApellidoMaterno = "Lopez", NumeroEmpleado = "EMP001", Email = "lgomez@example.com", Telefono = "5551112222", Especialidad = "Bases de Datos", Estatus = "ACTIVO" };
                _context.Profesores.Add(p1);
                await _context.SaveChangesAsync();

                // Seed Alumnos
                var a1 = new Alumno {
                    Matricula = "A20250001",
                    Nombre = "Juan",
                    ApellidoPaterno = "Perez",
                    ApellidoMaterno = "Gomez",
                    FechaNacimiento = new DateTime(2002,5,10),
                    Email = "juan.perez@example.com",
                    Telefono = "5551234567",
                    Direccion = "Calle Falsa 123",
                    IdCarrera = c1.IdCarrera,
                    SemestreActual = 1,
                    PromedioGeneral = 0,
                    FechaIngreso = DateTime.UtcNow,
                    Estatus = "ACTIVO"
                };
                _context.Alumnos.Add(a1);
                await _context.SaveChangesAsync();

                // Seed Grupo
                var g1 = new Grupo { ClaveGrupo = "G1", IdMateria = 1, IdPeriodo = 1, IdProfesor = p1.IdProfesor, Horario = "Lun 8-10", Aula = "A1", CupoMaximo = 30, CupoDisponible = 29, Modalidad = "Presencial" };
                _context.Grupos.Add(g1);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new { success = true, message = "Tablas reiniciadas y datos de ejemplo creados" });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new { success = false, error = ex.Message, inner = ex.InnerException?.Message });
            }
        }
    }
}
