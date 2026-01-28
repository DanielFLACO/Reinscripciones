using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("MATERIA")]
    public class Materia
    {
        [Key]
        [Column("id_materia")]
        public int IdMateria { get; set; }

        [Required]
        [StringLength(20)]
        [Column("clave_materia")]
        public string ClaveMateria { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("nombre_materia")]
        public string NombreMateria { get; set; } = string.Empty;

        [Required]
        [Column("creditos")]
        public int Creditos { get; set; }

        [Required]
        [Column("horas_teoria")]
        public int HorasTeoria { get; set; }

        [Required]
        [Column("horas_practica")]
        public int HorasPractica { get; set; }

        [Required]
        [Column("semestre_sugerido")]
        public int SemestreSugerido { get; set; }

        [Required]
        [Column("id_carrera")]
        public int IdCarrera { get; set; }

        [Required]
        [StringLength(50)]
        [Column("tipo")]
        public string Tipo { get; set; } = string.Empty;

        // Navegación
        [ForeignKey("IdCarrera")]
        public virtual Carrera? Carrera { get; set; }
    }
}