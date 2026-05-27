using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Servyagro.Domain.Entities
{
    public class Venta
    {
        [Key]
        public int VentaId { get; set; }

        [Required]
        public DateTime FechaVenta { get; set; } = DateTime.Now;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Total { get; set; }

        [Required]
        [MaxLength(30)]
        public string Estado { get; set; } = "Registrada";

        // Relación con Cliente
        [ForeignKey(nameof(Cliente))]
        public int ClienteId { get; set; }

        public Cliente? Cliente { get; set; }

        // Relación con DetalleVenta
        public ICollection<DetalleVenta> Detalles { get; set; } = new List<DetalleVenta>();
    }
}
