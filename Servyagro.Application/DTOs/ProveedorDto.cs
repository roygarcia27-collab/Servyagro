using System.ComponentModel.DataAnnotations;

namespace Servyagro.Application.DTOs
{
    public class ProveedorDto
    {
        public int ProveedorId { get; set; }

        [Required(ErrorMessage = "La razón social es obligatoria")]
        [MaxLength(150)]
        public string RazonSocial { get; set; } = string.Empty;

        [Required(ErrorMessage = "El RUC es obligatorio")]
        [MaxLength(11)]
        public string Ruc { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefono { get; set; }

        [MaxLength(200)]
        public string? Direccion { get; set; }

        public bool Estado { get; set; } = true;
    }
}
