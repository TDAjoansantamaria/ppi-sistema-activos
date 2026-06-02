using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiProyectoMVC.Data;
using MiProyectoMVC.Models;
using MiProyectoMVC.Models.ViewModels;

namespace MiProyectoMVC.Controllers;

public class ActasEntregaController : Controller
{
    private readonly ApplicationDbContext _context;

    public ActasEntregaController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(string? buscar)
    {
        var consulta = _context.ActasEntrega
            .Include(a => a.Usuario)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.Trim();

            consulta = consulta.Where(a =>
                a.NumeroActa.Contains(buscar) ||
                a.EstadoActa.Contains(buscar) ||
                (a.ResponsableEntrega != null && a.ResponsableEntrega.Contains(buscar)) ||
                a.Usuario!.NumeroDocumento.Contains(buscar) ||
                a.Usuario.Nombres.Contains(buscar) ||
                a.Usuario.PrimerApellido.Contains(buscar) ||
                (a.Usuario.SegundoApellido != null && a.Usuario.SegundoApellido.Contains(buscar))
            );
        }

        var actas = consulta
            .OrderByDescending(a => a.FechaActa)
            .ThenByDescending(a => a.Id)
            .ToList();

        ViewBag.Buscar = buscar;

        return View(actas);
    }

    public IActionResult Nueva(int? usuarioId)
    {
        var usuarios = _context.Usuarios
            .Where(u => u.Estado == "ACTIVO")
            .OrderBy(u => u.PrimerApellido)
            .ThenBy(u => u.SegundoApellido)
            .ThenBy(u => u.Nombres)
            .ToList();

        var aplicaciones = _context.Aplicaciones
            .Where(a => a.Habilitado)
            .OrderBy(a => a.Categoria)
            .ThenBy(a => a.Nombre)
            .ToList();

        var modelo = new ActaEntregaCrearViewModel
        {
            FechaActa = DateTime.Now
        };

        Usuario? usuarioSeleccionado = null;
        List<AsignacionActivo> asignacionesActivas = new();

        if (usuarioId.HasValue && usuarioId.Value > 0)
        {
            usuarioSeleccionado = _context.Usuarios
                .FirstOrDefault(u => u.Id == usuarioId.Value);

            if (usuarioSeleccionado != null)
            {
                modelo.UsuarioId = usuarioSeleccionado.Id;
                modelo.CorreoElectronico = usuarioSeleccionado.CorreoElectronico;
                modelo.Proceso = usuarioSeleccionado.Departamento;

                asignacionesActivas = _context.AsignacionesActivos
                    .Include(a => a.Activo)
                    .Where(a =>
                        a.UsuarioId == usuarioSeleccionado.Id &&
                        a.EstadoAsignacion == "ACTIVO")
                    .OrderBy(a => a.Activo!.TipoActivo)
                    .ThenBy(a => a.Activo!.CodigoInterno)
                    .ToList();
            }
        }

        modelo.SoftwareItems = aplicaciones
            .Select(a => new SoftwareActaItemViewModel
            {
                AplicacionId = a.Id,
                CorreoAsociado = a.Nombre == "CORREO ELECTRÓNICO" ? usuarioSeleccionado?.CorreoElectronico : null,
                UsuarioAplicacion = a.Nombre == "USUARIO DE RED" ? "" : null
            })
            .ToList();

        ViewBag.Usuarios = usuarios;
        ViewBag.UsuarioSeleccionado = usuarioSeleccionado;
        ViewBag.AsignacionesActivas = asignacionesActivas;
        ViewBag.Aplicaciones = aplicaciones;

        return View(modelo);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Generar(ActaEntregaCrearViewModel modelo)
    {
        var usuario = _context.Usuarios.Find(modelo.UsuarioId);

        if (usuario == null)
        {
            TempData["Error"] = "Debe seleccionar un usuario válido.";
            return RedirectToAction("Nueva");
        }

        var aplicaciones = _context.Aplicaciones
            .Where(a => a.Habilitado)
            .ToList();

        var softwareSeleccionado = modelo.SoftwareItems
            .Where(s => s.Seleccionado)
            .ToList();

        if (!modelo.AsignacionesSeleccionadas.Any() && !softwareSeleccionado.Any())
        {
            TempData["Error"] = "Debe seleccionar al menos un activo o un aplicativo para generar el acta.";
            return RedirectToAction("Nueva", new { usuarioId = modelo.UsuarioId });
        }

        var asignaciones = _context.AsignacionesActivos
            .Include(a => a.Activo)
            .Where(a =>
                modelo.AsignacionesSeleccionadas.Contains(a.Id) &&
                a.UsuarioId == modelo.UsuarioId &&
                a.EstadoAsignacion == "ACTIVO")
            .ToList();

        if (modelo.AsignacionesSeleccionadas.Any() &&
            asignaciones.Count != modelo.AsignacionesSeleccionadas.Count)
        {
            TempData["Error"] = "Una o varias asignaciones seleccionadas no son válidas.";
            return RedirectToAction("Nueva", new { usuarioId = modelo.UsuarioId });
        }

        using var transaction = _context.Database.BeginTransaction();

        try
        {
            var acta = new ActaEntrega
            {
                NumeroActa = "PENDIENTE",
                UsuarioId = modelo.UsuarioId,
                FechaActa = modelo.FechaActa == default ? DateTime.Now : modelo.FechaActa,
                ResponsableEntrega = NormalizarMayuscula(modelo.ResponsableEntrega),
                UsuarioRed = NormalizarMinuscula(modelo.UsuarioRed),
                CorreoElectronico = NormalizarMinuscula(modelo.CorreoElectronico ?? usuario.CorreoElectronico),
                Proceso = NormalizarMayuscula(modelo.Proceso ?? usuario.Departamento),
                ObservacionesGenerales = modelo.ObservacionesGenerales?.Trim(),
                EstadoActa = "GENERADA",
                FechaCreacion = DateTime.Now
            };

            _context.ActasEntrega.Add(acta);
            _context.SaveChanges();

            acta.NumeroActa = $"ACTA-{acta.Id.ToString("0000")}";

            foreach (var asignacion in asignaciones)
            {
                if (asignacion.Activo == null)
                {
                    continue;
                }

                var detalleActivo = new ActaEntregaActivo
                {
                    ActaEntregaId = acta.Id,
                    AsignacionActivoId = asignacion.Id,
                    ActivoId = asignacion.Activo.Id,
                    CodigoInterno = asignacion.Activo.CodigoInterno,
                    TipoActivo = asignacion.Activo.TipoActivo,
                    Marca = asignacion.Activo.Marca,
                    Modelo = asignacion.Activo.Modelo,
                    Serial = asignacion.Activo.Serial,
                    NombreActivo = asignacion.Activo.NombreActivo,
                    Observaciones = asignacion.Observaciones
                };

                _context.ActasEntregaActivos.Add(detalleActivo);

                asignacion.ActaEntrega = acta.NumeroActa;
            }

            foreach (var item in softwareSeleccionado)
            {
                var aplicacion = aplicaciones.FirstOrDefault(a => a.Id == item.AplicacionId);

                if (aplicacion == null)
                {
                    continue;
                }

                var detalleSoftware = new ActaEntregaSoftware
                {
                    ActaEntregaId = acta.Id,
                    AplicacionId = aplicacion.Id,
                    NombreAplicacion = aplicacion.Nombre,
                    Categoria = aplicacion.Categoria,
                    UsuarioAplicacion = NormalizarMinuscula(item.UsuarioAplicacion),
                    CorreoAsociado = NormalizarMinuscula(item.CorreoAsociado),
                    Version = item.Version?.Trim(),
                    SerialLicencia = item.SerialLicencia?.Trim(),
                    Observaciones = item.Observaciones?.Trim()
                };

                _context.ActasEntregaSoftware.Add(detalleSoftware);
            }

            _context.SaveChanges();

            transaction.Commit();

            TempData["Mensaje"] = $"Acta generada correctamente: {acta.NumeroActa}";

            return RedirectToAction("Pdf", new { id = acta.Id });
        }
        catch
        {
            transaction.Rollback();

            TempData["Error"] = "No se pudo generar el acta. Intente nuevamente.";

            return RedirectToAction("Nueva", new { usuarioId = modelo.UsuarioId });
        }
    }

    public IActionResult Pdf(int id)
    {
        var acta = _context.ActasEntrega
            .Include(a => a.Usuario)
            .Include(a => a.Activos)
            .Include(a => a.Software)
            .FirstOrDefault(a => a.Id == id);

        if (acta == null)
        {
            return NotFound();
        }

        return View(acta);
    }

    private string? NormalizarMayuscula(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor)
            ? null
            : valor.Trim().ToUpper();
    }

    private string? NormalizarMinuscula(string? valor)
    {
        return string.IsNullOrWhiteSpace(valor)
            ? null
            : valor.Trim().ToLower();
    }
}