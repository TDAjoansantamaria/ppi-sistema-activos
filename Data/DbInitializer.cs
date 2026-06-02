using MiProyectoMVC.Models;
using MiProyectoMVC.Services;

namespace MiProyectoMVC.Data
{
    public static class DbInitializer
    {
        public static void SeedUsuariosSistema(WebApplication app)
        {
            using var scope = app.Services.CreateScope();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            if (context.UsuariosSistema.Any())
            {
                return;
            }

            var admin = new UsuarioSistema
            {
                NombreUsuario = "admin",
                Correo = "admin@local.com",
                ClaveHash = PasswordHelper.HashPassword("Admin123*"),
                Rol = "ADMINISTRADOR",
                Activo = true,
                DebeCambiarClave = true,
                FechaCreacion = DateTime.Now
            };

            context.UsuariosSistema.Add(admin);
            context.SaveChanges();
        }
    }
}