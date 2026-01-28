using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("BECA_ALUMNO")]
    public class BecaAlumno
    {
        [Key]
        [Column("id_beca_alumno")]
        public int IdBecaAlumno { get; set; }

        [Required]
        [Column("id_alumno")]
        public int IdAlumno { get; set; }

        [Required]
        [Column("id_tipo_beca")]
        public int IdTipoBeca { get; set; }

        [Required]
        [Column("id_periodo")]
        public int IdPeriodo { get; set; }

        [Required]
        [Column("fecha_asignacion")]
        public DateTime FechaAsignacion { get; set; }

        [Required]
        [Column("fecha_inicio_vigencia")]
        public DateTime FechaInicioVigencia { get; set; }

        [Required]
        [Column("fecha_fin_vigencia")]
        public DateTime FechaFinVigencia { get; set; }

        [Required]
        [StringLength(20)]
        [Column("estatus")]
        public string Estatus { get; set; } = "ACTIVA";

        [Column("promedio_requerido")]
        public double? PromedioRequerido { get; set; }

        [StringLength(500)]
        [Column("documentos_url")]
        public string? DocumentosUrl { get; set; }

        [StringLength(500)]
        [Column("observaciones")]
        public string? Observaciones { get; set; }

        // Navegación
        [ForeignKey("IdAlumno")]
        public virtual Alumno? Alumno { get; set; }

        [ForeignKey("IdTipoBeca")]
        public virtual TipoBeca? TipoBeca { get; set; }

        [ForeignKey("IdPeriodo")]
        public virtual PeriodoEscolar? PeriodoEscolar { get; set; }
    }
}