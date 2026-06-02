using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiProyectoMVC.Data;
using MiProyectoMVC.Models;

namespace MiProyectoMVC.Controllers;

public class ActivosController : Controller
{
    private readonly ApplicationDbContext _context;

    public ActivosController(ApplicationDbContext context)
    {
        _context = context;
    }

    public IActionResult Index(string? buscar)
    {
        var consulta = _context.Activos.AsQueryable();

        if (!string.IsNullOrWhiteSpace(buscar))
        {
            buscar = buscar.Trim();

            consulta = consulta.Where(a =>
                a.CodigoInterno.Contains(buscar) ||
                a.TipoActivo.Contains(buscar) ||
                (a.Marca != null && a.Marca.Contains(buscar)) ||
                (a.Modelo != null && a.Modelo.Contains(buscar)) ||
                (a.Serial != null && a.Serial.Contains(buscar)) ||
                a.NombreActivo.Contains(buscar) ||
                a.EstadoActivo.Contains(buscar) ||
                (a.UsuarioAplicacion != null && a.UsuarioAplicacion.Contains(buscar)) ||
                (a.CorreoAsociado != null && a.CorreoAsociado.Contains(buscar))
            );
        }

        var activos = consulta
            .OrderBy(a => a.TipoActivo)
            .ThenBy(a => a.CodigoInterno)
            .ToList();

        ViewBag.Buscar = buscar;

        ViewBag.Usuarios = _context.Usuarios
            .Where(u => u.Estado == "ACTIVO")
            .OrderBy(u => u.PrimerApellido)
            .ThenBy(u => u.SegundoApellido)
            .ThenBy(u => u.Nombres)
            .ToList();

        ViewBag.TiposActivos = _context.TiposActivos
            .Where(t => t.Habilitado)
            .OrderBy(t => t.Nombre)
            .ToList();

        return View(activos);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Crear(
        Activo activo,
        int tipoActivoId,
        int? usuarioAsignadoId,
        DateTime? fechaEntrega,
        string? responsableEntrega,
        string? observacionesEntrega
    )
    {
        var tipoActivo = _context.TiposActivos
            .FirstOrDefault(t => t.Id == tipoActivoId && t.Habilitado);

        if (tipoActivo == null)
        {
            TempData["Error"] = "Debe seleccionar un tipo de activo válido.";
            return RedirectToAction("Index");
        }

        activo.TipoActivo = tipoActivo.Nombre;
        activo.CodigoInterno = "PENDIENTE";

        NormalizarActivo(activo);

        ModelState.Remove(nameof(Activo.CodigoInterno));
        ModelState.Remove(nameof(Activo.TipoActivo));

        if (!ModelState.IsValid)
        {
            TempData["Error"] = "No se pudo crear el activo. Verifica los campos obligatorios.";
            return RedirectToAction("Index");
        }

        using var transaction = _context.Database.BeginTransaction();

        try
        {
            tipoActivo = _context.TiposActivos
                .FirstOrDefault(t => t.Id == tipoActivoId && t.Habilitado);

            if (tipoActivo == null)
            {
                TempData["Error"] = "El tipo de activo seleccionado ya no está disponible.";
                return RedirectToAction("Index");
            }

            activo.TipoActivo = tipoActivo.Nombre;
            activo.CodigoInterno = GenerarCodigoInterno(tipoActivo);
            activo.FechaCreacion = DateTime.Now;

            if (usuarioAsignadoId.HasValue && usuarioAsignadoId.Value > 0)
            {
                var usuario = _context.Usuarios.Find(usuarioAsignadoId.Value);

                if (usuario == null)
                {
                    TempData["Error"] = "El usuario seleccionado no existe.";
                    return RedirectToAction("Index");
                }

                activo.EstadoActivo = "ASIGNADO";

                _context.Activos.Add(activo);
                _context.SaveChanges();

                var asignacion = new AsignacionActivo
                {
                    UsuarioId = usuarioAsignadoId.Value,
                    ActivoId = activo.Id,
                    FechaEntrega = fechaEntrega ?? DateTime.Now,
                    EstadoAsignacion = "ACTIVO",
                    ResponsableEntrega = responsableEntrega?.Trim().ToUpper(),
                    Observaciones = observacionesEntrega?.Trim(),
                    FechaCreacion = DateTime.Now
                };

                _context.AsignacionesActivos.Add(asignacion);
                _context.SaveChanges();

                transaction.Commit();

                TempData["Mensaje"] = $"Activo creado y asignado correctamente. Código generado: {activo.CodigoInterno}";
            }
            else
            {
                if (activo.EstadoActivo == "ASIGNADO")
                {
                    activo.EstadoActivo = "DISPONIBLE";
                }

                _context.Activos.Add(activo);
                _context.SaveChanges();

                transaction.Commit();

                TempData["Mensaje"] = $"Activo creado correctamente. Código generado: {activo.CodigoInterno}";
            }
        }
        catch (DbUpdateException)
        {
            transaction.Rollback();

            TempData["Error"] = "No se pudo crear el activo. Es posible que el código interno generado ya exista.";
        }
        catch
        {
            transaction.Rollback();

            TempData["Error"] = "Ocurrió un error inesperado al crear el activo.";
        }

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Editar(Activo activo)
    {
        NormalizarActivo(activo);

        var activoBD = _context.Activos.Find(activo.Id);

        if (activoBD == null)
        {
            return NotFound();
        }

        activoBD.Marca = activo.Marca;
        activoBD.Modelo = activo.Modelo;
        activoBD.Serial = activo.Serial;
        activoBD.NombreActivo = activo.NombreActivo;
        activoBD.EstadoActivo = activo.EstadoActivo;
        activoBD.FechaCompra = activo.FechaCompra;
        activoBD.Observaciones = activo.Observaciones;

        activoBD.Procesador = activo.Procesador;
        activoBD.MemoriaRam = activo.MemoriaRam;
        activoBD.DiscoDuro = activo.DiscoDuro;
        activoBD.SistemaOperativo = activo.SistemaOperativo;
        activoBD.VersionOffice = activo.VersionOffice;
        activoBD.SerialOffice = activo.SerialOffice;

        activoBD.UsuarioAplicacion = activo.UsuarioAplicacion;
        activoBD.CorreoAsociado = activo.CorreoAsociado;
        activoBD.FechaVencimientoLicencia = activo.FechaVencimientoLicencia;

        _context.SaveChanges();

        TempData["Mensaje"] = "Activo actualizado correctamente.";

        return RedirectToAction("Index");
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Eliminar(int id)
    {
        var activoBD = _context.Activos.Find(id);

        if (activoBD == null)
        {
            return NotFound();
        }

        var tieneAsignaciones = _context.AsignacionesActivos.Any(a => a.ActivoId == id);

        if (tieneAsignaciones)
        {
            TempData["Error"] = "No se puede eliminar el activo porque ya tiene historial de asignaciones.";
            return RedirectToAction("Index");
        }

        _context.Activos.Remove(activoBD);
        _context.SaveChanges();

        TempData["Mensaje"] = "Activo eliminado correctamente.";

        return RedirectToAction("Index");
    }

    private string GenerarCodigoInterno(TipoActivo tipoActivo)
    {
        var prefijo = tipoActivo.Prefijo.Trim().ToUpper();

        var codigosExistentes = _context.Activos
            .Where(a => a.CodigoInterno.StartsWith(prefijo))
            .Select(a => a.CodigoInterno)
            .ToList();

        var maximoConsecutivo = tipoActivo.UltimoConsecutivo;

        foreach (var codigo in codigosExistentes)
        {
            var parteNumerica = codigo.Substring(prefijo.Length);

            if (int.TryParse(parteNumerica, out int numero))
            {
                if (numero > maximoConsecutivo)
                {
                    maximoConsecutivo = numero;
                }
            }
        }

        var siguiente = maximoConsecutivo + 1;

        tipoActivo.UltimoConsecutivo = siguiente;

        return $"{prefijo}{siguiente.ToString().PadLeft(tipoActivo.Digitos, '0')}";
    }

    private void NormalizarActivo(Activo activo)
    {
        activo.CodigoInterno = (activo.CodigoInterno ?? "").Trim().ToUpper();
        activo.TipoActivo = (activo.TipoActivo ?? "").Trim().ToUpper();
        activo.Marca = activo.Marca?.Trim().ToUpper();
        activo.Modelo = activo.Modelo?.Trim().ToUpper();
        activo.Serial = activo.Serial?.Trim().ToUpper();
        activo.NombreActivo = (activo.NombreActivo ?? "").Trim().ToUpper();
        activo.EstadoActivo = (activo.EstadoActivo ?? "DISPONIBLE").Trim().ToUpper();

        activo.Observaciones = activo.Observaciones?.Trim();

        activo.Procesador = activo.Procesador?.Trim().ToUpper();
        activo.MemoriaRam = activo.MemoriaRam?.Trim().ToUpper();
        activo.DiscoDuro = activo.DiscoDuro?.Trim().ToUpper();
        activo.SistemaOperativo = activo.SistemaOperativo?.Trim().ToUpper();
        activo.VersionOffice = activo.VersionOffice?.Trim().ToUpper();
        activo.SerialOffice = activo.SerialOffice?.Trim().ToUpper();

        activo.UsuarioAplicacion = activo.UsuarioAplicacion?.Trim().ToUpper();
        activo.CorreoAsociado = activo.CorreoAsociado?.Trim().ToLower();
    }
}