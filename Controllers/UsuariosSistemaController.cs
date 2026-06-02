using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiProyectoMVC.Data;
using MiProyectoMVC.Models;
using MiProyectoMVC.Services;

namespace MiProyectoMVC.Controllers;

[Authorize(Roles = "ADMINISTRADOR")]
public class UsuariosSistemaController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IEmailService _emailService;

    public UsuariosSistemaController(ApplicationDbContext context, IEmailService emailService)
    {
        _context = context;
        _emailService = emailService;
    }

    public IActionResult Index(string? buscar)
    {
        var consulta = _context.UsuariosSistema
            .Include(u => u.Usuario)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.Trim().ToLower();

            consulta = consulta.Where(u =>
                u.NombreUsuario.ToLower().Contains(buscar) ||
                u.Correo.ToLower().Contains(buscar) ||
                u.Rol.ToLower().Contains(buscar) ||
                (u.Usuario != null && u.Usuario.Nombres.ToLower().Contains(buscar)) ||
                (u.Usuario != null && u.Usuario.PrimerApellido.ToLower().Contains(buscar)) ||
                (u.Usuario != null && u.Usuario.NumeroDocumento.Contains(buscar))
            );
        }

        var usuariosSistema = consulta
            .OrderBy(u => u.NombreUsuario)
            .ToList();

        ViewBag.Buscar = buscar;

        ViewBag.Empleados = _context.Usuarios
            .Where(u => u.Estado == "ACTIVO")
            .OrderBy(u => u.PrimerApellido)
            .ThenBy(u => u.SegundoApellido)
            .ThenBy(u => u.Nombres)
            .ToList();

        return View(usuariosSistema);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Crear(
        int? usuarioId,
        string nombreUsuario,
        string correo,
        string rol,
        bool activo
    )
    {
        nombreUsuario = (nombreUsuario ?? "").Trim().ToLower();
        correo = (correo ?? "").Trim().ToLower();
        rol = (rol ?? "CONSULTA").Trim().ToUpper();

        if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(correo))
        {
            TempData["Error"] = "Debe ingresar usuario y correo.";
            return RedirectToAction("Index");
        }

        var existeUsuario = _context.UsuariosSistema.Any(u => u.NombreUsuario == nombreUsuario);

        if (existeUsuario)
        {
            TempData["Error"] = "Ya existe un usuario del sistema con ese nombre de usuario.";
            return RedirectToAction("Index");
        }

        var existeCorreo = _context.UsuariosSistema.Any(u => u.Correo == correo);

        if (existeCorreo)
        {
            TempData["Error"] = "Ya existe un usuario del sistema con ese correo.";
            return RedirectToAction("Index");
        }

        string claveTemporal = PasswordHelper.GenerateTemporaryPassword();

        var usuarioSistema = new UsuarioSistema
        {
            UsuarioId = usuarioId,
            NombreUsuario = nombreUsuario,
            Correo = correo,
            ClaveHash = PasswordHelper.HashPassword(claveTemporal),
            Rol = rol,
            Activo = activo,
            DebeCambiarClave = true,
            FechaCreacion = DateTime.Now
        };

        _context.UsuariosSistema.Add(usuarioSistema);
        _context.SaveChanges();

        try
        {
            await EnviarCorreoClaveTemporal(usuarioSistema, claveTemporal);

            TempData["Mensaje"] = "Usuario del sistema creado correctamente. Se envió la clave temporal al correo.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "Usuario creado, pero no se pudo enviar el correo: " + ex.Message;
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(
        int id,
        int? usuarioId,
        string nombreUsuario,
        string correo,
        string rol,
        bool activo
    )
    {
        var usuarioSistema = _context.UsuariosSistema.Find(id);

        if (usuarioSistema == null)
        {
            return NotFound();
        }

        nombreUsuario = (nombreUsuario ?? "").Trim().ToLower();
        correo = (correo ?? "").Trim().ToLower();
        rol = (rol ?? "CONSULTA").Trim().ToUpper();

        if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrWhiteSpace(correo))
        {
            TempData["Error"] = "Debe ingresar usuario y correo.";
            return RedirectToAction("Index");
        }

        var usuarioRepetido = _context.UsuariosSistema.Any(u =>
            u.NombreUsuario == nombreUsuario &&
            u.Id != id
        );

        if (usuarioRepetido)
        {
            TempData["Error"] = "Ya existe otro usuario del sistema con ese nombre de usuario.";
            return RedirectToAction("Index");
        }

        var correoRepetido = _context.UsuariosSistema.Any(u =>
            u.Correo == correo &&
            u.Id != id
        );

        if (correoRepetido)
        {
            TempData["Error"] = "Ya existe otro usuario del sistema con ese correo.";
            return RedirectToAction("Index");
        }

        usuarioSistema.UsuarioId = usuarioId;
        usuarioSistema.NombreUsuario = nombreUsuario;
        usuarioSistema.Correo = correo;
        usuarioSistema.Rol = rol;
        usuarioSistema.Activo = activo;
        usuarioSistema.FechaActualizacion = DateTime.Now;

        _context.SaveChanges();

        TempData["Mensaje"] = "Usuario del sistema actualizado correctamente.";

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CambiarEstado(int id)
    {
        var usuarioSistema = _context.UsuariosSistema.Find(id);

        if (usuarioSistema == null)
        {
            return NotFound();
        }

        usuarioSistema.Activo = !usuarioSistema.Activo;
        usuarioSistema.FechaActualizacion = DateTime.Now;

        _context.SaveChanges();

        TempData["Mensaje"] = usuarioSistema.Activo
            ? "Usuario activado correctamente."
            : "Usuario inactivado correctamente.";

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult ForzarCambioClave(int id)
    {
        var usuarioSistema = _context.UsuariosSistema.Find(id);

        if (usuarioSistema == null)
        {
            return NotFound();
        }

        usuarioSistema.DebeCambiarClave = true;
        usuarioSistema.FechaActualizacion = DateTime.Now;

        _context.SaveChanges();

        TempData["Mensaje"] = "Se solicitó cambio de contraseña para el usuario.";

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RestablecerClave(int id)
    {
        var usuarioSistema = _context.UsuariosSistema.Find(id);

        if (usuarioSistema == null)
        {
            return NotFound();
        }

        string claveTemporal = PasswordHelper.GenerateTemporaryPassword();

        usuarioSistema.ClaveTemporalHash = PasswordHelper.HashPassword(claveTemporal);
        usuarioSistema.FechaExpiracionClaveTemporal = DateTime.Now.AddMinutes(15);
        usuarioSistema.DebeCambiarClave = true;
        usuarioSistema.FechaActualizacion = DateTime.Now;

        _context.SaveChanges();

        try
        {
            await EnviarCorreoClaveTemporal(usuarioSistema, claveTemporal);

            TempData["Mensaje"] = "Clave temporal enviada correctamente al correo del usuario.";
        }
        catch (Exception ex)
        {
            TempData["Error"] = "No se pudo enviar la clave temporal: " + ex.Message;
        }

        return RedirectToAction("Index");
    }

    private async Task EnviarCorreoClaveTemporal(UsuarioSistema usuarioSistema, string claveTemporal)
    {
        string asunto = "Clave temporal - Sistema de Activos";

        string cuerpo = $@"
            <div style='font-family: Arial, sans-serif; font-size: 14px; color: #333;'>
                <h2>Sistema de Activos</h2>

                <p>Hola,</p>

                <p>
                    Se generó una clave temporal para ingresar al 
                    <strong>Sistema de Activos</strong>.
                </p>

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

                <p>Esta clave temporal vence en <strong>15 minutos</strong>.</p>

                <p>Al ingresar, el sistema solicitará cambiar la contraseña.</p>

                <hr />

                <p style='font-size: 12px; color: #777;'>
                    Este es un mensaje automático. Por favor no responder este correo.
                </p>
            </div>
        ";

        await _emailService.SendEmailAsync(usuarioSistema.Correo, asunto, cuerpo);
    }
}