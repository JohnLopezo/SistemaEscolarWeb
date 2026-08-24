using SistemaEscolarWeb.Models;
using SistemaEscolarWeb.Services;

namespace SistemaEscolarWeb.ViewModels;

// -----------------------------------------------------------------------------
// Vista 1: Listado de roles (selector)
// -----------------------------------------------------------------------------
public class RolesListadoViewModel
{
    public List<RolTarjeta> Roles { get; set; } = new();
}

public class RolTarjeta
{
    public int Id { get; set; }
    public string Nombre { get; set; } = "";
    public string? Descripcion { get; set; }
    public int TotalUsuarios { get; set; }
    public int TotalModulosPermitidos { get; set; }
    public int TotalModulosActivos { get; set; }
    public bool EsProtegido => Id == PermisosService.ROL_ADMIN_ID;
}

// -----------------------------------------------------------------------------
// Vista 2: Matriz de permisos de un rol
// -----------------------------------------------------------------------------
public class MatrizPermisosViewModel
{
    public int RolId { get; set; }
    public string RolNombre { get; set; } = "";
    public string? RolDescripcion { get; set; }
    public bool EsProtegido { get; set; }

    /// <summary>Permisos agrupados por categoría (para render limpio).</summary>
    public List<GrupoCategoriaPermiso> Categorias { get; set; } = new();
}

public class GrupoCategoriaPermiso
{
    public string Nombre { get; set; } = "";
    public List<PermisoRow> Permisos { get; set; } = new();
}

public class PermisoRow
{
    public int ModuloId { get; set; }
    public string NombreModulo { get; set; } = "";
    public string? Icono { get; set; }
    public string Controlador { get; set; } = "";
    public bool PuedeVer { get; set; }
    public bool PuedeCrear { get; set; }
    public bool PuedeEditar { get; set; }
    public bool PuedeEliminar { get; set; }
}

// -----------------------------------------------------------------------------
// Payload de POST (guardar cambios)
// -----------------------------------------------------------------------------
public class GuardarMatrizPayload
{
    public int RolId { get; set; }
    public List<PermisoRow> Permisos { get; set; } = new();
}
