using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using SistemaEscolarWeb.Models;
using SistemaEscolarWeb.Services;

namespace SistemaEscolarWeb.Filters;

/// <summary>
/// Filtro de autorización que se ejecuta en cada request.
/// Combina dos verificaciones:
///
///   1) SecurityStamp: si el stamp de la cookie no coincide con el de BD,
///      significa que los permisos del usuario cambiaron (o su contraseña),
///      así que se fuerza logout inmediato.
///
///   2) Permiso de módulo: consulta el claim "Modulos" contra el nombre del
///      controlador que se está pidiendo. Si no está autorizado, redirige a
///      AccessDenied.
///
/// El ADMIN se salta la verificación de módulo por bypass.
///
/// Este filtro se aplica GLOBALMENTE desde Program.cs.
/// </summary>
public class AutorizacionDinamicaFilter : IAsyncAuthorizationFilter
{
    private readonly SistemaEscolarContext _db;
    private readonly ILogger<AutorizacionDinamicaFilter> _log;

    // Controladores que están permitidos para cualquier usuario autenticado
    // sin importar si tienen o no permiso de módulo. Son "públicos internos".
    private static readonly HashSet<string> ControladoresLibres = new(StringComparer.OrdinalIgnoreCase)
    {
        "Home",     // pantalla de bienvenida — todos los roles la ven
        "Cuenta"    // login, logout, cambiar contraseña, access denied
    };

    public AutorizacionDinamicaFilter(
        SistemaEscolarContext db,
        ILogger<AutorizacionDinamicaFilter> log)
    {
        _db = db;
        _log = log;
    }

    public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {
        var user = context.HttpContext.User;

        // Si no está autenticado, este filtro no aplica.
        // El filtro de [Authorize] global (definido en Program.cs) se encargará
        // de redirigir al Login.
        if (user.Identity?.IsAuthenticated != true) return;

        // Obtener info del request
        var controlador = context.RouteData.Values["controller"]?.ToString() ?? "";

        // Los controladores "libres" no requieren check de módulo
        if (ControladoresLibres.Contains(controlador)) return;

        // Obtener el ID del usuario del claim
        var idClaim = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(idClaim, out var usuarioId))
        {
            // Claim corrupto → forzar logout
            await ForzarLogout(context, "Sesión inválida.");
            return;
        }

        // ---------- Verificación 1: SecurityStamp ----------
        var stampCookie = user.FindFirstValue("SecurityStamp");
        var stampBd = await _db.Usuarios
                                .Where(u => u.Id == usuarioId)
                                .Select(u => u.Securitystamp)
                                .FirstOrDefaultAsync();

        if (string.IsNullOrEmpty(stampBd) || stampCookie != stampBd)
        {
            _log.LogInformation(
                "SecurityStamp mismatch para usuario {Id}. Forzando logout.", usuarioId);
            await ForzarLogout(context,
                "Tus permisos han cambiado. Vuelve a iniciar sesión.");
            return;
        }

        // ---------- Verificación 2: Permiso de módulo ----------
        var rolIdStr = user.FindFirstValue("RolId");
        if (!int.TryParse(rolIdStr, out var rolId)) rolId = 0;

        // ADMIN bypass: puede acceder a todo
        if (rolId == PermisosService.ROL_ADMIN_ID) return;

        // Consultamos el claim "Modulos" que tiene los IDs permitidos (CSV)
        var claimModulos = user.FindFirstValue("Modulos") ?? "";
        var moduloIdsPermitidos = claimModulos
            .Split(',', StringSplitOptions.RemoveEmptyEntries)
            .Select(s => int.TryParse(s, out var n) ? n : 0)
            .Where(n => n > 0)
            .ToHashSet();

        // Buscamos el módulo cuyo Controlador coincide con el request actual
        var moduloIdRequest = await _db.Modulos
            .AsNoTracking()
            .Where(m => m.Controlador == controlador && m.Activo)
            .Select(m => m.Id)
            .FirstOrDefaultAsync();

        // Si el módulo no está registrado (nuevo controlador sin dar de alta),
        // solo el ADMIN podría entrar. Como aquí ya sabemos que NO es admin,
        // lo mandamos a AccessDenied. Esto evita que un desarrollador exponga
        // controladores sin registrarlos primero en la tabla modulos.
        if (moduloIdRequest == 0)
        {
            _log.LogWarning(
                "Usuario {Id} intentó acceder al controlador '{Controlador}' que no está registrado en la tabla modulos.",
                usuarioId, controlador);
            RedirigirAccessDenied(context);
            return;
        }

        // ¿El usuario tiene ese módulo en su lista?
        if (!moduloIdsPermitidos.Contains(moduloIdRequest))
        {
            _log.LogInformation(
                "Usuario {Id} sin permiso al módulo '{Controlador}' (moduloId={ModuloId}).",
                usuarioId, controlador, moduloIdRequest);
            RedirigirAccessDenied(context);
            return;
        }

        // Todo OK, el request continúa su curso.
    }

    // ---------------------------------------------------------------------
    // Helpers
    // ---------------------------------------------------------------------
    private static async Task ForzarLogout(AuthorizationFilterContext context, string mensaje)
    {
        await context.HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        context.Result = new RedirectToActionResult("Login", "Cuenta",
            new { returnUrl = context.HttpContext.Request.Path.Value });

        // TempData no aplica desde un filtro, así que pasamos el mensaje
        // como query string opcional (queda visible por si se quiere leer).
    }

    private static void RedirigirAccessDenied(AuthorizationFilterContext context)
    {
        context.Result = new RedirectToActionResult("AccessDenied", "Cuenta", null);
    }
}
