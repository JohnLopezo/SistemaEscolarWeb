using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Services;

/// <summary>
/// Gestiona los permisos rol × módulo.
/// Se usa al hacer login (para armar los claims) y al modificar la matriz de
/// permisos desde la UI de administración.
/// </summary>
public interface IPermisosService
{
    /// <summary>
    /// Obtiene los permisos vigentes para un rol.
    /// Solo devuelve módulos activos.
    /// </summary>
    Task<List<PermisoModulo>> ObtenerPermisosDeRolAsync(int rolId);

    /// <summary>
    /// Devuelve solo los IDs de módulos que el rol puede VER.
    /// Se guarda como claim "Modulos" en la cookie.
    /// </summary>
    Task<List<int>> ObtenerModuloIdsVisiblesAsync(int rolId);

    /// <summary>
    /// Actualiza en masa la matriz de permisos de un rol.
    /// Invalida las sesiones activas de todos los usuarios con ese rol
    /// (por medio de un cambio en el securitystamp).
    /// </summary>
    Task GuardarPermisosDeRolAsync(int rolId, List<PermisoModulo> permisos);

    /// <summary>
    /// Verifica si un rol puede ejecutar una acción específica sobre un controlador.
    /// Se usa en el filtro global de autorización dinámica.
    /// </summary>
    Task<bool> PuedeAccederAsync(int rolId, string controlador, TipoAccion accion);
}

/// <summary>Vista de un permiso rol × módulo para envío/recepción entre UI y servicio.</summary>
public class PermisoModulo
{
    public int ModuloId { get; set; }
    public string NombreModulo { get; set; } = "";
    public string Controlador { get; set; } = "";
    public string? Categoria { get; set; }
    public bool PuedeVer { get; set; }
    public bool PuedeCrear { get; set; }
    public bool PuedeEditar { get; set; }
    public bool PuedeEliminar { get; set; }
}

/// <summary>Tipo de acción que se está intentando ejecutar.</summary>
public enum TipoAccion
{
    Ver,
    Crear,
    Editar,
    Eliminar
}
