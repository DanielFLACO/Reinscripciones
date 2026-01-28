using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoReinscripcionAPI.Data;
using System.Data.Common;

namespace ProyectoReinscripcionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DiagnosticoController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public DiagnosticoController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        [HttpGet("conexion")]
        public async Task<IActionResult> ProbarConexion()
        {
            try
            {
                // Mostrar la cadena de conexión (sin datos sensibles)
                var connectionString = _configuration.GetConnectionString("DefaultConnection");
                var serverPart = connectionString?.Split(';').FirstOrDefault(s => s.StartsWith("Server=", StringComparison.OrdinalIgnoreCase) || s.StartsWith("Data Source=", StringComparison.OrdinalIgnoreCase));

                // Intentar conectar
                var canConnect = await _context.Database.CanConnectAsync();

                if (!canConnect)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No se pudo conectar a la base de datos",
                        servidor = serverPart,
                        detalles = "La conexión fue rechazada"
                    });
                }

                // Intentar contar carreras
                int totalCarreras = 0;
                string errorCarreras = string.Empty;

                try
                {
                    totalCarreras = await _context.Carreras.CountAsync();
                }
                catch (Exception ex)
                {
                    errorCarreras = ex.Message;
                }

                return Ok(new
                {
                    success = true,
                    message = "Conexión exitosa",
                    servidor = serverPart,
                    totalCarreras = totalCarreras,
                    errorCarreras = errorCarreras,
                    dbContextType = _context.GetType().Name
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al conectar",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message,
                    stackTrace = ex.StackTrace
                });
            }
        }

        [HttpGet("tablas")]
        public async Task<IActionResult> VerificarTablas()
        {
            try
            {
                var resultados = new
                {
                    carreras = await VerificarTabla("CARRERA"),
                    alumnos = await VerificarTabla("ALUMNO"),
                    profesores = await VerificarTabla("PROFESOR"),
                    materias = await VerificarTabla("MATERIA")
                };

                return Ok(resultados);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }

        private async Task<object> VerificarTabla(string nombreTabla)
        {
            try
            {
                // Use ADO.NET to run a scalar COUNT(*) against the provided table name.
                // Table name is enclosed in brackets to avoid SQL keywords, but this assumes trusted table names.
                await using DbConnection conn = _context.Database.GetDbConnection();
                await conn.OpenAsync();

                await using var cmd = conn.CreateCommand();
                cmd.CommandText = $"SELECT COUNT(*) FROM [{nombreTabla}]";
                var result = await cmd.ExecuteScalarAsync();

                long count = 0;
                if (result != null && long.TryParse(result.ToString(), out var parsed))
                {
                    count = parsed;
                }

                return new
                {
                    tabla = nombreTabla,
                    existe = true,
                    mensaje = "Tabla accesible",
                    registros = count
                };
            }
            catch (Exception ex)
            {
                return new
                {
                    tabla = nombreTabla,
                    existe = false,
                    error = ex.Message
                };
            }
        }
    }
}