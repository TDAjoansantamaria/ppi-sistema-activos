using System.ComponentModel.DataAnnotations;

namespace MiProyectoMVC.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Ingrese el usuario o correo.")]
        [Display(Name = "Usuario o correo")]
        public string UsuarioOCorreo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la contraseña.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Clave { get; set; } = string.Empty;

        public bool Recordarme { get; set; }
    }
}