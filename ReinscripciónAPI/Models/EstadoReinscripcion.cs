using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("ESTADO_REINSCRIPCION")]
    public class EstadoReinscripcion
    {
        [Key]
        [Column("id_estado")]
        public int IdEstado { get; set; }

        [Required]
        [StringLength(50)]
        [Column("nombre_estado")]
        public string NombreEstado { get; set; } = string.Empty;

        [StringLength(300)]
        [Column("descripcion")]
        public string? Descripcion { get; set; }
    }
}