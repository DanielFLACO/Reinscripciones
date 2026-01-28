using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("PERIODO_ESCOLAR")]
    public class PeriodoEscolar
    {
        [Key]
        [Column("id_periodo")]
        public int IdPeriodo { get; set; }

        [Required]
        [StringLength(20)]
        [Column("clave_periodo")]
        public string ClavePeriodo { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("nombre_periodo")]
        public string NombrePeriodo { get; set; } = string.Empty;

        [Required]
        [Column("fecha_inicio")]
        public DateTime FechaInicio { get; set; }

        [Required]
        [Column("fecha_fin")]
        public DateTime FechaFin { get; set; }

        [Required]
        [Column("fecha_inicio_reinscripcion")]
        public DateTime FechaInicioReinscripcion { get; set; }

        [Required]
        [Column("fecha_fin_reinscripcion")]
        public DateTime FechaFinReinscripcion { get; set; }

        [Required]
        [Column("activo")]
        public bool Activo { get; set; }
    }
}