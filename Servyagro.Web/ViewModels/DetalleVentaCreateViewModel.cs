using System.ComponentModel.DataAnnotations;

namespace Servyagro.Web.ViewModels
{
    public class DetalleVentaCreateViewModel
    {
        public int ProductoId { get; set; }

        public string? NombreProducto { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria")]
        [Range(1, int.MaxValue, ErrorMessage = "La cantidad debe ser mayor a 0")]
        public int Cantidad { get; set; }

        [Required(ErrorMessage = "El precio unitario es obligatorio")]
        [Range(typeof(decimal), "0.01", "999999.99", ErrorMessage = "El precio unitario debe ser mayor a 0")]
        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal { get; set; }
    }
}
