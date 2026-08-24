using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;
using SistemaEscolarWeb.Services;
using SistemaEscolarWeb.ViewModels;

namespace SistemaEscolarWeb.Controllers;

/// <summary>
/// Administración de asignaciones coordinador ↔ carrera.
/// El nombre del controlador es "CoordinadoresCarrera" para coincidir con el
/// campo `controlador` registrado en la tabla `modulos` (Submódulo 2.1).
/// </summary>
public class CoordinadoresCarreraController : Controller
{
    private readonly SistemaEscolarContext _db;
    private readonly ISesionesService _sesiones;
    private readonly ILogger<CoordinadoresCarreraController> _log;

    // ID del rol COORDINADOR (definido en Migración 03)
    private const int ROL_COORDINADOR_ID = 5;

    public CoordinadoresCarreraController(
        SistemaEscolarContext db,
        ISesionesService sesiones,
        ILogger<CoordinadoresCarreraController> log)
    {
        _db = db;
        _sesiones = sesiones;
        _log = log;
    }

    // -------------------------------------------------------------------------
    // LISTADO
    // -------------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Index(
        bool incluirInactivas = false,
        string? buscarUsuario = null,
        int? filtroCarreraId = null)
    {
        var query = _db.Coordinadorcarreras
            .Include(cc => cc.Usuario)
            .Include(cc => cc.Carrera)
            .AsNoTracking()
            .AsQueryable();

        if (!incluirInactivas)
            query = query.Where(cc => cc.Activo);

        if (!string.IsNullOrWhiteSpace(buscarUsuario))
        {
            var t = buscarUsuario.Trim().ToLower();
            query = query.Where(cc =>
                cc.Usuario.Usuario1.ToLower().Contains(t) ||
                (cc.Usuario.Correo != null && cc.Usuario.Correo.ToLower().Contains(t)));
        }

        if (filtroCarreraId.HasValue)
            query = query.Where(cc => cc.Carreraid == filtroCarreraId.Value);

        var lista = await query
            .OrderBy(cc => cc.Carrera.Nombre)
            .ThenBy(cc => cc.Usuario.Usuario1)
            .ToListAsync();

        // Enriquecer con panorama de gestión (conteos por carrera)
        // Nota: se calcula por carrera, no por coordinador — todos los coordinadores
        // de una misma carrera ven los mismos números.
        var carrerasIds = lista.Select(x => x.Carreraid).Distinct().ToList();

        var alumnosPorCarrera = await _db.Alumnos
            .Where(a => carrerasIds.Contains(a.Carreraid))
            .GroupBy(a => a.Carreraid)
            .Select(g => new { CarreraId = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.CarreraId, x => x.Total);

        var materiasPorCarrera = await _db.Materias
            .Where(m => carrerasIds.Contains(m.Carreraid))
            .GroupBy(m => m.Carreraid)
            .Select(g => new { CarreraId = g.Key, Total = g.Count() })
            .ToDictionaryAsync(x => x.CarreraId, x => x.Total);

        var gruposPorCarrera = await _db.Grupos
            .Where(g => carrerasIds.Contains(g.Carreraid ?? 0))
            .GroupBy(g => g.Carreraid!.Value)
            .Select(x => new { CarreraId = x.Key, Total = x.Count() })
            .ToDictionaryAsync(x => x.CarreraId, x => x.Total);

        var asignaciones = lista.Select(cc => new CoordinadorAsignacion
        {
            Id              = cc.Id,
            UsuarioId       = cc.Usuarioid,
            UsuarioNombre   = cc.Usuario.Usuario1,
            UsuarioCorreo   = cc.Usuario.Correo,
            UsuarioActivo   = cc.Usuario.Activo == true,
            CarreraId       = cc.Carreraid,
            CarreraNombre   = cc.Carrera.Nombre,
            CarreraClave    = cc.Carrera.Clave ?? "",
            FechaAsignacion = cc.Fechaasignacion,
            Activo          = cc.Activo,
            TotalAlumnos    = alumnosPorCarrera.GetValueOrDefault(cc.Carreraid, 0),
            TotalMaterias   = materiasPorCarrera.GetValueOrDefault(cc.Carreraid, 0),
            TotalGrupos     = gruposPorCarrera.GetValueOrDefault(cc.Carreraid, 0)
        }).ToList();

        // Selector de carreras (para el filtro)
        var carrerasFiltro = await _db.Carreras
            .OrderBy(c => c.Nombre)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text  = c.Nombre,
                Selected = c.Id == filtroCarreraId
            })
            .ToListAsync();

        // Contadores
        var totalAsig    = await _db.Coordinadorcarreras.CountAsync();
        var totalAct     = await _db.Coordinadorcarreras.CountAsync(cc => cc.Activo);
        var totalCoords  = await _db.Coordinadorcarreras
            .Where(cc => cc.Activo)
            .Select(cc => cc.Usuarioid)
            .Distinct()
            .CountAsync();
        var carrerasConCoord = await _db.Coordinadorcarreras
            .Where(cc => cc.Activo)
            .Select(cc => cc.Carreraid)
            .Distinct()
            .CountAsync();
        var totalCarreras = await _db.Carreras.CountAsync();
        var carrerasSinCoord = totalCarreras - carrerasConCoord;

        var modelo = new CoordinadoresListadoViewModel
        {
            Asignaciones          = asignaciones,
            IncluirInactivas      = incluirInactivas,
            BuscarUsuario         = buscarUsuario,
            FiltroCarreraId       = filtroCarreraId,
            Carreras              = carrerasFiltro,
            TotalAsignaciones     = totalAsig,
            TotalActivas          = totalAct,
            TotalCoordinadores    = totalCoords,
            CarrerasSinCoordinador = carrerasSinCoord
        };

        return View(modelo);
    }

    // -------------------------------------------------------------------------
    // CREATE (GET)
    // -------------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var modelo = new CoordinadorFormViewModel();
        await CargarSelectoresAsync(modelo);
        return View(modelo);
    }

    // -------------------------------------------------------------------------
    // CREATE (POST)
    // -------------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CoordinadorFormViewModel modelo)
    {
        if (!ModelState.IsValid)
        {
            await CargarSelectoresAsync(modelo);
            return View(modelo);
        }

        // Validar que el usuario efectivamente sea COORDINADOR
        var esCoord = await _db.Usuarios
            .AnyAsync(u => u.Id == modelo.UsuarioId
                        && u.Rolid == ROL_COORDINADOR_ID
                        && u.Activo == true);
        if (!esCoord)
        {
            ModelState.AddModelError(nameof(modelo.UsuarioId),
                "El usuario seleccionado no tiene rol COORDINADOR o está inactivo.");
            await CargarSelectoresAsync(modelo);
            return View(modelo);
        }

        // Validar carrera existente
        var existeCarrera = await _db.Carreras.AnyAsync(c => c.Id == modelo.CarreraId);
        if (!existeCarrera)
        {
            ModelState.AddModelError(nameof(modelo.CarreraId), "La carrera no existe.");
            await CargarSelectoresAsync(modelo);
            return View(modelo);
        }

        // ¿Ya existe una asignación (activa o inactiva) entre este usuario y esta carrera?
        var existente = await _db.Coordinadorcarreras
            .FirstOrDefaultAsync(cc => cc.Usuarioid == modelo.UsuarioId
                                    && cc.Carreraid == modelo.CarreraId);

        if (existente != null)
        {
            if (existente.Activo)
            {
                ModelState.AddModelError(string.Empty,
                    "Este usuario ya coordina esta carrera.");
                await CargarSelectoresAsync(modelo);
                return View(modelo);
            }
            else
            {
                // Reactivar la asignación existente en lugar de crear nueva
                existente.Activo = true;
                existente.Fechaasignacion = DateTime.Now;
            }
        }
        else
        {
            _db.Coordinadorcarreras.Add(new Coordinadorcarrera
            {
                Usuarioid       = modelo.UsuarioId,
                Carreraid       = modelo.CarreraId,
                Fechaasignacion = DateTime.Now,
                Activo          = true
            });
        }

        await _db.SaveChangesAsync();

        // Invalidar la sesión del usuario afectado para que recargue sus carreras
        await _sesiones.InvalidarPorRolAsync(ROL_COORDINADOR_ID);

        TempData["Ok"] = "Asignación creada. El coordinador deberá volver a iniciar sesión para acceder a la nueva carrera.";
        return RedirectToAction(nameof(Index));
    }

    // -------------------------------------------------------------------------
    // TOGGLE (activar/desactivar asignación)
    // -------------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActivo(int id)
    {
        var cc = await _db.Coordinadorcarreras.FindAsync(id);
        if (cc is null) return NotFound();

        cc.Activo = !cc.Activo;
        await _db.SaveChangesAsync();
        await _sesiones.InvalidarPorRolAsync(ROL_COORDINADOR_ID);

        TempData["Ok"] = cc.Activo
            ? "Asignación reactivada."
            : "Asignación desactivada. El coordinador ya no verá los datos de esa carrera.";

        return RedirectToAction(nameof(Index));
    }

    // -------------------------------------------------------------------------
    // Helpers
    // -------------------------------------------------------------------------
    private async Task CargarSelectoresAsync(CoordinadorFormViewModel modelo)
    {
        // Usuarios con rol COORDINADOR y activos
        modelo.Usuarios = await _db.Usuarios
            .Where(u => u.Rolid == ROL_COORDINADOR_ID && u.Activo == true)
            .OrderBy(u => u.Usuario1)
            .Select(u => new SelectListItem
            {
                Value = u.Id.ToString(),
                Text  = u.Usuario1 + (u.Correo != null ? " · " + u.Correo : ""),
                Selected = u.Id == modelo.UsuarioId
            })
            .ToListAsync();

        modelo.Carreras = await _db.Carreras
            .OrderBy(c => c.Nombre)
            .Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text  = (c.Clave ?? "") + " · " + c.Nombre,
                Selected = c.Id == modelo.CarreraId
            })
            .ToListAsync();
    }
}
