using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Services;

// =============================================================================
// Módulo 1 · Seguridad Base — ACTUALIZADO en Módulo 2
// El AuthResult ahora incluye:
//   - Los IDs de módulos que el usuario puede ver (para claim "Modulos").
//   - Los IDs de carreras que coordina (para claim "Carreras", solo COORDINADOR).
//   - El securitystamp para invalidación de sesión en tiempo real.
// =============================================================================
public interface IAuthService
{
    Task<AuthResult> AutenticarAsync(string usuario, string password, string? ip);

    Task<bool> CambiarPasswordAsync(int usuarioId, string passwordActual, string passwordNueva);

    Task RegistrarAccesoAsync(int usuarioId, string accion, string? ip);
}

public class AuthResult
{
    public bool Exito { get; set; }
    public Usuario? Usuario { get; set; }
    public string? Mensaje { get; set; }
    public bool DebeCambiarPassword { get; set; }
    public bool EstaBloqueado { get; set; }
    public DateTime? BloqueadoHasta { get; set; }

    // ------------ [MÓDULO 2] Datos de autorización dinámica ------------
    /// <summary>IDs de módulos que el usuario puede ver (van al claim "Modulos").</summary>
    public List<int> ModuloIds { get; set; } = new();

    /// <summary>IDs de carreras que coordina (solo para COORDINADOR, claim "Carreras").</summary>
    public List<int> CarreraIds { get; set; } = new();

    /// <summary>Sello de seguridad para detectar cambios de permisos en vivo.</summary>
    public string? SecurityStamp { get; set; }
}
