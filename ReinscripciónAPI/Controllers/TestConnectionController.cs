using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoReinscripcionAPI.Data;

namespace ProyectoReinscripcionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestConnectionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public TestConnectionController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet("test")]
        public async Task<IActionResult> TestConnection()
        {
            try
            {
                // Intenta conectarse y obtener las carreras
                var canConnect = await _context.Database.CanConnectAsync();

                if (canConnect)
                {
                    var carrerasCount = await _context.Carreras.CountAsync();
                    return Ok(new
                    {
                        success = true,
                        message = "Conexión exitosa a la base de datos",
                        totalCarreras = carrerasCount
                    });
                }
                else
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "No se pudo conectar a la base de datos"
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    success = false,
                    message = "Error al conectar",
                    error = ex.Message,
                    innerError = ex.InnerException?.Message
                });
            }
        }
    }
}