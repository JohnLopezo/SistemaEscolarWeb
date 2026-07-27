using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Helpers;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Services;

public class AuthService : IAuthService
{
    private readonly SistemaEscolarContext _db;
    private readonly ILogger<AuthService> _log;

    // Política de bloqueo
    private const int MaxIntentos = 5;
    private static readonly TimeSpan DuracionBloqueo = TimeSpan.FromMinutes(15);

    public AuthService(SistemaEscolarContext db, ILogger<AuthService> log)
    {
        _db = db;
        _log = log;
    }

    // ---------------------------------------------------------------------
    // AUTENTICACIÓN
    // ---------------------------------------------------------------------
    public async Task<AuthResult> AutenticarAsync(string usuario, string password, string? ip)
    {
        // Nota: la entidad tiene la propiedad Usuario1 porque EF renombra el
        // campo cuando choca con el nombre de la clase. Es intencional.
        var user = await _db.Usuarios
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Usuario1 == usuario);

        // Respuesta genérica para no revelar si el usuario existe (enumeration attack)
        if (user is null)
        {
            _log.LogWarning("Login fallido (usuario inexistente): {Usuario} desde {Ip}", usuario, ip);
            return new AuthResult { Exito = false, Mensaje = "Usuario o contraseña incorrectos." };
        }

        if (user.Activo != true)
        {
            _log.LogWarning("Login fallido (cuenta inactiva): {Usuario}", usuario);
            return new AuthResult
            {
                Exito = false,
                Mensaje = "La cuenta está inactiva. Contacte al administrador."
            };
        }

        // Verificar bloqueo temporal vigente
        if (user.Bloqueadohasta.HasValue && user.Bloqueadohasta.Value > DateTime.Now)
        {
            var minutos = (int)Math.Ceiling((user.Bloqueadohasta.Value - DateTime.Now).TotalMinutes);
            return new AuthResult
            {
                Exito = false,
                EstaBloqueado = true,
                BloqueadoHasta = user.Bloqueadohasta,
                Mensaje = $"Cuenta bloqueada temporalmente. Intente de nuevo en {minutos} minuto(s)."
            };
        }

        // Validar la contraseña
        if (!PasswordHasher.Verify(password, user.Passwordhash))
        {
            user.Intentosfallidos += 1;

            if (user.Intentosfallidos >= MaxIntentos)
            {
                user.Bloqueadohasta = DateTime.Now.Add(DuracionBloqueo);
                _log.LogWarning("Usuario BLOQUEADO por intentos fallidos: {Usuario}", usuario);
            }

            await _db.SaveChangesAsync();
            await RegistrarAccesoAsync(user.Id, "LOGIN FALLIDO", ip);

            return new AuthResult
            {
                Exito = false,
                Mensaje = user.Intentosfallidos >= MaxIntentos
                    ? "Cuenta bloqueada por 15 minutos debido a múltiples intentos fallidos."
                    : $"Usuario o contraseña incorrectos. Intento {user.Intentosfallidos} de {MaxIntentos}."
            };
        }

        // ÉXITO: reinicia contadores y actualiza último acceso
        user.Intentosfallidos = 0;
        user.Bloqueadohasta = null;
        user.Fechaultimoacceso = DateTime.Now;

        // Rehash automático si el work factor quedó desactualizado
        if (PasswordHasher.NecesitaRehash(user.Passwordhash))
            user.Passwordhash = PasswordHasher.Hash(password);

        await _db.SaveChangesAsync();
        await RegistrarAccesoAsync(user.Id, "LOGIN EXITOSO", ip);

        return new AuthResult
        {
            Exito = true,
            Usuario = user,
            DebeCambiarPassword = user.Debecambiarpassword
        };
    }

    // ---------------------------------------------------------------------
    // CAMBIO DE CONTRASEÑA
    // ---------------------------------------------------------------------
    public async Task<bool> CambiarPasswordAsync(int usuarioId, string passwordActual, string passwordNueva)
    {
        var user = await _db.Usuarios.FindAsync(usuarioId);
        if (user is null) return false;

        if (!PasswordHasher.Verify(passwordActual, user.Passwordhash))
            return false;

        user.Passwordhash = PasswordHasher.Hash(passwordNueva);
        user.Debecambiarpassword = false;
        await _db.SaveChangesAsync();
        await RegistrarAccesoAsync(user.Id, "CAMBIO DE CONTRASEÑA", null);
        return true;
    }

    // ---------------------------------------------------------------------
    // BITÁCORA
    // ---------------------------------------------------------------------
    public async Task RegistrarAccesoAsync(int usuarioId, string accion, string? ip)
    {
        try
        {
            _db.Bitacoraaccesos.Add(new Bitacoraacceso
            {
                Usuarioid = usuarioId,
                Fechaacceso = DateTime.Now,
                Ip = string.IsNullOrWhiteSpace(ip) ? null : ip.Length > 50 ? ip[..50] : ip,
                Accion = accion.Length > 200 ? accion[..200] : accion
            });
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            // Un fallo de bitácora NO debe tumbar el login. Solo lo registramos.
            _log.LogError(ex, "Error al registrar bitácora de acceso.");
        }
    }
}
