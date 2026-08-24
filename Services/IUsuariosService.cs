using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Services;

public interface IUsuariosService
{
    /// <summary>Verifica si un nombre de usuario ya existe (opcionalmente excluyendo un ID).</summary>
    Task<bool> ExisteUsuarioAsync(string usuario, int? excluirId = null);

    /// <summary>Verifica si un correo ya está registrado (opcionalmente excluyendo un ID).</summary>
    Task<bool> ExisteCorreoAsync(string correo, int? excluirId = null);

    /// <summary>Crea un nuevo usuario con la contraseña hasheada.</summary>
    Task<Usuario> CrearAsync(string usuario, string correo, int rolId,
                             bool activo, string passwordEnClaro);

    /// <summary>Actualiza datos básicos (correo, rol, activo). No cambia contraseña.</summary>
    Task ActualizarAsync(int id, string correo, int rolId, bool activo);

    /// <summary>
    /// Cuenta cuántos administradores activos hay (sirve para protección de no dejar
    /// el sistema sin admin).
    /// </summary>
    Task<int> ContarAdminsActivosAsync();

    /// <summary>Resetea la contraseña de un usuario y marca "debe cambiar".</summary>
    Task ResetearPasswordAsync(int id, string passwordNueva);

    /// <summary>Desbloquea una cuenta bloqueada por intentos fallidos.</summary>
    Task DesbloquearAsync(int id);

    /// <summary>Fuerza al usuario a cambiar contraseña en su próximo login.</summary>
    Task ForzarCambioPasswordAsync(int id);

    /// <summary>Obtiene la bitácora de un usuario (últimos N registros).</summary>
    Task<List<Bitacoraacceso>> ObtenerBitacoraAsync(int usuarioId, int max = 50);
}
