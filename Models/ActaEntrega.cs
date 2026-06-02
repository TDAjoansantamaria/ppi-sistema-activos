using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models
{
    public class ActaEntrega
    {
        public int Id { get; set; }

        [Required]
        [StringLength(30)]
        public string NumeroActa { get; set; } = string.Empty;

        [Required]
        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaActa { get; set; }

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

        [Required]
        [StringLength(30)]
        public string EstadoActa { get; set; } = "GENERADA";

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public ICollection<ActaEntregaActivo> Activos { get; set; } = new List<ActaEntregaActivo>();

        public ICollection<ActaEntregaSoftware> Software { get; set; } = new List<ActaEntregaSoftware>();
    }
}