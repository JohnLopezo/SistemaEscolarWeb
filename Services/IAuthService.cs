using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Services;

public interface IAuthService
{
    /// <summary>
    /// Intenta autenticar al usuario contra la BD. Aplica política de bloqueo
    /// por intentos fallidos. Registra la acción en bitacoraaccesos.
    /// </summary>
    Task<AuthResult> AutenticarAsync(string usuario, string password, string? ip);

    /// <summary>
    /// Cambia la contraseña del usuario. Requiere confirmar la contraseña actual.
    /// Devuelve false si la actual es incorrecta.
    /// </summary>
    Task<bool> CambiarPasswordAsync(int usuarioId, string passwordActual, string passwordNueva);

    /// <summary>Registra un evento en la bitácora de accesos.</summary>
    Task RegistrarAccesoAsync(int usuarioId, string accion, string? ip);
}

/// <summary>Resultado de un intento de autenticación.</summary>
public class AuthResult
{
    public bool Exito { get; set; }
    public Usuario? Usuario { get; set; }
    public string? Mensaje { get; set; }
    public bool DebeCambiarPassword { get; set; }
    public bool EstaBloqueado { get; set; }
    public DateTime? BloqueadoHasta { get; set; }
}
