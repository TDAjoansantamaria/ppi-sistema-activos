using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models
{
    public class Aplicacion
    {
        public int Id { get; set; }

        [Required]
        [StringLength(120)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(80)]
        public string Categoria { get; set; } = string.Empty;

        public bool RequiereUsuario { get; set; }

        public bool RequiereCorreo { get; set; }

        public bool RequiereVersion { get; set; }

        public bool RequiereSerial { get; set; }

        public bool Habilitado { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}