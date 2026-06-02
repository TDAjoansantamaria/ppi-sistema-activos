using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models.ViewModels
{
    public class ActaEntregaCrearViewModel
    {
        [Required]
        public int UsuarioId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaActa { get; set; } = DateTime.Now;

        [StringLength(120)]
        public string? ResponsableEntrega { get; set; }

        [StringLength(100)]
        public string? UsuarioRed { get; set; }

        [StringLength(150)]
        public string? CorreoElectronico { get; set; }

        [StringLength(120)]
        public string? Proceso { get; set; }

        [StringLength(1000)]
        public string? ObservacionesGenerales { get; set; }

        public List<int> AsignacionesSeleccionadas { get; set; } = new();

        public List<SoftwareActaItemViewModel> SoftwareItems { get; set; } = new();
    }

    public class SoftwareActaItemViewModel
    {
        public int AplicacionId { get; set; }

        public bool Seleccionado { get; set; }

        public string? UsuarioAplicacion { get; set; }

        public string? CorreoAsociado { get; set; }

        public string? Version { get; set; }

        public string? SerialLicencia { get; set; }

        public string? Observaciones { get; set; }
    }
}