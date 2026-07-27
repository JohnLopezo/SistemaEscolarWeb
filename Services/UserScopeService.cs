using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;

namespace SistemaEscolarWeb.Services;

public class UserScopeService : IUserScopeService
{
    private readonly SistemaEscolarContext _db;

    public UserScopeService(SistemaEscolarContext db)
    {
        _db = db;
    }

    public async Task<List<int>> ObtenerCarreraIdsCoordinadasAsync(int usuarioId)
    {
        return await _db.Coordinadorcarreras
            .AsNoTracking()
            .Where(cc => cc.Usuarioid == usuarioId && cc.Activo)
            .Select(cc => cc.Carreraid)
            .ToListAsync();
    }
}