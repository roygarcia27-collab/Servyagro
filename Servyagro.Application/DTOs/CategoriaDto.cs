using System.ComponentModel.DataAnnotations;

namespace Servyagro.Application.DTOs
{
    public class CategoriaDto
    {
        public int CategoriaId { get; set; }

        [Required(ErrorMessage = "El nombre de la categoría es obligatorio")]
        [MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        public bool Estado { get; set; } = true;
    }
}