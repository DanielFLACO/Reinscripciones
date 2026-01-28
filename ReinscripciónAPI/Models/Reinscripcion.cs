using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("REINSCRIPCION")]
    public class Reinscripcion
    {
        [Key]
        [Column("id_reinscripcion")]
        public int IdReinscripcion { get; set; }

        [Required]
        [Column("id_alumno")]
        public int IdAlumno { get; set; }

        [Required]
        [Column("id_periodo")]
        public int IdPeriodo { get; set; }

        [Required]
        [Column("fecha_solicitud")]
        public DateTime FechaSolicitud { get; set; }

        [Column("fecha_aprobacion")]
        public DateTime? FechaAprobacion { get; set; }

        [Required]
        [Column("id_estado")]
        public int IdEstado { get; set; }

        [Column("monto_total")]
        public double MontoTotal { get; set; }

        [StringLength(500)]
        [Column("observaciones")]
        public string? Observaciones { get; set; }

        // Navegación
        [ForeignKey("IdAlumno")]
        public virtual Alumno? Alumno { get; set; }

        [ForeignKey("IdPeriodo")]
        public virtual PeriodoEscolar? PeriodoEscolar { get; set; }

        [ForeignKey("IdEstado")]
        public virtual EstadoReinscripcion? EstadoReinscripcion { get; set; }
    }
}