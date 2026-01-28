using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("TUTOR")]
    public class Tutor
    {
        [Key]
        [Column("id_tutor")]
        public int IdTutor { get; set; }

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

        [StringLength(150)]
        [Column("email")]
        public string? Email { get; set; }

        [StringLength(20)]
        [Column("telefono")]
        public string? Telefono { get; set; }
    }
}