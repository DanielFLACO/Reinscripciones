using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProyectoReinscripcionAPI.Models
{
    [Table("PAGO")]
    public class Pago
    {
        [Key]
        [Column("id_pago")]
        public int IdPago { get; set; }

        [Required]
        [Column("id_reinscripcion")]
        public int IdReinscripcion { get; set; }

        [Required]
        [Column("monto")]
        public double Monto { get; set; }

        [Required]
        [Column("fecha_pago")]
        public DateTime FechaPago { get; set; }

        [StringLength(100)]
        [Column("referencia")]
        public string? Referencia { get; set; }

        [Required]
        [Column("id_metodo_pago")]
        public int IdMetodoPago { get; set; }

        [Required]
        [StringLength(20)]
        [Column("estatus_pago")]
        public string EstatusPago { get; set; } = "PENDIENTE";

        [StringLength(500)]
        [Column("comprobante_url")]
        public string? ComprobanteUrl { get; set; }

        // Navegación
        [ForeignKey("IdReinscripcion")]
        public virtual Reinscripcion? Reinscripcion { get; set; }

        [ForeignKey("IdMetodoPago")]
        public virtual MetodoPago? MetodoPago { get; set; }
    }
}