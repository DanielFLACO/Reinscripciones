using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("HISTORIAL_ACADEMICO")]
    public class HistorialAcademico
    {
        [Key]
        [Column("id_historial")]
        public int IdHistorial { get; set; }

        [Required]
        [Column("id_alumno")]
        public int IdAlumno { get; set; }

        [Required]
        [Column("id_materia")]
        public int IdMateria { get; set; }

        [Required]
        [Column("id_periodo")]
        public int IdPeriodo { get; set; }

        [Column("calificacion")]
        public double? Calificacion { get; set; }

        [Required]
        [StringLength(20)]
        [Column("estado")]
        public string Estado { get; set; } = string.Empty;

        [Required]
        [Column("oportunidad")]
        public int Oportunidad { get; set; }

        // Navegación
        [ForeignKey("IdAlumno")]
        public virtual Alumno? Alumno { get; set; }

        [ForeignKey("IdMateria")]
        public virtual Materia? Materia { get; set; }

        [ForeignKey("IdPeriodo")]
        public virtual PeriodoEscolar? PeriodoEscolar { get; set; }
    }
}