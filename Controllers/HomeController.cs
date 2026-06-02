using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiProyectoMVC.Data;
using MiProyectoMVC.Models;
using MiProyectoMVC.Models.ViewModels;

namespace MiProyectoMVC.Controllers;

public class HomeController : Controller
{
    private readonly ApplicationDbContext _context;

    public HomeController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index()
    {
        var totalUsuariosActivos = _context.Usuarios
            .Count(u => u.Estado == "ACTIVO");

        var usuariosConActivos = _context.AsignacionesActivos
            .Where(a => a.EstadoAsignacion == "ACTIVO")
            .Select(a => a.UsuarioId)
            .Distinct()
            .Count();

        var modelo = new DashboardViewModel
        {
            TotalUsuariosActivos = totalUsuariosActivos,

            TotalActivos = _context.Activos.Count(),

            TotalActivosAsignados = _context.Activos
                .Count(a => a.EstadoActivo == "ASIGNADO"),

            TotalActivosDisponibles = _context.Activos
                .Count(a => a.EstadoActivo == "DISPONIBLE"),

            TotalActivosMantenimiento = _context.Activos
                .Count(a => a.EstadoActivo == "MANTENIMIENTO"),

            TotalActivosPerdidos = _context.Activos
                .Count(a => a.EstadoActivo == "PERDIDO"),

            TotalActivosDadosDeBaja = _context.Activos
                .Count(a => a.EstadoActivo == "DADO DE BAJA"),

            TotalActasGeneradas = _context.ActasEntrega
                .Count(a => a.EstadoActa == "GENERADA"),

            TotalAsignacionesSinActa = _context.AsignacionesActivos
                .Count(a =>
                    a.EstadoAsignacion == "ACTIVO" &&
                    string.IsNullOrEmpty(a.ActaEntrega)),

            TotalUsuariosConActivos = usuariosConActivos,

            TotalUsuariosSinActivos = Math.Max(totalUsuariosActivos - usuariosConActivos, 0),

            ActivosPorTipo = _context.Activos
                .GroupBy(a => a.TipoActivo)
                .Select(g => new DashboardConteoItem
                {
                    Nombre = g.Key,
                    Cantidad = g.Count()
                })
                .OrderByDescending(x => x.Cantidad)
                .ToList(),

            ActivosPorEstado = _context.Activos
                .GroupBy(a => a.EstadoActivo)
                .Select(g => new DashboardConteoItem
                {
                    Nombre = g.Key,
                    Cantidad = g.Count()
                })
                .OrderByDescending(x => x.Cantidad)
                .ToList()
        };

        modelo.UltimasActas = _context.ActasEntrega
            .Include(a => a.Usuario)
            .OrderByDescending(a => a.FechaActa)
            .ThenByDescending(a => a.Id)
            .Take(5)
            .AsEnumerable()
            .Select(a => new DashboardUltimaActaItem
            {
                NumeroActa = a.NumeroActa,
                FechaActa = a.FechaActa,
                Usuario = $"{a.Usuario?.Nombres} {a.Usuario?.PrimerApellido} {a.Usuario?.SegundoApellido}".Trim(),
                Documento = a.Usuario?.NumeroDocumento ?? "",
                EstadoActa = a.EstadoActa
            })
            .ToList();

        modelo.UltimasEntregas = _context.AsignacionesActivos
            .Include(a => a.Usuario)
            .Include(a => a.Activo)
            .OrderByDescending(a => a.FechaEntrega)
            .ThenByDescending(a => a.Id)
            .Take(5)
            .AsEnumerable()
            .Select(a => new DashboardUltimaEntregaItem
            {
                CodigoActivo = a.Activo?.CodigoInterno ?? "",
                TipoActivo = a.Activo?.TipoActivo ?? "",
                NombreActivo = a.Activo?.NombreActivo ?? "",
                Usuario = $"{a.Usuario?.Nombres} {a.Usuario?.PrimerApellido} {a.Usuario?.SegundoApellido}".Trim(),
                FechaEntrega = a.FechaEntrega,
                EstadoAsignacion = a.EstadoAsignacion,
                ActaEntrega = a.ActaEntrega
            })
            .ToList();

        return View(modelo);
    }

    public IActionResult Usuarios(string? buscar)
    {
        var consulta = _context.Usuarios.AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.Trim();

            consulta = consulta.Where(u =>
                u.NumeroDocumento.Contains(buscar) ||
                u.PrimerApellido.Contains(buscar) ||
                (u.SegundoApellido != null && u.SegundoApellido.Contains(buscar)) ||
                u.Nombres.Contains(buscar) ||
                (u.Telefono != null && u.Telefono.Contains(buscar)) ||
                (u.CorreoElectronico != null && u.CorreoElectronico.Contains(buscar)) ||
                u.Departamento.Contains(buscar) ||
                u.Cargo.Contains(buscar) ||
                u.Estado.Contains(buscar)
            );
        }

        var usuarios = consulta
            .OrderBy(u => u.PrimerApellido)
            .ThenBy(u => u.SegundoApellido)
            .ThenBy(u => u.Nombres)
            .ToList();

        ViewBag.Buscar = buscar;

        return View(usuarios);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult CrearUsuario(Usuario usuario)
    {
        NormalizarUsuario(usuario);

        if (ModelState.IsValid)
        {
            usuario.FechaCreacion = DateTime.Now;

            _context.Usuarios.Add(usuario);
            _context.SaveChanges();

            TempData["Mensaje"] = "Usuario creado correctamente.";
        }
        else
        {
            TempData["Error"] = "No se pudo crear el usuario. Verifica los campos obligatorios.";
        }

        return RedirectToAction("Usuarios");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EditarUsuario(Usuario usuario)
    {
        NormalizarUsuario(usuario);

        var usuarioBD = _context.Usuarios.Find(usuario.Id);

        if (usuarioBD == null)
        {
            return NotFound();
        }

        usuarioBD.NumeroDocumento = usuario.NumeroDocumento;
        usuarioBD.PrimerApellido = usuario.PrimerApellido;
        usuarioBD.SegundoApellido = usuario.SegundoApellido;
        usuarioBD.Nombres = usuario.Nombres;
        usuarioBD.Telefono = usuario.Telefono;
        usuarioBD.FechaIngreso = usuario.FechaIngreso;
        usuarioBD.FechaRetiro = usuario.FechaRetiro;
        usuarioBD.CorreoElectronico = usuario.CorreoElectronico;
        usuarioBD.Departamento = usuario.Departamento;
        usuarioBD.Cargo = usuario.Cargo;
        usuarioBD.Estado = usuario.Estado;

        _context.SaveChanges();

        TempData["Mensaje"] = "Usuario actualizado correctamente.";

        return RedirectToAction("Usuarios");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult EliminarUsuario(int id)
    {
        var usuarioBD = _context.Usuarios.Find(id);

        if (usuarioBD == null)
        {
            return NotFound();
        }

        _context.Usuarios.Remove(usuarioBD);
        _context.SaveChanges();

        TempData["Mensaje"] = "Usuario eliminado correctamente.";

        return RedirectToAction("Usuarios");
    }

    private void NormalizarUsuario(Usuario usuario)
    {
        usuario.NumeroDocumento = (usuario.NumeroDocumento ?? "").Trim();

        usuario.PrimerApellido = (usuario.PrimerApellido ?? "").Trim().ToUpper();
        usuario.SegundoApellido = usuario.SegundoApellido?.Trim().ToUpper();
        usuario.Nombres = (usuario.Nombres ?? "").Trim().ToUpper();

        usuario.Telefono = usuario.Telefono?.Trim();

        usuario.CorreoElectronico = usuario.CorreoElectronico?.Trim().ToLower();

        usuario.Departamento = (usuario.Departamento ?? "").Trim().ToUpper();
        usuario.Cargo = (usuario.Cargo ?? "").Trim().ToUpper();
        usuario.Estado = (usuario.Estado ?? "ACTIVO").Trim().ToUpper();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel
        {
            RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
        });
    }
}