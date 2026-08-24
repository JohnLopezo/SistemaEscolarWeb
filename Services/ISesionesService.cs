namespace SistemaEscolarWeb.Services;

/// <summary>
/// Servicio auxiliar para invalidar las sesiones activas de todos los usuarios.
/// Se usa cuando un cambio afecta transversalmente al sistema (por ejemplo,
/// desactivar un módulo, o modificar la lista de controladores registrados).
///
/// Al llamar InvalidarTodasAsync(), todos los usuarios recibirán logout
/// automático en su próximo request, forzándolos a re-loguear y así
/// recargar sus claims con la nueva configuración.
/// </summary>
public interface ISesionesService
{
    Task InvalidarTodasAsync();
    Task InvalidarPorRolAsync(int rolId);
}