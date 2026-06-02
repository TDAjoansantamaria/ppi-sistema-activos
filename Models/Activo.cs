using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models
{
    public class Activo
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string CodigoInterno { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string TipoActivo { get; set; } = string.Empty;

        [StringLength(80)]
        public string? Marca { get; set; }

        [StringLength(100)]
        public string? Modelo { get; set; }

        [StringLength(100)]
        public string? Serial { get; set; }

        [Required]
        [StringLength(150)]
        public string NombreActivo { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string EstadoActivo { get; set; } = "DISPONIBLE";

        [DataType(DataType.Date)]
        public DateTime? FechaCompra { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }

        // Campos opcionales para computadores
        [StringLength(100)]
        public string? Procesador { get; set; }

        [StringLength(50)]
        public string? MemoriaRam { get; set; }

        [StringLength(100)]
        public string? DiscoDuro { get; set; }

        [StringLength(100)]
        public string? SistemaOperativo { get; set; }

        [StringLength(100)]
        public string? VersionOffice { get; set; }

        [StringLength(150)]
        public string? SerialOffice { get; set; }

        // Campos opcionales para licencias o aplicaciones
        [StringLength(100)]
        public string? UsuarioAplicacion { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? CorreoAsociado { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaVencimientoLicencia { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}