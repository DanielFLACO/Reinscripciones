using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("ALUMNO")]
    public class Alumno
    {
        [Key]
        [Column("id_alumno")]
        public int IdAlumno { get; set; }

        [Required]
        [StringLength(20)]
        [Column("matricula")]
        public string Matricula { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("nombre")]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("apellido_paterno")]
        public string ApellidoPaterno { get; set; } = string.Empty;

        [StringLength(100)]
        [Column("apellido_materno")]
        public string? ApellidoMaterno { get; set; }

        [Required]
        [Column("fecha_nacimiento")]
        public DateTime FechaNacimiento { get; set; }

        [Required]
        [StringLength(150)]
        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        [Column("telefono")]
        public string? Telefono { get; set; }

        [StringLength(300)]
        [Column("direccion")]
        public string? Direccion { get; set; }

        [Required]
        [Column("id_carrera")]
        public int IdCarrera { get; set; }

        [Required]
        [Column("semestre_actual")]
        public int SemestreActual { get; set; }

        [Column("promedio_general")]
        public double PromedioGeneral { get; set; }

        [Required]
        [Column("fecha_ingreso")]
        public DateTime FechaIngreso { get; set; }

        [Required]
        [StringLength(20)]
        [Column("estatus")]
        public string Estatus { get; set; } = "ACTIVO";

        [Column("id_tutor")]
        public int? IdTutor { get; set; }

        // Navegación
        [ForeignKey("IdCarrera")]
        public virtual Carrera? Carrera { get; set; }

        [ForeignKey("IdTutor")]
        public virtual Tutor? Tutor { get; set; }
    }
}