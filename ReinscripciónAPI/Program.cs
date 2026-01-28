using Microsoft.EntityFrameworkCore;
using ProyectoReinscripcionAPI.Data;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// CORS (allow local UI to call API)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

// Configuración de la base de datos
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});

var app = builder.Build();

// Ensure database is created at startup (useful for development)
try
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var logger = scope.ServiceProvider.GetService<ILogger<Program>>();
    if (db.Database.EnsureCreated())
    {
        logger?.LogInformation("Database created or ensured at startup.");
    }
    else
    {
        logger?.LogInformation("Database already exists.");
    }

    // Seed sample data if there are no carreras
    try
    {
        if (!db.Carreras.Any())
        {
            logger?.LogInformation("Seeding database with sample data...");

            var c1 = new ProyectoReinscripcionAPI.Models.Carrera { ClaveCarrera = "INF", NombreCarrera = "Ingeniería en Sistemas", DuracionSemestres = 10, Modalidad = "Semestral", Departamento = "Sistemas", Activa = true };
            var c2 = new ProyectoReinscripcionAPI.Models.Carrera { ClaveCarrera = "ADM", NombreCarrera = "Administración", DuracionSemestres = 8, Modalidad = "Semestral", Departamento = "Administración", Activa = true };
            db.Carreras.AddRange(c1, c2);
            db.SaveChanges();

            var p1 = new ProyectoReinscripcionAPI.Models.Profesor { Nombre = "Luis", ApellidoPaterno = "Gomez", ApellidoMaterno = "Lopez", NumeroEmpleado = "EMP001", Email = "lgomez@example.com", Telefono = "5551112222", Especialidad = "Bases de Datos", Estatus = "ACTIVO" };
            db.Profesores.Add(p1);
            db.SaveChanges();

            var a1 = new ProyectoReinscripcionAPI.Models.Alumno {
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
            db.Alumnos.Add(a1);
            db.SaveChanges();

            var g1 = new ProyectoReinscripcionAPI.Models.Grupo { ClaveGrupo = "G1", IdMateria = 1, IdPeriodo = 1, IdProfesor = p1.IdProfesor, Horario = "Lun 8-10", Aula = "A1", CupoMaximo = 30, CupoDisponible = 29, Modalidad = "Presencial" };
            db.Grupos.Add(g1);
            db.SaveChanges();

            logger?.LogInformation("Sample data seeded.");
        }
        else
        {
            logger?.LogInformation("Database already has data, skipping seeding.");
        }
    }
    catch (Exception ex)
    {
        var logger2 = scope.ServiceProvider.GetService<ILogger<Program>>();
        logger2?.LogError(ex, "Error while seeding database");
    }
}
catch (Exception ex)
{
    // If ensure created fails, write to console. Application will still attempt to start so you can see error details.
    Console.WriteLine("Error ensuring database exists: " + ex.Message);
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors();

// Serve a simple static UI from wwwroot
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthorization();
app.MapControllers();

app.Run();