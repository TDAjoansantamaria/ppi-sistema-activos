using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models.ViewModels
{
    public class RecuperarClaveViewModel
    {
        [Required(ErrorMessage = "Ingrese el correo electrónico.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [Display(Name = "Correo electrónico")]
        public string Correo { get; set; } = string.Empty;
    }
}