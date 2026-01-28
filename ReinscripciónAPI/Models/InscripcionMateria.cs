using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("INSCRIPCION_MATERIA")]
    public class InscripcionMateria
    {
        [Key]
        [Column("id_inscripcion_materia")]
        public int IdInscripcionMateria { get; set; }

        [Required]
        [Column("id_reinscripcion")]
        public int IdReinscripcion { get; set; }

        [Required]
        [Column("id_grupo")]
        public int IdGrupo { get; set; }

        [Required]
        [Column("fecha_inscripcion")]
        public DateTime FechaInscripcion { get; set; }

        [Required]
        [StringLength(50)]
        [Column("tipo_inscripcion")]
        public string TipoInscripcion { get; set; } = string.Empty;

        // Navegación
        [ForeignKey("IdReinscripcion")]
        public virtual Reinscripcion? Reinscripcion { get; set; }

        [ForeignKey("IdGrupo")]
        public virtual Grupo? Grupo { get; set; }
    }
}