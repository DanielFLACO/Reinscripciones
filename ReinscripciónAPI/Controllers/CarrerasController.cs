using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProyectoReinscripcionAPI.Data;
using ProyectoReinscripcionAPI.Models;

namespace ProyectoReinscripcionAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarrerasController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CarrerasController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Carrera>>> GetCarreras()
        {
            return await _context.Carreras.ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Carrera>> GetCarrera(int id)
        {
            var carrera = await _context.Carreras.FindAsync(id);
            if (carrera == null) return NotFound(new { message = "Carrera no encontrada" });
            return Ok(carrera);
        }

        [HttpPost]
        public async Task<ActionResult<Carrera>> PostCarrera(Carrera carrera)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            _context.Carreras.Add(carrera);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCarrera), new { id = carrera.IdCarrera }, carrera);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutCarrera(int id, Carrera carrera)
        {
            if (id != carrera.IdCarrera) return BadRequest(new { message = "ID no coincide" });
            var existing = await _context.Carreras.FindAsync(id);
            if (existing == null) return NotFound(new { message = "Carrera no encontrada" });
            existing.ClaveCarrera = carrera.ClaveCarrera;
            existing.NombreCarrera = carrera.NombreCarrera;
            existing.DuracionSemestres = carrera.DuracionSemestres;
            existing.Modalidad = carrera.Modalidad;
            existing.Departamento = carrera.Departamento;
            existing.Activa = carrera.Activa;
            await _context.SaveChangesAsync();
            return Ok(new { message = "Carrera actualizada" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCarrera(int id)
        {
            var carrera = await _context.Carreras.FindAsync(id);
            if (carrera == null) return NotFound(new { message = "Carrera no encontrada" });
            _context.Carreras.Remove(carrera);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Carrera eliminada" });
        }
    }
}
