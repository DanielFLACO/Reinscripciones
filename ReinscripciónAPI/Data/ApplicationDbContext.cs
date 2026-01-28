using Microsoft.EntityFrameworkCore;
using ProyectoReinscripcionAPI.Models;

namespace ProyectoReinscripcionAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSets para las tablas del sistema
        public DbSet<Alumno> Alumnos { get; set; } = null!;
        public DbSet<Carrera> Carreras { get; set; } = null!;
        public DbSet<PeriodoEscolar> PeriodosEscolares { get; set; } = null!;
        public DbSet<Materia> Materias { get; set; } = null!;
        public DbSet<Profesor> Profesores { get; set; } = null!;
        public DbSet<Grupo> Grupos { get; set; } = null!;
        public DbSet<Reinscripcion> Reinscripciones { get; set; } = null!;
        public DbSet<EstadoReinscripcion> EstadosReinscripcion { get; set; } = null!;
        public DbSet<InscripcionMateria> InscripcionesMaterias { get; set; } = null!;
        public DbSet<HistorialAcademico> HistorialAcademico { get; set; } = null!;
        public DbSet<Pago> Pagos { get; set; } = null!;
        public DbSet<MetodoPago> MetodosPago { get; set; } = null!;
        public DbSet<Tutor> Tutores { get; set; } = null!;
        public DbSet<TipoBeca> TiposBeca { get; set; } = null!;
        public DbSet<BecaAlumno> BecasAlumnos { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relaciones básicas
            modelBuilder.Entity<Alumno>()
                .HasOne(a => a.Carrera)
                .WithMany(c => c.Alumnos)
                .HasForeignKey(a => a.IdCarrera);

            modelBuilder.Entity<Alumno>()
                .HasOne(a => a.Tutor)
                .WithMany()
                .HasForeignKey(a => a.IdTutor)
                .IsRequired(false);

            modelBuilder.Entity<Grupo>()
                .HasOne(g => g.Materia)
                .WithMany()
                .HasForeignKey(g => g.IdMateria)
                .IsRequired();

            modelBuilder.Entity<Grupo>()
                .HasOne(g => g.PeriodoEscolar)
                .WithMany()
                .HasForeignKey(g => g.IdPeriodo)
                .IsRequired();

            modelBuilder.Entity<Grupo>()
                .HasOne(g => g.Profesor)
                .WithMany()
                .HasForeignKey(g => g.IdProfesor)
                .IsRequired();

            modelBuilder.Entity<HistorialAcademico>()
                .HasOne(h => h.Materia)
                .WithMany()
                .HasForeignKey(h => h.IdMateria);

            modelBuilder.Entity<HistorialAcademico>()
                .HasOne(h => h.PeriodoEscolar)
                .WithMany()
                .HasForeignKey(h => h.IdPeriodo);

            // Más configuraciones pueden añadirse según sea necesario
        }
    }
}