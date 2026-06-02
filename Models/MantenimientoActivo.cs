using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models
{
    public class MantenimientoActivo
    {
        public int Id { get; set; }

        [Required]
        public int ActivoId { get; set; }

        public Activo? Activo { get; set; }

        [Required]
        [StringLength(30)]
        public string TipoMantenimiento { get; set; } = "PREVENTIVO";

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaProgramada { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaRealizada { get; set; }

        [StringLength(120)]
        public string? Responsable { get; set; }

        [Required]
        [StringLength(30)]
        public string EstadoMantenimiento { get; set; } = "PROGRAMADO";

        [StringLength(30)]
        public string? EstadoAnteriorActivo { get; set; }

        [StringLength(1000)]
        public string? Diagnostico { get; set; }

        [StringLength(1000)]
        public string? ActividadesRealizadas { get; set; }

        [StringLength(500)]
        public string? RepuestosCambiados { get; set; }

        [StringLength(1000)]
        public string? Observaciones { get; set; }

        [DataType(DataType.Date)]
        public DateTime? ProximaFecha { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public DateTime? FechaActualizacion { get; set; }
    }
}