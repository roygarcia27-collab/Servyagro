using System.ComponentModel.DataAnnotations;

namespace Servyagro.Web.ViewModels
{
    public class VentaCreateViewModel
    {
        [Required(ErrorMessage = "El cliente es obligatorio")]
        public int ClienteId { get; set; }

        public DateTime FechaVenta { get; set; } = DateTime.Now;

        public List<DetalleVentaCreateViewModel> Detalles { get; set; } = new List<DetalleVentaCreateViewModel>();

        public decimal Total { get; set; }

        public string Estado { get; set; } = "Registrada";
    }
}
