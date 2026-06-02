using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models.ViewModels
{
    public class CambiarClaveViewModel
    {
        [Required(ErrorMessage = "Ingrese la contraseña actual o temporal.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña actual o temporal")]
        public string ClaveActual { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la nueva contraseña.")]
        [DataType(DataType.Password)]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "La contraseña debe tener mínimo 8 caracteres.")]
        [Display(Name = "Nueva contraseña")]
        public string NuevaClave { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme la nueva contraseña.")]
        [DataType(DataType.Password)]
        [Compare("NuevaClave", ErrorMessage = "Las contraseñas no coinciden.")]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarClave { get; set; } = string.Empty;
    }
}