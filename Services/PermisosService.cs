using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Services;

public class PermisosService : IPermisosService
{
    private readonly SistemaEscolarContext _db;
    private readonly ILogger<PermisosService> _log;

    /// <summary>
    /// ID del rol ADMIN. Se protege por código: siempre tiene TODOS los permisos,
    /// sin importar lo que diga la tabla rolesmodulos.
    /// </summary>
    public const int ROL_ADMIN_ID = 1;

    public PermisosService(SistemaEscolarContext db, ILogger<PermisosService> log)
    {
        _db = db;
        _log = log;
    }

    // ---------------------------------------------------------------------
    // ObtenerPermisosDeRolAsync
    // ---------------------------------------------------------------------
    public async Task<List<PermisoModulo>> ObtenerPermisosDeRolAsync(int rolId)
    {
        var modulos = await _db.Modulos
            .AsNoTracking()
            .Where(m => m.Activo)
            .OrderBy(m => m.Orden)
            .Select(m => new
            {
                Modulo = m,
                Permiso = _db.Rolemodulos
                             .FirstOrDefault(rm => rm.Moduloid == m.Id && rm.Rolid == rolId)
            })
            .ToListAsync();

        bool esAdmin = rolId == ROL_ADMIN_ID;

        return modulos.Select(x => new PermisoModulo
        {
            ModuloId = x.Modulo.Id,
            NombreModulo = x.Modulo.Nombre,
            Controlador = x.Modulo.Controlador,
            Categoria = x.Modulo.Categoria,
            PuedeVer = esAdmin || (x.Permiso?.Puedever ?? false),
            PuedeCrear = esAdmin || (x.Permiso?.Puedecrear ?? false),
            PuedeEditar = esAdmin || (x.Permiso?.Puedeeditar ?? false),
            PuedeEliminar = esAdmin || (x.Permiso?.Puedeeliminar ?? false)
        }).ToList();
    }

    // ---------------------------------------------------------------------
    // ObtenerModuloIdsVisiblesAsync
    // ---------------------------------------------------------------------
    public async Task<List<int>> ObtenerModuloIdsVisiblesAsync(int rolId)
    {
        // ADMIN ve todos los módulos activos, sin importar rolesmodulos.
        if (rolId == ROL_ADMIN_ID)
        {
            return await _db.Modulos
                            .AsNoTracking()
                            .Where(m => m.Activo)
                            .Select(m => m.Id)
                            .ToListAsync();
        }

        return await _db.Rolemodulos
                        .AsNoTracking()
                        .Where(rm => rm.Rolid == rolId && rm.Puedever && rm.Modulo.Activo)
                        .Select(rm => rm.Moduloid)
                        .ToListAsync();
    }

    // ---------------------------------------------------------------------
    // GuardarPermisosDeRolAsync
    // ---------------------------------------------------------------------
    public async Task GuardarPermisosDeRolAsync(int rolId, List<PermisoModulo> permisos)
    {
        if (rolId == ROL_ADMIN_ID)
        {
            _log.LogWarning("Intento de modificar permisos del rol ADMIN. Ignorado.");
            return;
        }

        var existentes = await _db.Rolemodulos
                                  .Where(rm => rm.Rolid == rolId)
                                  .ToDictionaryAsync(rm => rm.Moduloid);

        foreach (var p in permisos)
        {
            if (existentes.TryGetValue(p.ModuloId, out var actual))
            {
                actual.Puedever = p.PuedeVer;
                actual.Puedecrear = p.PuedeCrear;
                actual.Puedeeditar = p.PuedeEditar;
                actual.Puedeeliminar = p.PuedeEliminar;
                actual.Fechamodificacion = DateTime.Now;
            }
            else
            {
                _db.Rolemodulos.Add(new Rolemodulo
                {
                    Rolid = rolId,
                    Moduloid = p.ModuloId,
                    Puedever = p.PuedeVer,
                    Puedecrear = p.PuedeCrear,
                    Puedeeditar = p.PuedeEditar,
                    Puedeeliminar = p.PuedeEliminar,
                    Fechamodificacion = DateTime.Now
                });
            }
        }

        // INVALIDAR SESIONES de todos los usuarios con este rol
        var usuariosConEsteRol = await _db.Usuarios
                                          .Where(u => u.Rolid == rolId)
                                          .ToListAsync();

        foreach (var u in usuariosConEsteRol)
            u.Securitystamp = Guid.NewGuid().ToString("N");

        await _db.SaveChangesAsync();

        _log.LogInformation(
            "Permisos guardados para rol {RolId}. {Cantidad} usuarios invalidados.",
            rolId, usuariosConEsteRol.Count);
    }

    // ---------------------------------------------------------------------
    // PuedeAccederAsync (usado por el filtro global)
    // ---------------------------------------------------------------------
    public async Task<bool> PuedeAccederAsync(int rolId, string controlador, TipoAccion accion)
    {
        if (rolId == ROL_ADMIN_ID) return true;

        var permiso = await _db.Rolemodulos
            .AsNoTracking()
            .Where(rm => rm.Rolid == rolId
                      && rm.Modulo.Controlador == controlador
                      && rm.Modulo.Activo)
            .Select(rm => new
            {
                rm.Puedever,
                rm.Puedecrear,
                rm.Puedeeditar,
                rm.Puedeeliminar
            })
            .FirstOrDefaultAsync();

        if (permiso is null) return false;

        return accion switch
        {
            TipoAccion.Ver => permiso.Puedever,
            TipoAccion.Crear => permiso.Puedecrear,
            TipoAccion.Editar => permiso.Puedeeditar,
            TipoAccion.Eliminar => permiso.Puedeeliminar,
            _ => false
        };
    }
}