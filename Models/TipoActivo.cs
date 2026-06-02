using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models
{
    public class TipoActivo
    {
        public int Id { get; set; }

        [Required]
        [StringLength(80)]
        public string Nombre { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Prefijo { get; set; } = string.Empty;

        public int UltimoConsecutivo { get; set; } = 0;

        public int Digitos { get; set; } = 3;

        public bool Habilitado { get; set; } = true;

        public DateTime FechaCreacion { get; set; } = DateTime.Now;
    }
}