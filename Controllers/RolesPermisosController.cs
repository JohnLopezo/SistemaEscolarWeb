using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;
using SistemaEscolarWeb.Services;
using SistemaEscolarWeb.ViewModels;

namespace SistemaEscolarWeb.Controllers;

/// <summary>
/// Administración de la matriz Rol × Módulo (permisos).
/// Solo ADMIN debería tener acceso al módulo "RolesPermisos".
/// </summary>
public class RolesPermisosController : Controller
{
    private readonly SistemaEscolarContext _db;
    private readonly IPermisosService _permisos;
    private readonly ILogger<RolesPermisosController> _log;

    public RolesPermisosController(
        SistemaEscolarContext db,
        IPermisosService permisos,
        ILogger<RolesPermisosController> log)
    {
        _db = db;
        _permisos = permisos;
        _log = log;
    }

    // -------------------------------------------------------------------------
    // INDEX: cards de roles
    // -------------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var totalModulosActivos = await _db.Modulos.CountAsync(m => m.Activo);

        var roles = await _db.Roles
            .OrderBy(r => r.Id)
            .Select(r => new RolTarjeta
            {
                Id            = r.Id,
                Nombre        = r.Nombre,
                Descripcion   = r.Descripcion,
                TotalUsuarios = _db.Usuarios.Count(u => u.Rolid == r.Id && u.Activo == true),
                TotalModulosPermitidos = _db.Rolemodulos
                                            .Count(rm => rm.Rolid == r.Id
                                                      && rm.Puedever
                                                      && rm.Modulo.Activo)
            })
            .AsNoTracking()
            .ToListAsync();

        // Rellenar TotalModulosActivos en cada tarjeta
        foreach (var r in roles)
            r.TotalModulosActivos = totalModulosActivos;

        return View(new RolesListadoViewModel { Roles = roles });
    }

    // -------------------------------------------------------------------------
    // EDITAR (GET): matriz de permisos del rol
    // -------------------------------------------------------------------------
    [HttpGet]
    public async Task<IActionResult> Editar(int id)
    {
        var rol = await _db.Roles.FindAsync(id);
        if (rol is null) return NotFound();

        var esProtegido = id == PermisosService.ROL_ADMIN_ID;

        // Traer permisos del rol (ya con lógica ADMIN bypass)
        var permisos = await _permisos.ObtenerPermisosDeRolAsync(id);

        // Agrupar por categoría
        var categorias = permisos
            .GroupBy(p => p.Categoria ?? "Otros")
            .Select(g => new GrupoCategoriaPermiso
            {
                Nombre = g.Key,
                Permisos = g.Select(p => new PermisoRow
                {
                    ModuloId      = p.ModuloId,
                    NombreModulo  = p.NombreModulo,
                    Controlador   = p.Controlador,
                    Icono         = null,  // se calcula abajo
                    PuedeVer      = p.PuedeVer,
                    PuedeCrear    = p.PuedeCrear,
                    PuedeEditar   = p.PuedeEditar,
                    PuedeEliminar = p.PuedeEliminar
                }).ToList()
            })
            .ToList();

        // Enriquecer con ícono de la tabla modulos
        var iconos = await _db.Modulos
            .AsNoTracking()
            .Select(m => new { m.Id, m.Icono })
            .ToDictionaryAsync(m => m.Id, m => m.Icono);

        foreach (var cat in categorias)
            foreach (var p in cat.Permisos)
                if (iconos.TryGetValue(p.ModuloId, out var ic))
                    p.Icono = ic;

        var modelo = new MatrizPermisosViewModel
        {
            RolId          = rol.Id,
            RolNombre      = rol.Nombre,
            RolDescripcion = rol.Descripcion,
            EsProtegido    = esProtegido,
            Categorias     = categorias
        };

        return View(modelo);
    }

    // -------------------------------------------------------------------------
    // EDITAR (POST): guardar la matriz
    // -------------------------------------------------------------------------
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Editar(GuardarMatrizPayload payload)
    {
        if (payload.RolId == PermisosService.ROL_ADMIN_ID)
        {
            TempData["Error"] = "Los permisos del rol ADMIN no se pueden modificar.";
            return RedirectToAction(nameof(Editar), new { id = payload.RolId });
        }

        // Auto-implicación: si tiene Crear/Editar/Eliminar sin Ver, forzar Ver
        foreach (var p in payload.Permisos)
        {
            if (p.PuedeCrear || p.PuedeEditar || p.PuedeEliminar)
                p.PuedeVer = true;
        }

        // Adaptar al DTO del servicio
        var permisosParaGuardar = payload.Permisos.Select(p => new PermisoModulo
        {
            ModuloId      = p.ModuloId,
            PuedeVer      = p.PuedeVer,
            PuedeCrear    = p.PuedeCrear,
            PuedeEditar   = p.PuedeEditar,
            PuedeEliminar = p.PuedeEliminar
        }).ToList();

        await _permisos.GuardarPermisosDeRolAsync(payload.RolId, permisosParaGuardar);

        var rol = await _db.Roles.FindAsync(payload.RolId);
        TempData["Ok"] = $"Permisos del rol '{rol?.Nombre}' actualizados. Los usuarios afectados deberán volver a iniciar sesión.";
        return RedirectToAction(nameof(Editar), new { id = payload.RolId });
    }
}
