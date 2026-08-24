using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Services;

public class SesionesService : ISesionesService
{
    private readonly SistemaEscolarContext _db;
    private readonly ILogger<SesionesService> _log;

    public SesionesService(SistemaEscolarContext db, ILogger<SesionesService> log)
    {
        _db = db;
        _log = log;
    }

    /// <summary>
    /// Invalida las sesiones de TODOS los usuarios activos.
    /// Usar cuando el cambio afecta transversalmente (activar/desactivar módulos).
    /// </summary>
    public async Task InvalidarTodasAsync()
    {
        var usuarios = await _db.Usuarios
                                .Where(u => u.Activo == true)
                                .ToListAsync();

        foreach (var u in usuarios)
            u.Securitystamp = Guid.NewGuid().ToString("N");

        await _db.SaveChangesAsync();
        _log.LogInformation("Sesiones invalidadas para {N} usuarios.", usuarios.Count);
    }

    /// <summary>
    /// Invalida solo las sesiones de los usuarios que tienen cierto rol.
    /// Usar cuando el cambio afecta solo a ese rol.
    /// </summary>
    public async Task InvalidarPorRolAsync(int rolId)
    {
        var usuarios = await _db.Usuarios
                                .Where(u => u.Rolid == rolId && u.Activo == true)
                                .ToListAsync();

        foreach (var u in usuarios)
            u.Securitystamp = Guid.NewGuid().ToString("N");

        await _db.SaveChangesAsync();
        _log.LogInformation("Sesiones invalidadas para {N} usuarios del rol {RolId}.",
            usuarios.Count, rolId);
    }
}