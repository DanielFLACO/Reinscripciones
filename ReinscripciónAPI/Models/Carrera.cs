using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("CARRERA")]
    public class Carrera
    {
        [Key]
        [Column("id_carrera")]
        public int IdCarrera { get; set; }

        [Required]
        [StringLength(20)]
        [Column("clave_carrera")]
        public string ClaveCarrera { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        [Column("nombre_carrera")]
        public string NombreCarrera { get; set; } = string.Empty;

        [Required]
        [Column("duracion_semestres")]
        public int DuracionSemestres { get; set; }

        [Required]
        [StringLength(50)]
        [Column("modalidad")]
        public string Modalidad { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("departamento")]
        public string Departamento { get; set; } = string.Empty;

        [Required]
        [Column("activa")]
        public bool Activa { get; set; } = true;

        // Navegación
        public virtual ICollection<Alumno> Alumnos { get; set; } = new List<Alumno>();
    }
}