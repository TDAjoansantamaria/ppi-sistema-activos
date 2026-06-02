using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiProyectoMVC.Data;
using MiProyectoMVC.Models;

namespace MiProyectoMVC.Controllers;

public class AsignacionesActivosController : Controller
{
    private readonly ApplicationDbContext _context;

    public AsignacionesActivosController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(string? buscar)
    {
        var consulta = _context.AsignacionesActivos
            .Include(a => a.Usuario)
            .Include(a => a.Activo)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.Trim();

            consulta = consulta.Where(a =>
                a.Usuario!.NumeroDocumento.Contains(buscar) ||
                a.Usuario.PrimerApellido.Contains(buscar) ||
                a.Usuario.Nombres.Contains(buscar) ||
                a.Activo!.CodigoInterno.Contains(buscar) ||
                a.Activo.TipoActivo.Contains(buscar) ||
                a.Activo.NombreActivo.Contains(buscar) ||
                a.Activo.Serial!.Contains(buscar) ||
                a.EstadoAsignacion.Contains(buscar) ||
                (a.ResponsableEntrega != null && a.ResponsableEntrega.Contains(buscar))
            );
        }

        var asignaciones = consulta
            .OrderByDescending(a => a.FechaEntrega)
            .ThenBy(a => a.Usuario!.PrimerApellido)
            .ToList();

        CargarCombos();

        ViewBag.Buscar = buscar;

        return View(asignaciones);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(AsignacionActivo asignacion)
    {
        NormalizarAsignacion(asignacion);

        var usuario = _context.Usuarios.Find(asignacion.UsuarioId);
        var activo = _context.Activos.Find(asignacion.ActivoId);

        if (usuario == null)
        {
            TempData["Error"] = "El usuario seleccionado no existe.";
            return RedirectToAction("Index");
        }

        if (activo == null)
        {
            TempData["Error"] = "El activo seleccionado no existe.";
            return RedirectToAction("Index");
        }

        if (activo.EstadoActivo != "DISPONIBLE")
        {
            TempData["Error"] = "El activo seleccionado no está disponible para asignación.";
            return RedirectToAction("Index");
        }

        asignacion.EstadoAsignacion = "ACTIVO";
        asignacion.FechaDevolucion = null;
        asignacion.FechaCreacion = DateTime.Now;

        activo.EstadoActivo = "ASIGNADO";

        _context.AsignacionesActivos.Add(asignacion);
        _context.SaveChanges();

        TempData["Mensaje"] = "Activo asignado correctamente.";

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(AsignacionActivo asignacion)
    {
        NormalizarAsignacion(asignacion);

        var asignacionBD = _context.AsignacionesActivos
            .Include(a => a.Activo)
            .FirstOrDefault(a => a.Id == asignacion.Id);

        if (asignacionBD == null)
        {
            return NotFound();
        }

        asignacionBD.FechaEntrega = asignacion.FechaEntrega;
        asignacionBD.FechaDevolucion = asignacion.FechaDevolucion;
        asignacionBD.EstadoAsignacion = asignacion.EstadoAsignacion;
        asignacionBD.ResponsableEntrega = asignacion.ResponsableEntrega;
        asignacionBD.ActaEntrega = asignacion.ActaEntrega;
        asignacionBD.Observaciones = asignacion.Observaciones;

        if (asignacionBD.Activo != null)
        {
            if (asignacionBD.EstadoAsignacion == "ACTIVO")
            {
                asignacionBD.Activo.EstadoActivo = "ASIGNADO";
                asignacionBD.FechaDevolucion = null;
            }
            else if (asignacionBD.EstadoAsignacion == "DEVUELTO")
            {
                asignacionBD.Activo.EstadoActivo = "DISPONIBLE";

                if (!asignacionBD.FechaDevolucion.HasValue)
                {
                    asignacionBD.FechaDevolucion = DateTime.Now;
                }
            }
            else if (asignacionBD.EstadoAsignacion == "PERDIDO")
            {
                asignacionBD.Activo.EstadoActivo = "PERDIDO";
            }
            else if (asignacionBD.EstadoAsignacion == "DAÑADO")
            {
                asignacionBD.Activo.EstadoActivo = "MANTENIMIENTO";
            }
        }

        _context.SaveChanges();

        TempData["Mensaje"] = "Asignación actualizada correctamente.";

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Devolver(int id, DateTime fechaDevolucion, string? observacionesDevolucion)
    {
        var asignacionBD = _context.AsignacionesActivos
            .Include(a => a.Activo)
            .FirstOrDefault(a => a.Id == id);

        if (asignacionBD == null)
        {
            return NotFound();
        }

        asignacionBD.EstadoAsignacion = "DEVUELTO";
        asignacionBD.FechaDevolucion = fechaDevolucion;

        if (!string.IsNullOrWhiteSpace(observacionesDevolucion))
        {
            var textoDevolucion = observacionesDevolucion.Trim();

            if (string.IsNullOrWhiteSpace(asignacionBD.Observaciones))
            {
                asignacionBD.Observaciones = $"DEVOLUCIÓN: {textoDevolucion}";
            }
            else
            {
                asignacionBD.Observaciones = $"{asignacionBD.Observaciones} | DEVOLUCIÓN: {textoDevolucion}";
            }
        }

        if (asignacionBD.Activo != null)
        {
            asignacionBD.Activo.EstadoActivo = "DISPONIBLE";
        }

        _context.SaveChanges();

        TempData["Mensaje"] = "Devolución registrada correctamente.";

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        var asignacionBD = _context.AsignacionesActivos
            .Include(a => a.Activo)
            .FirstOrDefault(a => a.Id == id);

        if (asignacionBD == null)
        {
            return NotFound();
        }

        if (asignacionBD.EstadoAsignacion == "ACTIVO" && asignacionBD.Activo != null)
        {
            asignacionBD.Activo.EstadoActivo = "DISPONIBLE";
        }

        _context.AsignacionesActivos.Remove(asignacionBD);
        _context.SaveChanges();

        TempData["Mensaje"] = "Asignación eliminada correctamente.";

        return RedirectToAction("Index");
    }

    private void CargarCombos()
    {
        var usuarios = _context.Usuarios
            .Where(u => u.Estado == "ACTIVO")
            .OrderBy(u => u.PrimerApellido)
            .ThenBy(u => u.SegundoApellido)
            .ThenBy(u => u.Nombres)
            .ToList();

        var activosDisponibles = _context.Activos
            .Where(a => a.EstadoActivo == "DISPONIBLE")
            .OrderBy(a => a.TipoActivo)
            .ThenBy(a => a.CodigoInterno)
            .ToList();

        var tiposActivosDisponibles = activosDisponibles
            .Select(a => a.TipoActivo)
            .Distinct()
            .OrderBy(t => t)
            .ToList();

        ViewBag.Usuarios = usuarios;
        ViewBag.ActivosDisponibles = activosDisponibles;
        ViewBag.TiposActivosDisponibles = tiposActivosDisponibles;
    }

    private void NormalizarAsignacion(AsignacionActivo asignacion)
    {
        asignacion.EstadoAsignacion = (asignacion.EstadoAsignacion ?? "ACTIVO").Trim().ToUpper();
        asignacion.ResponsableEntrega = asignacion.ResponsableEntrega?.Trim().ToUpper();
        asignacion.ActaEntrega = asignacion.ActaEntrega?.Trim().ToUpper();
        asignacion.Observaciones = asignacion.Observaciones?.Trim();
    }
}