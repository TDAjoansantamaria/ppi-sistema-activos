using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models
{
    public class ActaEntregaSoftware
    {
        public int Id { get; set; }

        [Required]
        public int ActaEntregaId { get; set; }

        public ActaEntrega? ActaEntrega { get; set; }

        [Required]
        public int AplicacionId { get; set; }

        public Aplicacion? Aplicacion { get; set; }

        [Required]
        [StringLength(120)]
        public string NombreAplicacion { get; set; } = string.Empty;

        [StringLength(80)]
        public string? Categoria { get; set; }

        [StringLength(120)]
        public string? UsuarioAplicacion { get; set; }

        [StringLength(150)]
        public string? CorreoAsociado { get; set; }

        [StringLength(100)]
        public string? Version { get; set; }

        [StringLength(150)]
        public string? SerialLicencia { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }
    }
}