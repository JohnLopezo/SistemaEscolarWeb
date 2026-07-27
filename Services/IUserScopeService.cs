namespace SistemaEscolarWeb.Services;

/// <summary>
/// Determina el "alcance" (scope) de datos que puede ver un usuario.
/// En esta fase inicial, esto solo aplica al rol COORDINADOR y se traduce
/// en la lista de carreras que tiene asignadas.
///
/// En módulos futuros se puede ampliar para incluir "campus", "sede",
/// "departamento", etc.
/// </summary>
public interface IUserScopeService
{
    /// <summary>
    /// Devuelve los IDs de carreras a las que el usuario está asignado como
    /// coordinador (solo activas). Si el usuario no tiene asignaciones,
    /// devuelve lista vacía.
    /// </summary>
    Task<List<int>> ObtenerCarreraIdsCoordinadasAsync(int usuarioId);
}
