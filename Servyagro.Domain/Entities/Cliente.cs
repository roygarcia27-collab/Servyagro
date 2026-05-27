using System;
using System.Collections.Generic;
using System.Text;

using System.ComponentModel.DataAnnotations;

namespace Servyagro.Domain.Entities
{
    public class Cliente
    {
        [Key]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "Los nombres son obligatorios")]
        [MaxLength(100)]
        public string Nombres { get; set; } = string.Empty;

        [Required(ErrorMessage = "Los apellidos son obligatorios")]
        [MaxLength(100)]
        public string Apellidos { get; set; } = string.Empty;

        [Required(ErrorMessage = "El documento es obligatorio")]
        [MaxLength(20)]
        public string Documento { get; set; } = string.Empty;

        [MaxLength(20)]
        public string? Telefono { get; set; }

        [MaxLength(200)]
        public string? Direccion { get; set; }

        public bool Estado { get; set; } = true;
    }
}