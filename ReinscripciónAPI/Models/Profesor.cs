using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("PROFESOR")]
    public class Profesor
    {
        [Key]
        [Column("id_profesor")]
        public int IdProfesor { get; set; }

        [Required]
        [StringLength(20)]
        [Column("numero_empleado")]
        public string NumeroEmpleado { get; set; } = string.Empty;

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
        [StringLength(150)]
        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [StringLength(20)]
        [Column("telefono")]
        public string? Telefono { get; set; }

        [StringLength(200)]
        [Column("especialidad")]
        public string? Especialidad { get; set; }

        [Required]
        [StringLength(20)]
        [Column("estatus")]
        public string Estatus { get; set; } = "ACTIVO";
    }
}