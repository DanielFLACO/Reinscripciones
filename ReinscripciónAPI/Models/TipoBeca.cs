using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("TIPO_BECA")]
    public class TipoBeca
    {
        [Key]
        [Column("id_tipo_beca")]
        public int IdTipoBeca { get; set; }

        [Required]
        [StringLength(20)]
        [Column("clave_beca")]
        public string ClaveBeca { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        [Column("nombre_beca")]
        public string NombreBeca { get; set; } = string.Empty;

        [StringLength(500)]
        [Column("descripcion")]
        public string? Descripcion { get; set; }

        [Column("porcentaje_descuento")]
        public double? PorcentajeDescuento { get; set; }

        [Column("monto_fijo")]
        public double? MontoFijo { get; set; }

        [Required]
        [StringLength(50)]
        [Column("tipo_beneficio")]
        public string TipoBeneficio { get; set; } = string.Empty;

        [StringLength(1000)]
        [Column("requisitos")]
        public string? Requisitos { get; set; }

        [Required]
        [Column("activa")]
        public bool Activa { get; set; }
    }
}