using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required]
        [StringLength(20)]
        public string NumeroDocumento { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        public string PrimerApellido { get; set; } = string.Empty;

        [StringLength(80)]
        public string? SegundoApellido { get; set; }

        [Required]
        [StringLength(120)]
        public string Nombres { get; set; } = string.Empty;

        [StringLength(30)]
        public string? Telefono { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaIngreso { get; set; }

        [DataType(DataType.Date)]
        public DateTime? FechaRetiro { get; set; }

        [EmailAddress]
        [StringLength(150)]
        public string? CorreoElectronico { get; set; }

        [Required]
        [StringLength(100)]
        public string Departamento { get; set; } = string.Empty;

        [Required]
        [StringLength(120)]
        public string Cargo { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string Estado { get; set; } = "ACTIVO";

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}

