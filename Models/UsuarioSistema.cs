using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models
{
    public class UsuarioSistema
    {
        public int Id { get; set; }

        public int? UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        [Required]
        [StringLength(80)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Correo { get; set; } = string.Empty;

        [Required]
        public string ClaveHash { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string Rol { get; set; } = "CONSULTA";

        public bool Activo { get; set; } = true;

        public bool DebeCambiarClave { get; set; } = true;

        public string? ClaveTemporalHash { get; set; }

        public DateTime? FechaExpiracionClaveTemporal { get; set; }

        public DateTime? FechaUltimoAcceso { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? FechaActualizacion { get; set; }
    }
}