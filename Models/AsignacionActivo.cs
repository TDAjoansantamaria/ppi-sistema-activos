using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models
{
    public class AsignacionActivo
    {
        public int Id { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        [Required]
        public int ActivoId { get; set; }

        public Activo? Activo { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaEntrega { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaDevolucion { get; set; }

        [Required]
        [StringLength(30)]
        public string EstadoAsignacion { get; set; } = "ACTIVO";

        [StringLength(120)]
        public string? ResponsableEntrega { get; set; }

        [StringLength(50)]
        public string? ActaEntrega { get; set; }

        [StringLength(500)]
        public string? Observaciones { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}