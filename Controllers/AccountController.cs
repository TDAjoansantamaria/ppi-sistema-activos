using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MiProyectoMVC.Data;
using MiProyectoMVC.Models.ViewModels;
using MiProyectoMVC.Services;

namespace MiProyectoMVC.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public AccountController(ApplicationDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        if (User.Identity != null && User.Identity.IsAuthenticated)
        {
            return RedirectToAction("Index", "Home");
        }

        return View(new LoginViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var usuarioTexto = modelo.UsuarioOCorreo.Trim().ToLower();

        var usuarioSistema = _context.UsuariosSistema
            .FirstOrDefault(u =>
                u.Activo &&
                (
                    u.NombreUsuario.ToLower() == usuarioTexto ||
                    u.Correo.ToLower() == usuarioTexto
                ));

        if (usuarioSistema == null)
        {
            ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
            return View(modelo);
        }

        bool claveNormalValida = PasswordHelper.VerifyPassword(modelo.Clave, usuarioSistema.ClaveHash);

        bool claveTemporalValida =
            !string.IsNullOrWhiteSpace(usuarioSistema.ClaveTemporalHash) &&
            usuarioSistema.FechaExpiracionClaveTemporal.HasValue &&
            usuarioSistema.FechaExpiracionClaveTemporal.Value >= DateTime.Now &&
            PasswordHelper.VerifyPassword(modelo.Clave, usuarioSistema.ClaveTemporalHash);

        if (!claveNormalValida && !claveTemporalValida)
        {
            ModelState.AddModelError("", "Usuario o contraseña incorrectos.");
            return View(modelo);
        }

        if (claveTemporalValida)
        {
            usuarioSistema.DebeCambiarClave = true;
        }

        usuarioSistema.FechaUltimoAcceso = DateTime.Now;
        _context.SaveChanges();

        await CrearSesion(usuarioSistema, modelo.Recordarme);

        if (usuarioSistema.DebeCambiarClave)
        {
            return RedirectToAction("CambiarClave");
        }

        return RedirectToAction("Index", "Home");
    }

    [Authorize]
    [HttpGet]
    public IActionResult CambiarClave()
    {
        return View(new CambiarClaveViewModel());
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarClave(CambiarClaveViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        int usuarioSistemaId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var usuarioSistema = _context.UsuariosSistema.Find(usuarioSistemaId);

        if (usuarioSistema == null)
        {
            return RedirectToAction("Login");
        }

        bool claveActualValida = PasswordHelper.VerifyPassword(modelo.ClaveActual, usuarioSistema.ClaveHash);

        bool claveTemporalValida =
            !string.IsNullOrWhiteSpace(usuarioSistema.ClaveTemporalHash) &&
            usuarioSistema.FechaExpiracionClaveTemporal.HasValue &&
            usuarioSistema.FechaExpiracionClaveTemporal.Value >= DateTime.Now &&
            PasswordHelper.VerifyPassword(modelo.ClaveActual, usuarioSistema.ClaveTemporalHash);

        if (!claveActualValida && !claveTemporalValida)
        {
            ModelState.AddModelError("", "La contraseña actual o temporal no es válida.");
            return View(modelo);
        }

        usuarioSistema.ClaveHash = PasswordHelper.HashPassword(modelo.NuevaClave);
        usuarioSistema.ClaveTemporalHash = null;
        usuarioSistema.FechaExpiracionClaveTemporal = null;
        usuarioSistema.DebeCambiarClave = false;
        usuarioSistema.FechaActualizacion = DateTime.Now;

        _context.SaveChanges();

        TempData["Mensaje"] = "Contraseña actualizada correctamente.";

        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult RecuperarClave()
    {
        return View(new RecuperarClaveViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RecuperarClave(RecuperarClaveViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        var correo = modelo.Correo.Trim().ToLower();

        var usuarioSistema = _context.UsuariosSistema
            .FirstOrDefault(u => u.Activo && u.Correo.ToLower() == correo);

        // Temporal para pruebas: muestra si el correo no existe.
        if (usuarioSistema == null)
        {
            TempData["Error"] = "El correo no existe en UsuariosSistema o el usuario está inactivo.";
            return RedirectToAction("Login");
        }

        string claveTemporal = PasswordHelper.GenerateTemporaryPassword();

        usuarioSistema.ClaveTemporalHash = PasswordHelper.HashPassword(claveTemporal);
        usuarioSistema.FechaExpiracionClaveTemporal = DateTime.Now.AddMinutes(15);
        usuarioSistema.DebeCambiarClave = true;
        usuarioSistema.FechaActualizacion = DateTime.Now;

        _context.SaveChanges();

        string asunto = "Recuperación de contraseña - Sistema de Activos";

        string cuerpo = $@"
            <div style='font-family: Arial, sans-serif; font-size: 14px; color: #333;'>
                <h2>Sistema de Activos</h2>

                <p>Hola,</p>

                <p>
                    Hemos recibido una solicitud para recuperar el acceso al
                    <strong>Sistema de Activos</strong>.
                </p>

                <p>Estos son sus datos de acceso temporal:</p>

                <table style='border-collapse: collapse; margin-top: 10px;'>
                    <tr>
                        <td style='padding: 6px; font-weight: bold;'>Usuario:</td>
                        <td style='padding: 6px;'>{usuarioSistema.NombreUsuario}</td>
                    </tr>
                    <tr>
                        <td style='padding: 6px; font-weight: bold;'>Clave temporal:</td>
                        <td style='padding: 6px; font-size: 16px; color: #000;'>
                            <strong>{claveTemporal}</strong>
                        </td>
                    </tr>
                </table>

                <p>
                    Esta clave temporal vence en <strong>15 minutos</strong>.
                </p>

                <p>
                    Al ingresar al sistema, deberá cambiar la contraseña por una nueva.
                </p>

                <p style='margin-top: 20px;'>
                    Si usted no solicitó este cambio, informe al área de Tecnología.
                </p>

                <hr />

                <p style='font-size: 12px; color: #777;'>
                    Este es un mensaje automático. Por favor no responder este correo.
                </p>
            </div>
        ";

        try
        {
            await _emailService.SendEmailAsync(usuarioSistema.Correo, asunto, cuerpo);

            TempData["Mensaje"] = "Clave temporal enviada correctamente al correo registrado.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "No se pudo enviar el correo: " + ex.Message;

            if (ex.InnerException != null)
            {
                TempData["Error"] += " | Detalle: " + ex.InnerException.Message;
            }
        }

        return RedirectToAction("Login");
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToAction("Login");
    }

    [HttpGet]
    public IActionResult AccesoDenegado()
    {
        return View();
    }

    private async Task CrearSesion(MiProyectoMVC.Models.UsuarioSistema usuarioSistema, bool recordar)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, usuarioSistema.Id.ToString()),
            new Claim(ClaimTypes.Name, usuarioSistema.NombreUsuario),
            new Claim(ClaimTypes.Email, usuarioSistema.Correo),
            new Claim(ClaimTypes.Role, usuarioSistema.Rol),
            new Claim("DebeCambiarClave", usuarioSistema.DebeCambiarClave ? "S" : "N")
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme
        );

        var principal = new ClaimsPrincipal(identity);

        var properties = new AuthenticationProperties
        {
            IsPersistent = recordar,
            ExpiresUtc = recordar
                ? DateTimeOffset.UtcNow.AddDays(5)
                : DateTimeOffset.UtcNow.AddHours(8)
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            properties
        );
    }
}