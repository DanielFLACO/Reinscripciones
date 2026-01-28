using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("GRUPO")]
    public class Grupo
    {
        [Key]
        [Column("id_grupo")]
        public int IdGrupo { get; set; }

        [Required]
        [StringLength(30)]
        [Column("clave_grupo")]
        public string ClaveGrupo { get; set; } = string.Empty;

        [Required]
        [Column("id_materia")]
        public int IdMateria { get; set; }

        [Required]
        [Column("id_periodo")]
        public int IdPeriodo { get; set; }

        [Required]
        [Column("id_profesor")]
        public int IdProfesor { get; set; }

        [Required]
        [StringLength(200)]
        [Column("horario")]
        public string Horario { get; set; } = string.Empty;

        [StringLength(50)]
        [Column("aula")]
        public string? Aula { get; set; }

        [Required]
        [Column("cupo_maximo")]
        public int CupoMaximo { get; set; }

        [Required]
        [Column("cupo_disponible")]
        public int CupoDisponible { get; set; }

        [Required]
        [StringLength(50)]
        [Column("modalidad")]
        public string Modalidad { get; set; } = string.Empty;

        // Navegación
        [ForeignKey("IdMateria")]
        public virtual Materia? Materia { get; set; }

        [ForeignKey("IdPeriodo")]
        public virtual PeriodoEscolar? PeriodoEscolar { get; set; }

        [ForeignKey("IdProfesor")]
        public virtual Profesor? Profesor { get; set; }
    }
}