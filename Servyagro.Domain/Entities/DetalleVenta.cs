using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Servyagro.Domain.Entities
{
    public class DetalleVenta
    {
        [Key]
        public int DetalleVentaId { get; set; }

        [Required]
        public int Cantidad { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioUnitario { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Subtotal { get; set; }

        // Relación con Venta

        [ForeignKey(nameof(Venta))]
        public int VentaId { get; set; }

        public Venta? Venta { get; set; }

        // Relación con Producto

        [ForeignKey(nameof(Producto))]
        public int ProductoId { get; set; }

        public Producto? Producto { get; set; }
    }
}
