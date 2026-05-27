using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Servyagro.Domain.Entities
{
    public class Producto
    {
        [Key]
        public int ProductoId { get; set; }

        [Required(ErrorMessage = "El nombre del producto es obligatorio")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        [Required(ErrorMessage = "El precio de compra es obligatorio")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioCompra { get; set; }

        [Required(ErrorMessage = "El precio de venta es obligatorio")]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioVenta { get; set; }

        [Required(ErrorMessage = "El stock es obligatorio")]
        public int Stock { get; set; }

        public int StockMinimo { get; set; }

        [MaxLength(30)]
        public string? UnidadMedida { get; set; }

        public bool Estado { get; set; } = true;

        // Relaciones

        [ForeignKey(nameof(Categoria))]
        public int CategoriaId { get; set; }

        public Categoria? Categoria { get; set; }

        [ForeignKey(nameof(Proveedor))]
        public int ProveedorId { get; set; }

        public Proveedor? Proveedor { get; set; }
    }
}