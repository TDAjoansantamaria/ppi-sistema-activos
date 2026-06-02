using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models
{
    public class ActaEntregaActivo
    {
        public int Id { get; set; }

        [Required]
        public int ActaEntregaId { get; set; }

        public ActaEntrega? ActaEntrega { get; set; }

        [Required]
        public int AsignacionActivoId { get; set; }

        public AsignacionActivo? AsignacionActivo { get; set; }

        [Required]
        public int ActivoId { get; set; }

        public Activo? Activo { get; set; }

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

        [StringLength(150)]
        public string? NombreActivo { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }
    }
}