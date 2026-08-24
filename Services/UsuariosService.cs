using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Helpers;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Services;

public class UsuariosService : IUsuariosService
{
    private readonly SistemaEscolarContext _db;
    private readonly ISesionesService _sesiones;
    private readonly ILogger<UsuariosService> _log;

    // ID del rol ADMIN (definido en el sistema)
    private const int ROL_ADMIN_ID = 1;

    public UsuariosService(
        SistemaEscolarContext db,
        ISesionesService sesiones,
        ILogger<UsuariosService> log)
    {
        _db = db;
        _sesiones = sesiones;
        _log = log;
    }

    // ---------------------------------------------------------------------
    // VALIDACIONES DE UNICIDAD
    // ---------------------------------------------------------------------
    public async Task<bool> ExisteUsuarioAsync(string usuario, int? excluirId = null)
    {
        return await _db.Usuarios
            .AnyAsync(u => u.Usuario1 == usuario
                        && (excluirId == null || u.Id != excluirId.Value));
    }

    public async Task<bool> ExisteCorreoAsync(string correo, int? excluirId = null)
    {
        return await _db.Usuarios
            .AnyAsync(u => u.Correo == correo
                        && (excluirId == null || u.Id != excluirId.Value));
    }

    // ---------------------------------------------------------------------
    // CREAR
    // ---------------------------------------------------------------------
    public async Task<Usuario> CrearAsync(
        string usuario, string correo, int rolId,
        bool activo, string passwordEnClaro)
    {
        var nuevo = new Usuario
        {
            Usuario1              = usuario.Trim(),
            Correo                = correo.Trim(),
            Rolid                 = rolId,
            Activo                = activo,
            Fechacreacion         = DateTime.Now,
            Passwordhash          = PasswordHasher.Hash(passwordEnClaro),
            Debecambiarpassword   = true,   // debe cambiar en su primer login
            Intentosfallidos      = 0,
            Securitystamp         = Guid.NewGuid().ToString("N")
        };

        _db.Usuarios.Add(nuevo);
        await _db.SaveChangesAsync();

        _log.LogInformation("Usuario creado: {Usuario} (id={Id}, rol={RolId})",
            nuevo.Usuario1, nuevo.Id, rolId);

        return nuevo;
    }

    // ---------------------------------------------------------------------
    // ACTUALIZAR
    // ---------------------------------------------------------------------
    public async Task ActualizarAsync(int id, string correo, int rolId, bool activo)
    {
        var u = await _db.Usuarios.FindAsync(id)
                ?? throw new InvalidOperationException("Usuario no encontrado.");

        var cambioRol = u.Rolid != rolId;

        u.Correo = correo.Trim();
        u.Rolid  = rolId;
        u.Activo = activo;

        // Si cambia el rol, invalidar sesión para forzar recarga de permisos
        if (cambioRol)
            u.Securitystamp = Guid.NewGuid().ToString("N");

        await _db.SaveChangesAsync();

        _log.LogInformation("Usuario actualizado: {Id}. Cambio de rol: {Cambio}", id, cambioRol);
    }

    // ---------------------------------------------------------------------
    // PROTECCIÓN: contar admins activos
    // ---------------------------------------------------------------------
    public async Task<int> ContarAdminsActivosAsync()
    {
        return await _db.Usuarios
            .CountAsync(u => u.Rolid == ROL_ADMIN_ID && u.Activo == true);
    }

    // ---------------------------------------------------------------------
    // RESETEAR CONTRASEÑA
    // ---------------------------------------------------------------------
    public async Task ResetearPasswordAsync(int id, string passwordNueva)
    {
        var u = await _db.Usuarios.FindAsync(id)
                ?? throw new InvalidOperationException("Usuario no encontrado.");

        u.Passwordhash        = PasswordHasher.Hash(passwordNueva);
        u.Debecambiarpassword = true;
        u.Intentosfallidos    = 0;
        u.Bloqueadohasta      = null;
        u.Securitystamp       = Guid.NewGuid().ToString("N");  // invalida sesión actual

        await _db.SaveChangesAsync();

        // Bitácora
        _db.Bitacoraaccesos.Add(new Bitacoraacceso
        {
            Usuarioid   = id,
            Fechaacceso = DateTime.Now,
            Accion      = "PASSWORD RESETEADO POR ADMIN"
        });
        await _db.SaveChangesAsync();

        _log.LogInformation("Password reseteado para usuario {Id} por ADMIN.", id);
    }

    // ---------------------------------------------------------------------
    // DESBLOQUEAR
    // ---------------------------------------------------------------------
    public async Task DesbloquearAsync(int id)
    {
        var u = await _db.Usuarios.FindAsync(id)
                ?? throw new InvalidOperationException("Usuario no encontrado.");

        u.Intentosfallidos = 0;
        u.Bloqueadohasta   = null;

        await _db.SaveChangesAsync();

        _db.Bitacoraaccesos.Add(new Bitacoraacceso
        {
            Usuarioid   = id,
            Fechaacceso = DateTime.Now,
            Accion      = "CUENTA DESBLOQUEADA POR ADMIN"
        });
        await _db.SaveChangesAsync();

        _log.LogInformation("Cuenta desbloqueada para usuario {Id}.", id);
    }

    // ---------------------------------------------------------------------
    // FORZAR CAMBIO DE PASSWORD
    // ---------------------------------------------------------------------
    public async Task ForzarCambioPasswordAsync(int id)
    {
        var u = await _db.Usuarios.FindAsync(id)
                ?? throw new InvalidOperationException("Usuario no encontrado.");

        u.Debecambiarpassword = true;
        u.Securitystamp       = Guid.NewGuid().ToString("N");

        await _db.SaveChangesAsync();

        _log.LogInformation("Cambio de password forzado para usuario {Id}.", id);
    }

    // ---------------------------------------------------------------------
    // BITÁCORA
    // ---------------------------------------------------------------------
    public async Task<List<Bitacoraacceso>> ObtenerBitacoraAsync(int usuarioId, int max = 50)
    {
        return await _db.Bitacoraaccesos
            .AsNoTracking()
            .Where(b => b.Usuarioid == usuarioId)
            .OrderByDescending(b => b.Fechaacceso)
            .Take(max)
            .ToListAsync();
    }
}
